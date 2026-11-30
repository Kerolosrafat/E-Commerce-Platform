using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Bookito.DAL.Migrations
{
    /// <inheritdoc />
    public partial class AddCategorySlugAndProductLanguage : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Language",
                table: "Product",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "English");

            migrationBuilder.AddColumn<int>(
                name: "PublicationYear",
                table: "Product",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Slug",
                table: "Categories",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Product_Language",
                table: "Product",
                column: "Language");

            migrationBuilder.CreateIndex(
                name: "IX_Categories_Slug",
                table: "Categories",
                column: "Slug");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Product_Language",
                table: "Product");

            migrationBuilder.DropIndex(
                name: "IX_Categories_Slug",
                table: "Categories");

            migrationBuilder.DropColumn(
                name: "Language",
                table: "Product");

            migrationBuilder.DropColumn(
                name: "PublicationYear",
                table: "Product");

            migrationBuilder.DropColumn(
                name: "Slug",
                table: "Categories");
        }
    }
}
