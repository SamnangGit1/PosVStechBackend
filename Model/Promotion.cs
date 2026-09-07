using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Eletronic_Api.Model
{
    public class Promotion
    {
        [Key]
        public int PromotionID { get; set; }

        public string PromotionName { get; set; } = string.Empty;

        // percent / fixed / buy_x_get_y
        public string DiscountType { get; set; } = string.Empty;

        // For percent or fixed discount
        public decimal? DiscountValue { get; set; }

        // For Buy X Get Y
        public int? BuyQty { get; set; }
        public int? FreeQty { get; set; }

        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }

        public bool IsActive { get; set; }

        // item / category / brand / all
        public string ApplyTo { get; set; } = string.Empty;

        // Navigation
        public ICollection<PromotionTarget>? PromotionTargets { get; set; }
    }
}