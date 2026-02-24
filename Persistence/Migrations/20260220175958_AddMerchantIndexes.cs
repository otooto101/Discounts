using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddMerchantIndexes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_Merchants_CompanyName",
                table: "Merchants",
                column: "CompanyName");

            migrationBuilder.CreateIndex(
                name: "IX_Merchants_ContactEmail",
                table: "Merchants",
                column: "ContactEmail");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Merchants_CompanyName",
                table: "Merchants");

            migrationBuilder.DropIndex(
                name: "IX_Merchants_ContactEmail",
                table: "Merchants");
        }
    }
}
