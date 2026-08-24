using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Turochkin50321.API.Migrations
{
    /// <inheritdoc />
    public partial class RemoveOldManufacturerField : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Manufacturer",
                table: "XRays");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Manufacturer",
                table: "XRays",
                type: "TEXT",
                nullable: true);
        }
    }
}
