using Eletronic_Api.Repository.Abastract;
using Amazon.S3;
using Amazon.S3.Model;

namespace Eletronic_Api.Repository.Implementation
{
    public class FileService: IFileService
    {
        private readonly IConfiguration _configuration;
        private readonly string[] _allowedExtensions = { ".jpg", ".jpeg", ".png", ".gif",".svg" };
        private readonly AmazonS3Client _s3Client;
        private readonly string _bucketName;

        public FileService(IConfiguration configuration)
        {
            _configuration = configuration;
            
            var serviceUrl = _configuration["R2Settings:ServiceURL"];
            var accessKey = _configuration["R2Settings:AccessKey"];
            var secretKey = _configuration["R2Settings:SecretKey"];
            _bucketName = _configuration["R2Settings:BucketName"] ?? "YOUR_BUCKET_NAME";

            var config = new AmazonS3Config
            {
                ServiceURL = serviceUrl,
            };

            // Using placeholders safely if not yet configured
            if (!string.IsNullOrEmpty(accessKey) && accessKey != "YOUR_R2_ACCESS_KEY")
            {
                _s3Client = new AmazonS3Client(accessKey, secretKey, config);
            }
        }

        public Tuple<int, string> SaveImage(IFormFile file)
        {
            try
            {
                var ext = Path.GetExtension(file.FileName).ToLower();
                if (!_allowedExtensions.Contains(ext))
                    return new Tuple<int, string>(0, "Invalid file extension");

                var newFileName = $"{Guid.NewGuid()}{ext}";

                // 1. Save to local Images directory for fast serving
                var imagesPath = Environment.GetEnvironmentVariable("IMAGES_PATH") ?? Path.Combine(Directory.GetCurrentDirectory(), "Images");
                if (!Directory.Exists(imagesPath))
                    Directory.CreateDirectory(imagesPath);

                var localFilePath = Path.Combine(imagesPath, newFileName);
                using (var fileStream = new FileStream(localFilePath, FileMode.Create))
                {
                    file.CopyTo(fileStream);
                }

                // 2. Also upload to Cloudflare R2
                if (_s3Client != null)
                {
                    try
                    {
                        using var stream = file.OpenReadStream();
                        var putRequest = new PutObjectRequest
                        {
                            BucketName = _bucketName,
                            Key = newFileName,
                            InputStream = stream,
                            ContentType = file.ContentType,
                            DisablePayloadSigning = true
                        };

                        var response = _s3Client.PutObjectAsync(putRequest).Result;
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"⚠️ R2 upload warning: {ex.Message}");
                    }
                }

                return new Tuple<int, string>(1, newFileName);
            }
            catch (Exception ex)
            {
                return new Tuple<int, string>(0, ex.Message);
            }
        }

        public bool DeleteImage(string fileName)
        {
            try
            {
                var imagesPath = Environment.GetEnvironmentVariable("IMAGES_PATH") ?? Path.Combine(Directory.GetCurrentDirectory(), "Images");
                var localFilePath = Path.Combine(imagesPath, fileName);
                if (File.Exists(localFilePath))
                {
                    File.Delete(localFilePath);
                }

                if (_s3Client != null)
                {
                    var deleteRequest = new DeleteObjectRequest
                    {
                        BucketName = _bucketName,
                        Key = fileName
                    };
                    var response = _s3Client.DeleteObjectAsync(deleteRequest).Result;
                }

                return true;
            }
            catch
            {
                return false;
            }
        }
    }
}
