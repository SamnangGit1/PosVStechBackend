using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Eletronic_Api.Migrations
{
    /// <inheritdoc />
    public partial class RestockBichengOneBale : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // One bale contains 20 small packets. This is an intentional test restock.
            migrationBuilder.Sql(@"
                UPDATE `Products`
                SET `StockQuantity` = 20,
                    `StockUnit` = 'កញ្ចប់តូច',
                    `PackageUnit` = 'ប៊េ',
                    `UnitsPerPackage` = 20,
                    `IsActive` = 1
                WHERE `ProductName` = 'ប៊ីចេង';");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Test restocks do not have a safe automatic reversal.
        }
    }
}
