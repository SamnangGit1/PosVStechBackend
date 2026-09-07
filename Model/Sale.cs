using System.ComponentModel.DataAnnotations;

namespace Eletronic_Api.Model
{
    public class Sale
    {
        [Key]
        public int SaleID { get; set; }
        public DateTime SaleDate { get; set; }
        public string? InvoiceNo { get; set; }
        public int CustomerID { get; set; }
        public int StuffID { get; set; }    
        public DateTime PaymenthDate { get; set; }
        public string? PaymentMethod { get; set; }
        public bool IsPay { get; set; }
     
        public string? Note { get; set; }
        public bool IsDeleted { get; set; } = false;
        public DateTime? DeletedAt { get; set; }
        public Customers? Customers { get; set; }

        public Staff? Staff { get; set; }
        public ICollection<SaleDetail>? SaleDetails { get; set; }





    }
}
