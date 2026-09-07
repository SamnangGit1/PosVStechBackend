using System.ComponentModel.DataAnnotations;

namespace Eletronic_Api.Model
{
    public class Purchase
    {
        [Key]
        public int PurchaseID { get; set; }
        [Required]
        public DateTime PurchaseDate { get; set; }
        [Required]
        public string? InvoiceNo { get; set; }

        [Required]
        public int VendorID { get; set; }
        [Required]
        public int StaffID { get; set; }
        [Required]
        public DateTime PaymenthDate { get; set; }
        public string? PaymentMethod { get; set; }
        public bool IsPay { get; set; }

        public string? Note { get; set; }
        public Vendor? Vendor { get; set; }
        public Staff? Staff { get; set; }
        public ICollection<PurchaseDetail>? PurchaseDetails { get; set; }

    }
}
