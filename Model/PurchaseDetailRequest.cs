namespace Eletronic_Api.Model
{
    public class PurchaseDetailRequest
    {
        public int ProductID { get; set; }
        public decimal StockQuantity { get; set; }
        public string? Unit { get; set; }
        public decimal Price { get; set; }
    }
}
