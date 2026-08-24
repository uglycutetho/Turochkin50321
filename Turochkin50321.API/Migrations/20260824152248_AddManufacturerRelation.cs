using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Turochkin50321.API.Migrations
{
    /// <inheritdoc />
    public partial class AddManufacturerRelation : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "ManufacturerId",
                table: "XRays",
                type: "INTEGER",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_XRays_ManufacturerId",
                table: "XRays",
                column: "ManufacturerId");

            migrationBuilder.AddForeignKey(
                name: "FK_XRays_Manufacturers_ManufacturerId",
                table: "XRays",
                column: "ManufacturerId",
                principalTable: "Manufacturers",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_XRays_Manufacturers_ManufacturerId",
                table: "XRays");

            migrationBuilder.DropIndex(
                name: "IX_XRays_ManufacturerId",
                table: "XRays");

            migrationBuilder.DropColumn(
                name: "ManufacturerId",
                table: "XRays");
        }
    }
}
