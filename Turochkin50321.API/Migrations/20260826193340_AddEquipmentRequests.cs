using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Turochkin50321.API.Migrations
{
    /// <inheritdoc />
    public partial class AddEquipmentRequests : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "EquipmentRequests",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    UserEmail = table.Column<string>(type: "TEXT", nullable: true),
                    Organization = table.Column<string>(type: "TEXT", nullable: false),
                    ContactPerson = table.Column<string>(type: "TEXT", nullable: false),
                    Phone = table.Column<string>(type: "TEXT", nullable: false),
                    Email = table.Column<string>(type: "TEXT", nullable: false),
                    Comment = table.Column<string>(type: "TEXT", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "TEXT", nullable: false),
                    Status = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EquipmentRequests", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "EquipmentRequestItems",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    EquipmentRequestId = table.Column<int>(type: "INTEGER", nullable: false),
                    EquipmentModelId = table.Column<int>(type: "INTEGER", nullable: false),
                    EquipmentModelName = table.Column<string>(type: "TEXT", nullable: false),
                    Quantity = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EquipmentRequestItems", x => x.Id);
                    table.ForeignKey(
                        name: "FK_EquipmentRequestItems_EquipmentRequests_EquipmentRequestId",
                        column: x => x.EquipmentRequestId,
                        principalTable: "EquipmentRequests",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_EquipmentRequestItems_EquipmentRequestId",
                table: "EquipmentRequestItems",
                column: "EquipmentRequestId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "EquipmentRequestItems");

            migrationBuilder.DropTable(
                name: "EquipmentRequests");
        }
    }
}
