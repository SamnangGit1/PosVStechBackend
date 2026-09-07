using System.ComponentModel.DataAnnotations;

namespace Eletronic_Api.Model
{
    // A selling/purchasing representation of a product. Stock is always kept in
    // Product.StockQuantity, expressed in the unit with ConversionToBaseUnit = 1.
    public class ProductUnit
    {
        [Key]
        public int ProductUnitID { get; set; }
        [Required]
        public int ProductID { get; set; }
        [Required, MaxLength(100)]
        public string UnitName { get; set; } = string.Empty;
        [Range(typeof(decimal), "0.000001", "79228162514264337593543950335")]
        public decimal ConversionToBaseUnit { get; set; } = 1;
        public decimal RetailPrice { get; set; }
        public decimal WholesalePrice { get; set; }
        public string? Barcode { get; set; }
        public bool IsDefaultSellingUnit { get; set; }
        public bool IsActive { get; set; } = true;

        public Product? Product { get; set; }
    }
}
