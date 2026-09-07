using static Eletronic_Api.Controllers.SaleController;

namespace Eletronic_Api.Model
{
    public class SaleDetailRequest
    {
        public int ProductID { get; set; }
        public decimal Quantity { get; set; }
        public string? Unit { get; set; }
        public decimal Price { get; set; }
        public decimal Discount { get; set; }
        public string? Description { get; set; }
    }
}
