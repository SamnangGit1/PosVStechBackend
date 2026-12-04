# Cloudflare R2 database backups

The API writes compressed MariaDB SQL dumps to the Cloudflare R2 `backupdata` bucket. It checks on startup and every six hours. It skips an empty database, creates the first backup once the database has at least 10 rows across its base tables (excluding EF migration history), and creates later backups only when the total row count has increased since the last backup and at least 48 hours have passed. Backups detect added rows by total row count; updates or deletes that do not increase that count do not trigger a backup. Skipped or failed backups do not count as successful backups; failures are logged and retried.

New backup object names include the row count, for example `minipos-database-backup-20261204-021049-rows-10.sql.gz`. Existing backups without a row count in their name establish the baseline when the next backup is created after the 48-hour interval.

The backup worker uses the existing `R2Settings:ServiceURL`, `R2Settings:AccessKey`, and `R2Settings:SecretKey` settings used by image storage. It uses `R2Settings:BackupBucketName` when configured; otherwise it targets `backupdata`, without changing the image bucket configured by `R2Settings:BucketName`. The R2 access key must allow listing and writing objects in that bucket.

Set these values in the API's private environment file (or equivalent secret configuration):

```text
R2Settings__ServiceURL=https://<account-id>.r2.cloudflarestorage.com
R2Settings__AccessKey=<R2 access key ID>
R2Settings__SecretKey=<R2 secret access key>
R2Settings__BackupBucketName=backupdata
ConnectionStrings__DefaultConnection=<database connection string>
```

Do not commit R2 credentials or put them in frontend/Vite variables. The API does not require Google Drive OAuth credentials for database backups.

## Test with fewer than 10 rows

For a temporary test with 1 to 9 rows, set:

```text
DatabaseBackup__AllowSmallDatabaseBackup=true
```

Restart the API to trigger the initial check. The override includes the current rows, but an empty database is never backed up. The normal 48-hour interval and new-row check still apply, so use a separate test bucket if a recent backup is already present. After a successful test, remove the override or set it to `false` and restart the API.

## Test locally

Set the environment values in PowerShell before starting the API:

```powershell
$env:R2Settings__ServiceURL = "https://<account-id>.r2.cloudflarestorage.com"
$env:R2Settings__AccessKey = "<R2 access key ID>"
$env:R2Settings__SecretKey = "<R2 secret access key>"
$env:R2Settings__BackupBucketName = "backupdata"
$env:DatabaseBackup__AllowSmallDatabaseBackup = "true"
dotnet run --project .\Eletronic_Api.csproj
```

The database connection string must also be available through the existing secure local configuration. After testing, stop the API and run `Remove-Item Env:DatabaseBackup__AllowSmallDatabaseBackup` before starting it normally.

## Run the API container

Build and run the API from this folder. Put the database connection string and R2 values in a private env file:

```powershell
docker build -t minipos-api .
docker run -d --name minipos-api --restart unless-stopped -p 8080:8080 `
  --env-file "C:\secure\minipos-api.env" `
  minipos-api
```
