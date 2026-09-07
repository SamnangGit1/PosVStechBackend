using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Eletronic_Api.Migrations
{
    /// <inheritdoc />
    public partial class NormalizeBichengUnits : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Stock is stored in the smallest unit. For ប៊ីចេង:
            // 1 ប៊េ = 4 ថង់ធំ and 1 ថង់ធំ = 5 កញ្ចប់តូច, therefore 1 ប៊េ = 20 កញ្ចប់តូច.
            // The recorded quantity of 1 represented one bale, not one small packet.
            migrationBuilder.Sql(@"
                UPDATE `Products`
                SET `StockQuantity` = `StockQuantity` * 20,
                    `StockUnit` = 'កញ្ចប់តូច',
                    `PackageUnit` = 'ប៊េ',
                    `UnitsPerPackage` = 20,
                    `Unit` = 'កញ្ចប់តូច'
                WHERE `ProductName` = 'ប៊ីចេង' AND `StockQuantity` = 1;");

            migrationBuilder.Sql(@"
                INSERT INTO `ProductUnits`
                    (`ProductID`, `UnitName`, `ConversionToBaseUnit`, `RetailPrice`, `WholesalePrice`, `Barcode`, `IsDefaultSellingUnit`, `IsActive`)
                SELECT `ProductID`, 'កញ្ចប់តូច', 1, `RetailPrice`, `WholesalePrice`, NULL, 1, 1
                FROM `Products` WHERE `ProductName` = 'ប៊ីចេង'
                ON DUPLICATE KEY UPDATE `ConversionToBaseUnit` = 1, `IsActive` = 1;
");
            migrationBuilder.Sql(@"
                INSERT INTO `ProductUnits`
                    (`ProductID`, `UnitName`, `ConversionToBaseUnit`, `RetailPrice`, `WholesalePrice`, `Barcode`, `IsDefaultSellingUnit`, `IsActive`)
                SELECT `ProductID`, 'ថង់ធំ', 5, `RetailPrice`, `WholesalePrice`, NULL, 0, 1
                FROM `Products` WHERE `ProductName` = 'ប៊ីចេង'
                ON DUPLICATE KEY UPDATE `ConversionToBaseUnit` = 5, `IsActive` = 1;
");
            migrationBuilder.Sql(@"
                INSERT INTO `ProductUnits`
                    (`ProductID`, `UnitName`, `ConversionToBaseUnit`, `RetailPrice`, `WholesalePrice`, `Barcode`, `IsDefaultSellingUnit`, `IsActive`)
                SELECT `ProductID`, 'ប៊េ', 20, `RetailPrice`, `WholesalePrice`, NULL, 0, 1
                FROM `Products` WHERE `ProductName` = 'ប៊ីចេង'
                ON DUPLICATE KEY UPDATE `ConversionToBaseUnit` = 20, `IsActive` = 1;");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Inventory history makes this data correction intentionally irreversible.
        }
    }
}
