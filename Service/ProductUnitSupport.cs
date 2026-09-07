using System.Text.Json;
using Eletronic_Api.Data;
using Eletronic_Api.Model;
using Microsoft.EntityFrameworkCore;

namespace Eletronic_Api.Service
{
    public static class ProductUnitSupport
    {
        public static decimal ConversionToBase(APIContext context, Product product, string? unit)
        {
            if (product == null || string.IsNullOrWhiteSpace(unit) ||
                string.Equals(unit.Trim(), product.StockUnit?.Trim(), StringComparison.OrdinalIgnoreCase))
                return 1;

            var configured = context.ProductUnits.AsNoTracking().FirstOrDefault(x =>
                x.ProductID == product.ProductID && x.IsActive && x.UnitName == unit.Trim());
            if (configured != null)
                return configured.ConversionToBaseUnit;

            // Existing products continue to work until their units are edited.
            if (string.Equals(unit.Trim(), product.PackageUnit?.Trim(), StringComparison.OrdinalIgnoreCase) && product.UnitsPerPackage > 0)
                return product.UnitsPerPackage;

            return 0;
        }

        public static decimal ToBaseQuantity(APIContext context, Product product, string? unit, decimal quantity) =>
            quantity * ConversionToBase(context, product, unit);

        public static List<ProductUnit>? ParseAndValidate(string? json, string baseUnit, out string? error)
        {
            error = null;
            if (string.IsNullOrWhiteSpace(json)) return null;
            try
            {
                var units = JsonSerializer.Deserialize<List<ProductUnit>>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true }) ?? [];
                if (units.Count == 0) { error = "Configure at least the smallest sellable unit."; return null; }
                if (units.Any(x => string.IsNullOrWhiteSpace(x.UnitName) || x.ConversionToBaseUnit <= 0 || x.RetailPrice < 0 || x.WholesalePrice < 0))
                { error = "Every unit needs a name, positive conversion, and non-negative prices."; return null; }
                if (units.GroupBy(x => x.UnitName.Trim(), StringComparer.OrdinalIgnoreCase).Any(g => g.Count() > 1))
                { error = "A product unit can only be configured once."; return null; }
                if (!units.Any(x => string.Equals(x.UnitName.Trim(), baseUnit.Trim(), StringComparison.OrdinalIgnoreCase) && x.ConversionToBaseUnit == 1))
                { error = "The smallest sellable unit must have a conversion of 1."; return null; }
                return units;
            }
            catch (JsonException) { error = "Product unit configuration is invalid."; return null; }
        }
    }
}
