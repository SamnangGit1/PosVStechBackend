using Amazon.S3;
using Amazon.S3.Model;
using Eletronic_Api.Data;
using Eletronic_Api.Repository.Abastract;
using Eletronic_Api.Repository.Implementation;
using Eletronic_Api.Service;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.FileProviders;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = false,
            ValidateAudience = false,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(builder.Configuration["JwtSettings:SecretKey"]))
        };
    });

builder.Services.AddControllers()
   .AddJsonOptions(options =>
   {
       options.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
       options.JsonSerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.CamelCase;
   });

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();



var serverVersion = new MariaDbServerVersion(new Version(10, 4, 32));

builder.Services.AddDbContext<APIContext>(options =>
{
    var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

    options.UseMySql(
        connectionString,
        serverVersion,
        mySqlOptions =>
        {
            // Managed-database connections can have brief transient interruptions.
            mySqlOptions.EnableRetryOnFailure();
        });
});



builder.Services.AddTransient<IFileService, FileService>();
builder.Services.AddTransient<ICategoryRepository, CategoryRepository>();
builder.Services.AddTransient<IBrandRepository, BrandRepository>();
builder.Services.AddTransient<IItemRepository, ItemRepository>();
builder.Services.AddTransient<IUserRepository, UserRepository>();
builder.Services.AddScoped<IEmailService, EmailService>();
builder.Services.AddTransient<IStaffRepository, StaffRepository>();
builder.Services.AddHttpClient<ITelegramNotificationService, TelegramNotificationService>(client =>
{
    client.Timeout = TimeSpan.FromSeconds(15);
});
builder.Services.AddHostedService<StockAlertBackgroundService>();
builder.Services.AddHostedService<DatabaseBackupService>();

builder.Services.AddAuthorization();

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
        policy.AllowAnyOrigin()
              .AllowAnyHeader()
              .AllowAnyMethod());
});

builder.WebHost.ConfigureKestrel(options =>
{
    options.ListenAnyIP(8080);
});

var app = builder.Build();

// Middleware  
app.UseDeveloperExceptionPage();
app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "My API V1");
});

app.UseCors("AllowAll");

var imagesPath = Environment.GetEnvironmentVariable("IMAGES_PATH") ?? Path.Combine(Directory.GetCurrentDirectory(), "Images");
if (!Directory.Exists(imagesPath))
    Directory.CreateDirectory(imagesPath);

app.UseStaticFiles(new StaticFileOptions
{
    FileProvider = new PhysicalFileProvider(imagesPath),
    RequestPath = "/Images",
    ServeUnknownFileTypes = true
});

app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

// Fallback endpoint to fetch and cache images from Cloudflare R2 if not yet cached on local disk
app.MapGet("/Images/{fileName}", async (string fileName, IConfiguration configuration, HttpContext context) =>
{
    var localPath = Path.Combine(imagesPath, fileName);
    if (File.Exists(localPath))
    {
        return Results.File(localPath, GetContentType(fileName));
    }

    var serviceUrl = configuration["R2Settings:ServiceURL"];
    var accessKey = configuration["R2Settings:AccessKey"];
    var secretKey = configuration["R2Settings:SecretKey"];
    var bucketName = configuration["R2Settings:BucketName"] ?? "image";

    if (!string.IsNullOrEmpty(accessKey))
    {
        try
        {
            var config = new AmazonS3Config { ServiceURL = serviceUrl };
            using var s3Client = new AmazonS3Client(accessKey, secretKey, config);

            var getRequest = new GetObjectRequest
            {
                BucketName = bucketName,
                Key = fileName
            };

            using var response = await s3Client.GetObjectAsync(getRequest);
            if (response.HttpStatusCode == System.Net.HttpStatusCode.OK)
            {
                using (var fileStream = new FileStream(localPath, FileMode.Create, FileAccess.Write))
                {
                    await response.ResponseStream.CopyToAsync(fileStream);
                }
                return Results.File(localPath, response.Headers.ContentType ?? GetContentType(fileName));
            }
        }
        catch (AmazonS3Exception s3Ex) when (s3Ex.StatusCode == System.Net.HttpStatusCode.NotFound)
        {
            // Object not found in R2
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error fetching image '{fileName}' from R2: {ex.Message}");
        }
    }

    // Default image fallback if requested file doesn't exist
    var defaultFile = Path.Combine(imagesPath, "defaul.jpg");
    if (File.Exists(defaultFile))
    {
        return Results.File(defaultFile, "image/jpeg");
    }

    return Results.NotFound();
});

static string GetContentType(string path)
{
    var ext = Path.GetExtension(path).ToLowerInvariant();
    return ext switch
    {
        ".jpg" or ".jpeg" => "image/jpeg",
        ".png" => "image/png",
        ".gif" => "image/gif",
        ".svg" => "image/svg+xml",
        ".webp" => "image/webp",
        _ => "application/octet-stream"
    };
}

app.Run();
