using System.ComponentModel.DataAnnotations;

namespace Eletronic_Api.Model
{
    public class PurchaseDetail
    {
        [Key]
        public int PurchaseDetailID { get; set; }
        [Required]
        public int PurchaseID { get; set; }
        [Required]
        public int ProductID { get; set; }
        [Required]
        public decimal StockQuantity { get; set; }
        public string? Unit { get; set; }
        [Required]
        public decimal Price { get; set; }
      
        public Purchase? Purchase { get; set; }
     
        public Product? Product { get; set; }
    }
}
