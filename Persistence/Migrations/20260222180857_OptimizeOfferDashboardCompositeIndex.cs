using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Persistence.Migrations
{
    /// <inheritdoc />
    public partial class OptimizeOfferDashboardCompositeIndex : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Offers_IsDeleted_CreatedAt",
                table: "Offers");

            migrationBuilder.DropIndex(
                name: "IX_Offers_IsDeleted_Status",
                table: "Offers");

            migrationBuilder.CreateIndex(
                name: "IX_Offers_IsDeleted_Status_CategoryId_CreatedAt",
                table: "Offers",
                columns: new[] { "IsDeleted", "Status", "CategoryId", "CreatedAt" },
                descending: new[] { false, false, false, true });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Offers_IsDeleted_Status_CategoryId_CreatedAt",
                table: "Offers");

            //migrationBuilder.CreateIndex(
            //    name: "IX_Offers_IsDeleted_CreatedAt",
            //    table: "Offers",
            //    columns: new[] { "IsDeleted", "CreatedAt" });

            migrationBuilder.CreateIndex(
                name: "IX_Offers_IsDeleted_Status",
                table: "Offers",
                columns: new[] { "IsDeleted", "Status" });
        }
    }
}
