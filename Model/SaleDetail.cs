using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Eletronic_Api.Model
{
    public class SaleDetail
    {
        [Key]
        public int SaleDetailID { get; set; }
        public int SaleID { get; set; }
        public int ProductID { get; set; }
        public decimal Quantity { get; set; }
        public string? Unit { get; set; }
        public decimal Discount { get; set; }
        public bool IsPromotion { get; set; }
        public string? Description { get; set; }
        public decimal Price { get; set; }

        public Sale? Sale { get; set; }
        public Product? Product { get; set; }

        [NotMapped]
        public decimal FinalPrice => Price - Discount;

        [NotMapped]
        public decimal TotalPrice => FinalPrice * Quantity;
    }

}
