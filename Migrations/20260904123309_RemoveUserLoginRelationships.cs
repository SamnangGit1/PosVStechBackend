using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Eletronic_Api.Migrations
{
    /// <inheritdoc />
    public partial class RemoveUserLoginRelationships : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // The existing cloud schema already has these relationships removed.
            // Leave this migration empty so EF records it and can apply the
            // following ProductUnits migration without trying to drop objects
            // which do not exist in the cloud MySQL database.
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_LoginSessions_UserID",
                table: "LoginSessions",
                column: "UserID");

            migrationBuilder.CreateIndex(
                name: "IX_LoginActivities_UserID",
                table: "LoginActivities",
                column: "UserID");

            migrationBuilder.AddForeignKey(
                name: "FK_LoginActivities_Users_UserID",
                table: "LoginActivities",
                column: "UserID",
                principalTable: "Users",
                principalColumn: "UserID",
                onDelete: ReferentialAction.SetNull);

            migrationBuilder.AddForeignKey(
                name: "FK_LoginSessions_Users_UserID",
                table: "LoginSessions",
                column: "UserID",
                principalTable: "Users",
                principalColumn: "UserID",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
