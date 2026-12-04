using System.Data;
using System.Globalization;
using System.IO.Compression;
using System.Text;
using Amazon.S3;
using Amazon.S3.Model;
using MySqlConnector;

namespace Eletronic_Api.Service;

public sealed class DatabaseBackupService : BackgroundService
{
    private const string BackupNamePrefix = "minipos-database-backup-";
    private const string DefaultBackupBucketName = "backupdata";
    private const string DatabaseLockName = "minipos-r2-database-backup";
    private const long MinimumRowsToBackUp = 10;
    private static readonly TimeSpan BackupInterval = TimeSpan.FromDays(2);
    private static readonly TimeSpan RetryInterval = TimeSpan.FromHours(6);

    private readonly IConfiguration _configuration;
    private readonly ILogger<DatabaseBackupService> _logger;

    public DatabaseBackupService(
        IConfiguration configuration,
        ILogger<DatabaseBackupService> logger)
    {
        _configuration = configuration;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var serviceUrl = _configuration["R2Settings:ServiceURL"];
        var accessKey = _configuration["R2Settings:AccessKey"];
        var secretKey = _configuration["R2Settings:SecretKey"];
        var configuredBackupBucketName = _configuration["R2Settings:BackupBucketName"];
        var backupBucketName = string.IsNullOrWhiteSpace(configuredBackupBucketName)
            ? DefaultBackupBucketName
            : configuredBackupBucketName;
        var connectionString = _configuration.GetConnectionString("DefaultConnection");
        var allowSmallDatabaseBackup = _configuration.GetValue<bool>("DatabaseBackup:AllowSmallDatabaseBackup");

        if (string.IsNullOrWhiteSpace(serviceUrl) ||
            string.IsNullOrWhiteSpace(accessKey) ||
            accessKey == "YOUR_R2_ACCESS_KEY" ||
            string.IsNullOrWhiteSpace(secretKey) ||
            secretKey == "YOUR_R2_SECRET_KEY" ||
            string.IsNullOrWhiteSpace(connectionString))
        {
            _logger.LogWarning(
                "Database backups are disabled. Configure R2Settings:ServiceURL, AccessKey, SecretKey, and the database connection string.");
            return;
        }

        try
        {
            using var s3Client = new AmazonS3Client(
                accessKey,
                secretKey,
                new AmazonS3Config
                {
                    ServiceURL = serviceUrl,
                    AuthenticationRegion = "auto",
                    ForcePathStyle = true,
                    Timeout = TimeSpan.FromMinutes(30)
                });
            await RunBackupLoopAsync(
                connectionString,
                backupBucketName,
                s3Client,
                allowSmallDatabaseBackup,
                stoppingToken);
        }
        catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
        {
        }
        catch (Exception exception)
        {
            _logger.LogError(exception, "Database backup service could not start");
        }
    }

    private async Task RunBackupLoopAsync(
        string connectionString,
        string backupBucketName,
        IAmazonS3 s3Client,
        bool allowSmallDatabaseBackup,
        CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await TryCreateBackupAsync(
                    connectionString,
                    backupBucketName,
                    s3Client,
                    allowSmallDatabaseBackup,
                    stoppingToken);
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                return;
            }
            catch (Exception exception)
            {
                _logger.LogError(exception, "Scheduled database backup failed; it will be retried");
            }

