using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Eletronic_Api.Migrations
{
    /// <inheritdoc />
    public partial class AddCookingOil500ml : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Seed a ready-to-purchase product. Opening stock is zero because
            // inventory must be added through a purchase transaction.
            migrationBuilder.Sql(@"
                INSERT INTO `Categories` (`CategoryName`, `Description`, `Image`, `Status`)
                SELECT 'Cooking Oil', 'Cooking oil products', NULL, 1
                WHERE NOT EXISTS (SELECT 1 FROM `Categories` WHERE `CategoryName` = 'Cooking Oil');");

            migrationBuilder.Sql(@"
                INSERT INTO `Brands` (`Description`, `BrandName`, `Image`, `IsActive`)
                SELECT 'Generic cooking-oil brand', 'Generic', NULL, 1
                WHERE NOT EXISTS (SELECT 1 FROM `Brands` WHERE `BrandName` = 'Generic');");

            migrationBuilder.Sql(@"
                INSERT INTO `Products`
                    (`BrandID`, `CategoryID`, `BarcodeNumber`, `ProductName`, `StockQuantity`, `Price`, `RetailPrice`, `WholesalePrice`, `StockUnit`, `PackageUnit`, `UnitsPerPackage`, `Unit`, `Note`, `Description`, `Image`, `IsActive`)
                SELECT b.`BrandID`, c.`CategoryID`, 'OIL-500ML', 'ប្រេងឆា 500ml', 0, 1, 1, 23, 'ដប', 'កេះ', 24, 'ដប',
                       '1 កេះ = 24 ដប', 'Cooking oil 500ml', '/default.png', 1
                FROM `Brands` b CROSS JOIN `Categories` c
                WHERE b.`BrandName` = 'Generic' AND c.`CategoryName` = 'Cooking Oil'
                  AND NOT EXISTS (SELECT 1 FROM `Products` WHERE `ProductName` = 'ប្រេងឆា 500ml');");

            migrationBuilder.Sql(@"
                INSERT INTO `ProductUnits`
                    (`ProductID`, `UnitName`, `ConversionToBaseUnit`, `RetailPrice`, `WholesalePrice`, `Barcode`, `IsDefaultSellingUnit`, `IsActive`)
                SELECT `ProductID`, 'ដប', 1, 1, 1, NULL, 1, 1
                FROM `Products` WHERE `ProductName` = 'ប្រេងឆា 500ml'
                ON DUPLICATE KEY UPDATE `ConversionToBaseUnit` = 1, `IsActive` = 1;");

            migrationBuilder.Sql(@"
                INSERT INTO `ProductUnits`
                    (`ProductID`, `UnitName`, `ConversionToBaseUnit`, `RetailPrice`, `WholesalePrice`, `Barcode`, `IsDefaultSellingUnit`, `IsActive`)
                SELECT `ProductID`, 'កេះ', 24, 23, 23, NULL, 0, 1
                FROM `Products` WHERE `ProductName` = 'ប្រេងឆា 500ml'
                ON DUPLICATE KEY UPDATE `ConversionToBaseUnit` = 24, `IsActive` = 1;");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Do not delete a product or inventory that may already have transactions.
        }
    }
}
