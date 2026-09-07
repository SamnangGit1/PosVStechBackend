using System.ComponentModel.DataAnnotations;

namespace Eletronic_Api.Model
{
    public class Vendor
    {
        [Key]
        public int VendorID { get; set; }
        [Required]
        public string? VendorName { get; set; }
        [Required]
        public string? CompanyName { get; set; }
        [Required]
        public string? ContactNumber { get; set; }
        [Required]
        public string? Email { get; set; }
        [Required]
        public string? Address { get; set; }
        public ICollection<Purchase>? Purchases { get; set; }
    }
}
