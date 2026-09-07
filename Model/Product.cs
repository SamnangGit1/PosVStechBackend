using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace Eletronic_Api.Model
{
    public class Product
    {
        [Key]
        public int ProductID { get; set; }
        public int BrandID { get; set; }
        public int CategoryID { get; set; }
        public string? BarcodeNumber { get; set; }
        [Required]
        public string? ProductName { get; set; }
        public decimal StockQuantity { get; set; }

        // ── Pricing ──────────────────────────────────────────────
        public decimal Price { get; set; }              // Default / Retail price
        public decimal RetailPrice { get; set; }        // Retail price (per unit)
        public decimal WholesalePrice { get; set; }     // Wholesale price (bulk)

        // ── Unit of Measure (e.g. kg, g, bag, box) ───────────────
        public string? StockUnit { get; set; }               // e.g. "kg", "g"
        public string? PackageUnit { get; set; }             // e.g. "box"
        public decimal UnitsPerPackage { get; set; }
        public string? Unit { get; set; }               // Legacy unit
        public string? Note { get; set; }               // Extra note for spice product

        public string? Description { get; set; }

        public DateTime? ManufactureDate { get; set; }
        public DateTime? ExpiryDate { get; set; }

        public string? Image { get; set; }
        [NotMapped]
        public IFormFile? ImageFile { get; set; }
        public bool IsActive { get; set; }

        public Brand? Brand { get; set; }
        public Category? Category { get; set; }
        public ICollection<SaleDetail>? OrderDetails { get; set; }
        public ICollection<PurchaseDetail>? PurchaseDetails { get; set; }
        public ICollection<ProductUnit> ProductUnits { get; set; } = new List<ProductUnit>();

        
        [NotMapped]
        [JsonIgnore]
        public string? ProductUnitsJson { get; set; }
    }

}
