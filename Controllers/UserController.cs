using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Eletronic_Api.Data;
using Eletronic_Api.Model;
using Eletronic_Api.Repository.Abastract;
using Eletronic_Api.Service;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.Security.Cryptography;
using System.Text.Json;

namespace Eletronic_Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly APIContext _context;
        private readonly IUserRepository UserRepository;
        private readonly IFileService _fileService;
        private readonly IConfiguration _configuration;
        private readonly ITelegramNotificationService _telegramService;
        private readonly string _encryptionKey = "secret-key"; // Must match frontend

        public UserController(APIContext context, IConfiguration configuration, IUserRepository UserRepository, IFileService fileService, ITelegramNotificationService telegramService)
        {
            _context = context;
            _configuration = configuration;
            this.UserRepository = UserRepository;
            _fileService = fileService;
            _telegramService = telegramService;
        }

        // Encrypt data to match CryptoJS format
        private string EncryptAES(string plainText)
        {
            try
            {
                byte[] plainBytes = Encoding.UTF8.GetBytes(plainText);

                // Generate random salt (8 bytes)
                byte[] salt = new byte[8];
                using (var rng = RandomNumberGenerator.Create())
                {
                    rng.GetBytes(salt);
                }

                // Derive key and IV using EVP_BytesToKey
                var (key, iv) = DeriveKeyAndIV(_encryptionKey, salt);

                // Encrypt using AES
                byte[] encryptedBytes;
                using (Aes aes = Aes.Create())
                {
                    aes.Key = key;
                    aes.IV = iv;
                    aes.Mode = CipherMode.CBC;
                    aes.Padding = PaddingMode.PKCS7;

                    using (ICryptoTransform encryptor = aes.CreateEncryptor())
                    using (MemoryStream msEncrypt = new MemoryStream())
                    using (CryptoStream csEncrypt = new CryptoStream(msEncrypt, encryptor, CryptoStreamMode.Write))
                    {
                        csEncrypt.Write(plainBytes, 0, plainBytes.Length);
                        csEncrypt.FlushFinalBlock();
                        encryptedBytes = msEncrypt.ToArray();
                    }
                }

                // Combine: "Salted__" + salt + encrypted data
                byte[] result = new byte[16 + encryptedBytes.Length];
                byte[] saltedPrefix = Encoding.UTF8.GetBytes("Salted__");
                Buffer.BlockCopy(saltedPrefix, 0, result, 0, 8);
                Buffer.BlockCopy(salt, 0, result, 8, 8);
                Buffer.BlockCopy(encryptedBytes, 0, result, 16, encryptedBytes.Length);

                return Convert.ToBase64String(result);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Encryption error: {ex.Message}");
                return null;
            }
        }

        // Decrypt CryptoJS AES encrypted data
        private string DecryptAES(string cipherText)
        {
            try
            {
                byte[] encryptedBytes = Convert.FromBase64String(cipherText);
                string saltPrefix = Encoding.UTF8.GetString(encryptedBytes, 0, Math.Min(8, encryptedBytes.Length));

                byte[] salt;
                byte[] cipherTextBytes;

                if (saltPrefix.StartsWith("Salted__"))
                {
                    salt = new byte[8];
                    Array.Copy(encryptedBytes, 8, salt, 0, 8);
                    cipherTextBytes = new byte[encryptedBytes.Length - 16];
                    Array.Copy(encryptedBytes, 16, cipherTextBytes, 0, cipherTextBytes.Length);
                }
                else
                {
                    salt = new byte[8];
                    cipherTextBytes = encryptedBytes;
                }

                var (key, iv) = DeriveKeyAndIV(_encryptionKey, salt);

                using (Aes aes = Aes.Create())
                {
                    aes.Key = key;
                    aes.IV = iv;
                    aes.Mode = CipherMode.CBC;
                    aes.Padding = PaddingMode.PKCS7;

                    using (ICryptoTransform decryptor = aes.CreateDecryptor())
                    using (MemoryStream msDecrypt = new MemoryStream(cipherTextBytes))
                    using (CryptoStream csDecrypt = new CryptoStream(msDecrypt, decryptor, CryptoStreamMode.Read))
                    using (StreamReader srDecrypt = new StreamReader(csDecrypt))
                    {
                        return srDecrypt.ReadToEnd();
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Decryption error: {ex.Message}");
                return null;
            }
        }

        // EVP_BytesToKey - Key derivation matching CryptoJS
        private (byte[] key, byte[] iv) DeriveKeyAndIV(string password, byte[] salt)
        {
            byte[] passwordBytes = Encoding.UTF8.GetBytes(password);
            byte[] derivedBytes = new byte[48];
            int currentOffset = 0;
            byte[] currentHash = new byte[0];

            using (MD5 md5 = MD5.Create())
            {
                while (currentOffset < 48)
                {
                    byte[] preHash = new byte[currentHash.Length + passwordBytes.Length + salt.Length];
                    Buffer.BlockCopy(currentHash, 0, preHash, 0, currentHash.Length);
                    Buffer.BlockCopy(passwordBytes, 0, preHash, currentHash.Length, passwordBytes.Length);
                    Buffer.BlockCopy(salt, 0, preHash, currentHash.Length + passwordBytes.Length, salt.Length);

                    currentHash = md5.ComputeHash(preHash);

                    int copyLength = Math.Min(currentHash.Length, 48 - currentOffset);
                    Buffer.BlockCopy(currentHash, 0, derivedBytes, currentOffset, copyLength);
                    currentOffset += copyLength;
                }
            }

            byte[] key = new byte[32];
            byte[] iv = new byte[16];
            Buffer.BlockCopy(derivedBytes, 0, key, 0, 32);
            Buffer.BlockCopy(derivedBytes, 32, iv, 0, 16);

            return (key, iv);
        }

        [HttpGet]
        public IActionResult Index()
        {
            var users = _context.Users.ToList();
            if (users == null || !users.Any())
            {
                return NotFound("No users found.");
            }
            return Ok(users);
        }

        [HttpPost()]
        public async Task<IActionResult> Login([FromBody] User request)
        {
            Console.WriteLine("=== LOGIN ATTEMPT ===");

            // Decrypt credentials or fallback to plain text
            string username = DecryptAES(request.UserName) ?? request.UserName;
            string password = DecryptAES(request.Password) ?? request.Password;

            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                Console.WriteLine("❌ Decryption failed or empty credentials");
                return Unauthorized(new { message = "Invalid credentials format" });
            }

            Console.WriteLine($"✅ Decrypted Username: {username}");

            var user = _context.Users
                .FirstOrDefault(u => u.UserName == username && u.Password == password);

            if (user == null)
            {
                Console.WriteLine($"❌ Login failed - No user found with username: {username}");
                return Unauthorized(new { message = "Invalid username or password" });
            }

            Console.WriteLine($"✅ Login successful for user: {user.UserName}");

            user.UserTime = DateTime.Now;
            _context.SaveChanges();

            // Behind a reverse proxy, RemoteIpAddress is the proxy/container IP. The
            // first X-Forwarded-For value is the original client IP used for location.
            var forwardedFor = HttpContext.Request.Headers["X-Forwarded-For"].FirstOrDefault();
            var ipAddress = !string.IsNullOrWhiteSpace(forwardedFor)
                ? forwardedFor.Split(',', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries).FirstOrDefault() ?? "Unknown"
                : HttpContext.Connection.RemoteIpAddress?.ToString() ?? "Unknown";
            var userAgent = HttpContext.Request.Headers["User-Agent"].ToString() ?? "Unknown";
            var locationInfo = await _telegramService.ResolveLocationAsync(ipAddress);
            // Use one server-side lookup for both the security alert and audit record.
            var location = locationInfo.location;
            var mapUrl = locationInfo.mapUrl;

            _context.LoginActivities.Add(new LoginActivity
            {
                UserID = user.UserID,
                ActivityType = "Login",
                Message = $"{user.UserName} signed in",
                IpAddress = ipAddress,
                Device = userAgent,
                Location = location,
                MapUrl = mapUrl,
                ActivityTime = DateTime.Now
            });
            await _context.SaveChangesAsync();

            // Await the delivery attempt so the notification cannot be abandoned at request end.
            await _telegramService.SendLoginAlertAsync(user.UserName ?? "Unknown", ipAddress, location, mapUrl, userAgent, DateTime.Now);

            var tokenHandler = new JwtSecurityTokenHandler();
            var key = Encoding.UTF8.GetBytes(_configuration["JwtSettings:SecretKey"]);

            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(new[]
                {
                    new Claim(ClaimTypes.Name, user.UserName ?? ""),
                    new Claim("IsAdmin", user.IsAdmin.ToString().ToLower())
                }),
                Expires = DateTime.UtcNow.AddDays(1),
                SigningCredentials = new SigningCredentials(
                    new SymmetricSecurityKey(key),
                    SecurityAlgorithms.HmacSha256Signature)
            };

            var token = tokenHandler.CreateToken(tokenDescriptor);
            string jwt = tokenHandler.WriteToken(token);

            // Create response object
            var responseData = new
            {
                token = jwt,
                username = user.UserName,
                usertime = user.UserTime.ToString("yyyy-MM-dd HH:mm:ss"),
                profile = user.Profile,
                isAdmin = user.IsAdmin,
                userID = user.UserID
            };

            // Serialize and encrypt the entire response
            string jsonResponse = JsonSerializer.Serialize(responseData);
            string encryptedResponse = EncryptAES(jsonResponse);

            if (string.IsNullOrEmpty(encryptedResponse))
            {
                Console.WriteLine("❌ Response encryption failed");
                return StatusCode(500, new { message = "Encryption error" });
            }

            Console.WriteLine("✅ Response encrypted successfully");

            // Return encrypted data
            return Ok(new { data = encryptedResponse });
        }

        [HttpPost("WebUser-register")]
        public async Task<IActionResult> Register([FromForm] RegisterUserDTO userDto)
        {
            Console.WriteLine("=== REGISTRATION ATTEMPT ===");

            string decryptedUsername = DecryptAES(userDto.UserName) ?? userDto.UserName;
            string decryptedPassword = DecryptAES(userDto.Password) ?? userDto.Password;

            if (string.IsNullOrWhiteSpace(decryptedUsername) || string.IsNullOrWhiteSpace(decryptedPassword))
            {
                return BadRequest(new { message = "Username and Password are required." });
            }

            Console.WriteLine($"✅ Username: {decryptedUsername}");

            if (_context.Users.Any(u => u.UserName == decryptedUsername))
                return BadRequest(new { message = "Username already exists." });

            if (!userDto.StaffID.HasValue || !_context.staffs.Any(s => s.StaffID == userDto.StaffID.Value))
                return BadRequest(new { message = "A valid staff member is required." });

            if (_context.Users.Any(u => u.UserID == userDto.StaffID.Value))
                return BadRequest(new { message = "This staff member already has a user account." });

            var user = new User
            {
                // A user account uses its staff ID as its primary ID.
                UserID = userDto.StaffID.Value,
                UserName = decryptedUsername,
                Password = decryptedPassword,
                IsAdmin = userDto.IsAdmin,
                UserTime = DateTime.Now
            };

            if (userDto.ProfileFile != null)
            {
                var fileResult = _fileService.SaveImage(userDto.ProfileFile);
                if (fileResult.Item1 != 1)
                    return BadRequest(new { message = "Image save failed" });

                user.Profile = fileResult.Item2;
            }
            else
            {
                user.Profile = "/userDefault.png";
            }

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            Console.WriteLine($"✅ User registered: {decryptedUsername}");

            return Ok(new { message = "User registered successfully. Please login.", userID = user.UserID });
        }

        [HttpGet("{id}")]
        public IActionResult Get(int id)
        {
            var user = _context.Users.FirstOrDefault(u => u.UserID == id);
            if (user == null)
            {
                return NotFound(user);
            }
            return Ok(user);
        }

        [HttpPut("{id}")]
        public IActionResult Update(int id, [FromForm] User User)
        {
            var existingUser = _context.Users.Find(id);
            if (existingUser == null)
                return NotFound("User not found");

            existingUser.UserName = DecryptAES(User.UserName ?? string.Empty) ?? User.UserName;
            existingUser.Password = DecryptAES(User.Password ?? string.Empty) ?? User.Password;
            existingUser.IsAdmin = User.IsAdmin;
            existingUser.UserTime = DateTime.Now;

            if (User.ProfileFile != null)
            {
                var fileResult = _fileService.SaveImage(User.ProfileFile);
                if (fileResult.Item1 != 1)
                    return BadRequest(new { message = "Image save failed" });

                existingUser.Profile = fileResult.Item2;
            }

            _context.Users.Update(existingUser);
            _context.SaveChanges();

            return Ok(new { Message = "User updated successfully" });
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var user = _context.Users.Find(id);
            if (user == null)
                return NotFound("User not found");

            if (!string.IsNullOrEmpty(user.Profile) && user.Profile != "/userDefault.png")
            {
                _fileService.DeleteImage(user.Profile);
            }

            _context.Users.Remove(user);
            _context.SaveChanges();

            return Ok(new { message = "User deleted successfully" });
        }
    }
}
