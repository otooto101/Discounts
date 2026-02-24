using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddIsDeletedToInventory : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsDeleted",
                table: "OfferInventories",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.CreateIndex(
                name: "IX_OfferInventories_IsDeleted_AvailableCouponsCount",
                table: "OfferInventories",
                columns: new[] { "IsDeleted", "AvailableCouponsCount" },
                filter: "[IsDeleted] = 0 AND [AvailableCouponsCount] > 0");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_OfferInventories_IsDeleted_AvailableCouponsCount",
                table: "OfferInventories");

            migrationBuilder.DropColumn(
                name: "IsDeleted",
                table: "OfferInventories");
        }
    }
}
