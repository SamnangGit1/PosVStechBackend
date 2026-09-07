using Eletronic_Api.Data;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Eletronic_Api.Migrations
{
    [DbContext(typeof(APIContext))]
    [Migration("20260905203000_UpdateCaseUnitAndCookingOilPrices")]
    public partial class UpdateCaseUnitAndCookingOilPrices : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Rename the old unit in existing purchase records before removing
            // the legacy unit configuration, so stock reversals stay correct.
            migrationBuilder.Sql("UPDATE `PurchaseDetails` SET `Unit` = 'កេះ' WHERE `Unit` = 'ប្រអប់';");

            // If both names were configured for one product, retain the new one.
            migrationBuilder.Sql(@"
                DELETE oldUnit FROM `ProductUnits` oldUnit
                INNER JOIN `ProductUnits` newUnit
                    ON newUnit.`ProductID` = oldUnit.`ProductID`
                   AND newUnit.`UnitName` = 'កេះ'
                WHERE oldUnit.`UnitName` = 'ប្រអប់';");

            migrationBuilder.Sql("UPDATE `ProductUnits` SET `UnitName` = 'កេះ' WHERE `UnitName` = 'ប្រអប់';");
            migrationBuilder.Sql(@"
                UPDATE `Products`
                SET `PackageUnit` = 'កេះ',
                    `Note` = REPLACE(COALESCE(`Note`, ''), 'ប្រអប់', 'កេះ')
                WHERE `PackageUnit` = 'ប្រអប់';");

            // Cooking oil: 1 bottle is $1; 1 case contains 24 bottles and is $23.
            migrationBuilder.Sql(@"
                UPDATE `Products`
                SET `Price` = 1,
                    `RetailPrice` = 1,
                    `WholesalePrice` = 23,
                    `StockUnit` = 'ដប',
                    `PackageUnit` = 'កេះ',
                    `UnitsPerPackage` = 24,
                    `Unit` = 'ដប',
                    `Note` = '1 កេះ = 24 ដប',
                    `IsActive` = 1
                WHERE `ProductName` = 'ប្រេងឆា 500ml';");

            migrationBuilder.Sql(@"
                UPDATE `ProductUnits` units
                INNER JOIN `Products` product ON product.`ProductID` = units.`ProductID`
                SET units.`ConversionToBaseUnit` = 1,
                    units.`RetailPrice` = 1,
                    units.`WholesalePrice` = 1,
                    units.`IsDefaultSellingUnit` = 1,
                    units.`IsActive` = 1
                WHERE product.`ProductName` = 'ប្រេងឆា 500ml' AND units.`UnitName` = 'ដប';");

            migrationBuilder.Sql(@"
                INSERT INTO `ProductUnits`
                    (`ProductID`, `UnitName`, `ConversionToBaseUnit`, `RetailPrice`, `WholesalePrice`, `Barcode`, `IsDefaultSellingUnit`, `IsActive`)
                SELECT `ProductID`, 'កេះ', 24, 23, 23, NULL, 0, 1
                FROM `Products` WHERE `ProductName` = 'ប្រេងឆា 500ml'
                ON DUPLICATE KEY UPDATE
                    `ConversionToBaseUnit` = 24,
                    `RetailPrice` = 23,
                    `WholesalePrice` = 23,
                    `IsDefaultSellingUnit` = 0,
                    `IsActive` = 1;");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Unit names and prices may already be used by transactions; do not reverse them automatically.
        }
    }
}
