using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Persistence.Migrations
{
    /// <inheritdoc />
    public partial class RemoveQueryFilterOnIndexOffer : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Coupons_CustomerId_Status_PurchasedAt",
                table: "Coupons");

            migrationBuilder.CreateIndex(
                name: "IX_Coupons_CustomerId_Status_PurchasedAt",
                table: "Coupons",
                columns: new[] { "CustomerId", "Status", "PurchasedAt" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Coupons_CustomerId_Status_PurchasedAt",
                table: "Coupons");

            migrationBuilder.CreateIndex(
                name: "IX_Coupons_CustomerId_Status_PurchasedAt",
                table: "Coupons",
                columns: new[] { "CustomerId", "Status", "PurchasedAt" },
                filter: "[Status] <> 'Expired'");
        }
    }
}
