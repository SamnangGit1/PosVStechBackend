using System.ComponentModel.DataAnnotations;

namespace Eletronic_Api.Model
{
    public class LoginActivity
    {
        [Key]
        public int LoginActivityID { get; set; }

        public int? UserID { get; set; }

        public int? LoginSessionID { get; set; }
        public LoginSession? LoginSession { get; set; }

        public string? ActivityType { get; set; }
        public string? Message { get; set; }
        public string? IpAddress { get; set; }
        public string? Device { get; set; }
        public string? Location { get; set; }
        public string? MapUrl { get; set; }
        public DateTime ActivityTime { get; set; } = DateTime.Now;
    }
}
