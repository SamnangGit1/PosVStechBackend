using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Eletronic_Api.Model
{
    public class PromotionTarget
    {
        [Key]
        public int PromotionTargetID { get; set; }

     
        public int PromotionID { get; set; }

        public int? ItemID { get; set; }
        public int? CategoryID { get; set; }
        public int? BrandID { get; set; }

        public Promotion? Promotion { get; set; }
    }
}
