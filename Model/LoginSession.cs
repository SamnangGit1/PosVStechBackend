using System.ComponentModel.DataAnnotations;

namespace Eletronic_Api.Model
{
    public class LoginSession
    {
        [Key]
        public int LoginSessionID { get; set; }

        public int UserID { get; set; }

        public DateTime LoginTime { get; set; } = DateTime.Now;
        public DateTime? LogoutTime { get; set; }
        public string? IpAddress { get; set; }
        public string? Location { get; set; }
        public string? MapUrl { get; set; }
        public string? Device { get; set; }
        public double? Latitude { get; set; }
        public double? Longitude { get; set; }
        public bool IsActive { get; set; } = true;
        public string? SessionToken { get; set; }

        public ICollection<LoginActivity>? Activities { get; set; } = new List<LoginActivity>();
    }
}
