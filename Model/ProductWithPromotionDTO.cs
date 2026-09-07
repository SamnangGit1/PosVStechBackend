namespace Eletronic_Api.Model
{
    public class ProductWithPromotionDTO
    {
        public int ProductID { get; set; }
        public string? ProductName { get; set; }
        public string? BrandName { get; set; }
        public string? CategoryName { get; set; }
        public decimal StockQuantity { get; set; }
        public decimal Price { get; set; }
        public decimal? DiscountedPrice { get; set; }
        public string? Image { get; set; }
        public bool IsActive { get; set; }

        // Promotion properties
        public int PromotionID { get; set; }
        public string? PromotionName { get; set; }
        public string? DiscountType { get; set; }
        public decimal? DiscountValue { get; set; }
        public int? BuyQty { get; set; }
        public int? FreeQty { get; set; }
        public string? ApplyTo { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public bool PromotionIsActive { get; set; }
    }
}
