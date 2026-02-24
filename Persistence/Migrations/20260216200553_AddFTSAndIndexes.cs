using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddFTSAndIndexes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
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

            migrationBuilder.CreateIndex(
                name: "IX_Offers_Title_FTS",
                table: "Offers",
                column: "Title");

            migrationBuilder.Sql("CREATE FULLTEXT CATALOG OfferCatalog AS DEFAULT;", suppressTransaction: true);

            migrationBuilder.Sql(
                "CREATE FULLTEXT INDEX ON Offers(Title, Description) " +
                "KEY INDEX PK_Offers " + 
                "ON OfferCatalog;", suppressTransaction: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("DROP FULLTEXT INDEX ON Offers;", suppressTransaction: true);
            migrationBuilder.Sql("DROP FULLTEXT CATALOG OfferCatalog;", suppressTransaction: true);

            migrationBuilder.DropIndex(
                name: "IX_Offers_CreatedAt",
                table: "Offers");

            migrationBuilder.DropIndex(
                name: "IX_Offers_DiscountedPrice",
                table: "Offers");

            migrationBuilder.DropIndex(
                name: "IX_Offers_Status_EndDate",
                table: "Offers");

            migrationBuilder.DropIndex(
                name: "IX_Offers_Title_FTS",
                table: "Offers");
        }
    }
}
