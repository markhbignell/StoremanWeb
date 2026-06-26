using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Storeman.Migrations
{
    /// <inheritdoc />
    public partial class RemoveOldComponentSystemLink : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Components_SystemNodes_SystemNodeId",
                table: "Components");

            migrationBuilder.DropColumn(
                name: "Quantity",
                table: "Components");

            migrationBuilder.AlterColumn<int>(
                name: "SystemNodeId",
                table: "Components",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddForeignKey(
                name: "FK_Components_SystemNodes_SystemNodeId",
                table: "Components",
                column: "SystemNodeId",
                principalTable: "SystemNodes",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Components_SystemNodes_SystemNodeId",
                table: "Components");

            migrationBuilder.AlterColumn<int>(
                name: "SystemNodeId",
                table: "Components",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Quantity",
                table: "Components",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddForeignKey(
                name: "FK_Components_SystemNodes_SystemNodeId",
                table: "Components",
                column: "SystemNodeId",
                principalTable: "SystemNodes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