            try
            {
                await Task.Delay(RetryInterval, stoppingToken);
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                return;
            }
        }
    }

    private async Task TryCreateBackupAsync(
        string connectionString,
        string backupBucketName,
        IAmazonS3 s3Client,
        bool allowSmallDatabaseBackup,
        CancellationToken cancellationToken)
    {
        await using var connection = new MySqlConnection(connectionString);
        await connection.OpenAsync(cancellationToken);

        await using (var lockCommand = new MySqlCommand("SELECT GET_LOCK(@lockName, 0)", connection))
        {
            lockCommand.Parameters.AddWithValue("@lockName", DatabaseLockName);
            var lockResult = await lockCommand.ExecuteScalarAsync(cancellationToken);
            if (lockResult is null ||
                lockResult == DBNull.Value ||
                Convert.ToInt32(lockResult, CultureInfo.InvariantCulture) != 1)
            {
                _logger.LogDebug("Another API instance currently owns the database backup lock");
                return;
            }
        }

        string? backupPath = null;
        try
        {
            await using var transaction = await connection.BeginTransactionAsync(
                IsolationLevel.RepeatableRead,
                cancellationToken);

            var tables = await GetTableNamesAsync(connection, transaction, cancellationToken);
            long totalRows = 0;
            foreach (var table in tables)
            {
                if (string.Equals(table, "__EFMigrationsHistory", StringComparison.OrdinalIgnoreCase))
                    continue;

                totalRows = checked(totalRows + await CountRowsAsync(connection, transaction, table, cancellationToken));
            }

            if (totalRows == 0)
            {
                _logger.LogInformation("Database backup skipped because the database contains no records");
                return;
            }

            if (totalRows < MinimumRowsToBackUp && !allowSmallDatabaseBackup)
            {
                _logger.LogInformation(
                    "Database backup skipped because it contains {RowCount} rows; at least {MinimumRowCount} are required",
                    totalRows,
                    MinimumRowsToBackUp);
                return;
            }

            if (totalRows < MinimumRowsToBackUp)
            {
                _logger.LogWarning(
                    "Small-database backup override is enabled; continuing with {RowCount} rows. Disable DatabaseBackup:AllowSmallDatabaseBackup after the test",
                    totalRows);
            }

            var latestBackup = await GetLatestBackupTimeAsync(backupBucketName, s3Client, cancellationToken);
            if (latestBackup is not null)
            {
                if (latestBackup.RowCount.HasValue && totalRows <= latestBackup.RowCount.Value)
                {
                    _logger.LogInformation(
                        "Database backup skipped because no new records have been added since the latest R2 backup ({BackupRowCount} rows)",
                        latestBackup.RowCount.Value);
                    return;
                }

                if (DateTimeOffset.UtcNow - latestBackup.CreatedAt < BackupInterval)
                {
                    _logger.LogDebug(
                        "New records are waiting for the two-day R2 backup interval to pass");
                    return;
                }
            }

            backupPath = Path.Combine(Path.GetTempPath(), $"{Guid.NewGuid():N}.sql.gz");
            await using (var output = new FileStream(
                             backupPath,
                             FileMode.CreateNew,
                             FileAccess.Write,
                             FileShare.None,
                             65536,
                             useAsync: true))
            {
                await WriteCompressedDumpAsync(connection, transaction, tables, output, cancellationToken);
            }

            await transaction.CommitAsync(cancellationToken);

            var backupName = $"{BackupNamePrefix}{DateTimeOffset.UtcNow:yyyyMMdd-HHmmss}-rows-{totalRows}.sql.gz";
            await UploadBackupAsync(backupBucketName, backupName, backupPath, s3Client, cancellationToken);
            _logger.LogInformation(
                "Database backup uploaded to Cloudflare R2 bucket {BucketName} as {BackupName} ({RowCount} rows)",
                backupBucketName,
                backupName,
                totalRows);
        }
        finally
        {
            try
            {
                await using var releaseCommand = new MySqlCommand("SELECT RELEASE_LOCK(@lockName)", connection);
                releaseCommand.Parameters.AddWithValue("@lockName", DatabaseLockName);
                await releaseCommand.ExecuteScalarAsync(CancellationToken.None);
            }
            catch (Exception exception)
            {
                _logger.LogWarning(exception, "Could not release the database backup lock cleanly");
            }

            if (backupPath is not null)
            {
                try
                {
                    File.Delete(backupPath);
                }
                catch (IOException exception)
                {
                    _logger.LogWarning(exception, "Could not remove temporary database backup file");
                }
                catch (UnauthorizedAccessException exception)
                {
                    _logger.LogWarning(exception, "Could not remove temporary database backup file");
                }
            }
        }
    }

    private static async Task<List<string>> GetTableNamesAsync(
        MySqlConnection connection,
        MySqlTransaction transaction,
        CancellationToken cancellationToken)
    {
        const string sql = """
            SELECT TABLE_NAME
            FROM INFORMATION_SCHEMA.TABLES
            WHERE TABLE_SCHEMA = DATABASE() AND TABLE_TYPE = 'BASE TABLE'
            ORDER BY TABLE_NAME
            """;
        await using var command = new MySqlCommand(sql, connection, transaction);
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);

        var tables = new List<string>();
        while (await reader.ReadAsync(cancellationToken))
            tables.Add(reader.GetString(0));
        return tables;
    }

    private static async Task<long> CountRowsAsync(
        MySqlConnection connection,
        MySqlTransaction transaction,
        string table,
        CancellationToken cancellationToken)
    {
        await using var command = new MySqlCommand(
            $"SELECT COUNT(*) FROM {QuoteIdentifier(table)}",
            connection,
            transaction);
        var result = await command.ExecuteScalarAsync(cancellationToken);
        return Convert.ToInt64(result, CultureInfo.InvariantCulture);
    }

    private static async Task WriteCompressedDumpAsync(
        MySqlConnection connection,
        MySqlTransaction transaction,
        IReadOnlyList<string> tables,
        Stream output,
        CancellationToken cancellationToken)
    {
        await using var gzip = new GZipStream(output, CompressionLevel.Optimal, leaveOpen: true);
        await using var writer = new StreamWriter(gzip, new UTF8Encoding(false), 65536, leaveOpen: true);
        await writer.WriteLineAsync("-- MiniPOS MariaDB database backup");
        await writer.WriteLineAsync("SET FOREIGN_KEY_CHECKS=0;");

        foreach (var table in tables)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var quotedTable = QuoteIdentifier(table);
            await writer.WriteLineAsync();
            await writer.WriteLineAsync($"DROP TABLE IF EXISTS {quotedTable};");

            await using (var createCommand = new MySqlCommand($"SHOW CREATE TABLE {quotedTable}", connection, transaction))
            await using (var createReader = await createCommand.ExecuteReaderAsync(cancellationToken))
            {
                if (!await createReader.ReadAsync(cancellationToken))
                    throw new InvalidOperationException($"Could not read the table definition for {table}");
                await writer.WriteLineAsync($"{createReader.GetString(1)};");
            }

            var columns = await GetInsertableColumnsAsync(connection, transaction, table, cancellationToken);
            var columnList = string.Join(", ", columns.Select(QuoteIdentifier));
            var selectList = columns.Count == 0 ? "1" : columnList;
            var insertTarget = columns.Count == 0 ? $"{quotedTable} ()" : $"{quotedTable} ({columnList})";
            await using var dataCommand = new MySqlCommand(
                $"SELECT {selectList} FROM {quotedTable}",
                connection,
                transaction);
            await using var dataReader = await dataCommand.ExecuteReaderAsync(cancellationToken);

            while (await dataReader.ReadAsync(cancellationToken))
            {
                var values = new string[dataReader.FieldCount];
                for (var index = 0; index < dataReader.FieldCount; index++)
                    values[index] = ToSqlLiteral(dataReader.GetValue(index));

                await writer.WriteLineAsync($"INSERT INTO {insertTarget} VALUES ({string.Join(", ", values)});");
            }
        }

        await writer.WriteLineAsync("SET FOREIGN_KEY_CHECKS=1;");
        await writer.FlushAsync(cancellationToken);
    }

    private static async Task<List<string>> GetInsertableColumnsAsync(
        MySqlConnection connection,
        MySqlTransaction transaction,
        string table,
        CancellationToken cancellationToken)
    {
        const string sql = """
            SELECT COLUMN_NAME
            FROM INFORMATION_SCHEMA.COLUMNS
            WHERE TABLE_SCHEMA = DATABASE()
              AND TABLE_NAME = @tableName
              AND EXTRA NOT LIKE '%VIRTUAL GENERATED%'
              AND EXTRA NOT LIKE '%STORED GENERATED%'
            ORDER BY ORDINAL_POSITION
            """;
        await using var command = new MySqlCommand(sql, connection, transaction);
        command.Parameters.AddWithValue("@tableName", table);
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);

        var columns = new List<string>();
        while (await reader.ReadAsync(cancellationToken))
            columns.Add(reader.GetString(0));
        return columns;
    }

    private static async Task<BackupSnapshot?> GetLatestBackupTimeAsync(
        string bucketName,
        IAmazonS3 s3Client,
        CancellationToken cancellationToken)
    {
        var request = new ListObjectsV2Request
        {
            BucketName = bucketName,
            Prefix = BackupNamePrefix
        };
        DateTime? latestBackup = null;
        long? latestBackupRowCount = null;

        do
        {
            var response = await s3Client.ListObjectsV2Async(request, cancellationToken);
            if (response.S3Objects is not null)
            {
                foreach (var item in response.S3Objects)
                {
                    if (!latestBackup.HasValue || item.LastModified > latestBackup.Value)
                    {
                        latestBackup = item.LastModified;
                        latestBackupRowCount = GetRowCountFromBackupKey(item.Key);
                    }
                }
            }

            request.ContinuationToken = response.NextContinuationToken;
        } while (request.ContinuationToken is not null);

        return latestBackup.HasValue
            ? new BackupSnapshot(
                new DateTimeOffset(DateTime.SpecifyKind(latestBackup.Value, DateTimeKind.Utc)),
                latestBackupRowCount)
            : null;
    }

    private static long? GetRowCountFromBackupKey(string key)
    {
        const string rowCountMarker = "-rows-";
        const string fileExtension = ".sql.gz";
        var markerIndex = key.LastIndexOf(rowCountMarker, StringComparison.Ordinal);
        if (markerIndex < 0 || !key.EndsWith(fileExtension, StringComparison.Ordinal))
            return null;

        var rowCountStart = markerIndex + rowCountMarker.Length;
        var rowCountLength = key.Length - rowCountStart - fileExtension.Length;
        return long.TryParse(
            key.AsSpan(rowCountStart, rowCountLength),
            NumberStyles.None,
            CultureInfo.InvariantCulture,
            out var rowCount)
            ? rowCount
            : null;
    }

    private static async Task UploadBackupAsync(
        string bucketName,
        string backupName,
        string backupPath,
        IAmazonS3 s3Client,
        CancellationToken cancellationToken)
    {
        await using var fileStream = new FileStream(
            backupPath,
            FileMode.Open,
            FileAccess.Read,
            FileShare.Read,
            65536,
            useAsync: true);
        var request = new PutObjectRequest
        {
            BucketName = bucketName,
            Key = backupName,
            InputStream = fileStream,
            ContentType = "application/gzip",
            DisablePayloadSigning = true
        };

        await s3Client.PutObjectAsync(request, cancellationToken);
    }

    private static string ToSqlLiteral(object value)
    {
        return value switch
        {
            DBNull => "NULL",
            byte[] bytes => $"X'{Convert.ToHexString(bytes)}'",
            string text => ToUtf8HexLiteral(text),
            char character => ToUtf8HexLiteral(character.ToString()),
            DateTime dateTime => ToUtf8HexLiteral(dateTime.ToString("yyyy-MM-dd HH:mm:ss.ffffff", CultureInfo.InvariantCulture)),
            DateTimeOffset dateTimeOffset => ToUtf8HexLiteral(dateTimeOffset.ToString("yyyy-MM-dd HH:mm:ss.ffffff zzz", CultureInfo.InvariantCulture)),
            TimeSpan timeSpan => ToUtf8HexLiteral(FormatTimeSpan(timeSpan)),
            bool boolean => boolean ? "1" : "0",
            float number when float.IsFinite(number) => number.ToString("R", CultureInfo.InvariantCulture),
            double number when double.IsFinite(number) => number.ToString("R", CultureInfo.InvariantCulture),
            IFormattable formattable => formattable.ToString(null, CultureInfo.InvariantCulture),
            _ => throw new InvalidDataException($"Unsupported database value type: {value.GetType().FullName}")
        };
    }

    private static string ToUtf8HexLiteral(string value) =>
        $"_utf8mb4 X'{Convert.ToHexString(Encoding.UTF8.GetBytes(value))}'";

    private static string FormatTimeSpan(TimeSpan value)
    {
        var sign = value < TimeSpan.Zero ? "-" : string.Empty;
        value = value.Duration();
        var hours = (long)value.TotalHours;
        var microseconds = (value.Ticks % TimeSpan.TicksPerSecond) / 10;
        return string.Create(
            CultureInfo.InvariantCulture,
            $"{sign}{hours:00}:{value.Minutes:00}:{value.Seconds:00}.{microseconds:000000}");
    }

    private static string QuoteIdentifier(string identifier) =>
        $"`{identifier.Replace("`", "``", StringComparison.Ordinal)}`";

    private sealed record BackupSnapshot(DateTimeOffset CreatedAt, long? RowCount);
}
