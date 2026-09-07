namespace Eletronic_Api.Model
{
    public class CreatePromotionDTO
    {
        public string? PromotionName { get; set; }
        public string? Description { get; set; }

        public string? ApplyTo { get; set; }
        public string? DiscountType { get; set; }

        public decimal? DiscountValue { get; set; }
        public int? BuyQty { get; set; }
        public int? FreeQty { get; set; }

        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }

        public bool IsActive { get; set; }

        public List<int>? ItemIDs { get; set; }
        public List<int>? CategoryIDs { get; set; }
        public List<int>? BrandIDs { get; set; }
    }
}
