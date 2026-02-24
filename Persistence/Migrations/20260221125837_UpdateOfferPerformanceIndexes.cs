using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Persistence.Migrations
{
    /// <inheritdoc />
    public partial class UpdateOfferPerformanceIndexes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Offers_CreatedAt",
                table: "Offers");

            migrationBuilder.DropIndex(
                name: "IX_Offers_DiscountedPrice",
                table: "Offers");

            migrationBuilder.DropIndex(
                name: "IX_Offers_Status_EndDate",
                table: "Offers");

            migrationBuilder.RenameIndex(
                name: "IX_Offers_Title_FTS",
                table: "Offers",
                newName: "IX_Offers_Title");

            migrationBuilder.CreateIndex(
                name: "IX_Offers_DiscountedPrice",
                table: "Offers",
                column: "DiscountedPrice",
                filter: "[IsDeleted] = 0");

            migrationBuilder.CreateIndex(
                name: "IX_Offers_IsDeleted_CreatedAt",
                table: "Offers",
                columns: new[] { "IsDeleted", "CreatedAt" });

            migrationBuilder.CreateIndex(
                name: "IX_Offers_IsDeleted_Status",
                table: "Offers",
                columns: new[] { "IsDeleted", "Status" });

            migrationBuilder.CreateIndex(
                name: "IX_Offers_IsDeleted_Status_EndDate",
                table: "Offers",
                columns: new[] { "IsDeleted", "Status", "EndDate" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Offers_DiscountedPrice",
                table: "Offers");

            migrationBuilder.DropIndex(
                name: "IX_Offers_IsDeleted_CreatedAt",
                table: "Offers");

            migrationBuilder.DropIndex(
                name: "IX_Offers_IsDeleted_Status",
                table: "Offers");

            migrationBuilder.DropIndex(
                name: "IX_Offers_IsDeleted_Status_EndDate",
                table: "Offers");

            migrationBuilder.RenameIndex(
                name: "IX_Offers_Title",
                table: "Offers",
                newName: "IX_Offers_Title_FTS");

            migrationBuilder.CreateIndex(
                name: "IX_Offers_CreatedAt",
                table: "Offers",
                column: "CreatedAt");

            migrationBuilder.CreateIndex(
                name: "IX_Offers_DiscountedPrice",
                table: "Offers",
                column: "DiscountedPrice");

            migrationBuilder.CreateIndex(
                name: "IX_Offers_Status_EndDate",
                table: "Offers",
                columns: new[] { "Status", "EndDate" });
        }
    }
}
