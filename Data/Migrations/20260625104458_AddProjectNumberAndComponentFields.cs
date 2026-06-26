using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Storeman.Migrations
{
    /// <inheritdoc />
    public partial class AddProjectNumberAndComponentFields : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ProjectNumber",
                table: "Projects",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "EngineeringPartNumber",
                table: "Components",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Manufacturer",
                table: "Components",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "ManufacturerPartNumber",
                table: "Components",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Notes",
                table: "Components",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<int>(
                name: "Quantity",
                table: "Components",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "SupplierPartNumber",
                table: "Components",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ProjectNumber",
                table: "Projects");

            migrationBuilder.DropColumn(
                name: "EngineeringPartNumber",
                table: "Components");

            migrationBuilder.DropColumn(
                name: "Manufacturer",
                table: "Components");

            migrationBuilder.DropColumn(
                name: "ManufacturerPartNumber",
                table: "Components");

            migrationBuilder.DropColumn(
                name: "Notes",
                table: "Components");

            migrationBuilder.DropColumn(
                name: "Quantity",
                table: "Components");

            migrationBuilder.DropColumn(
                name: "SupplierPartNumber",
                table: "Components");
        }
    }
}
