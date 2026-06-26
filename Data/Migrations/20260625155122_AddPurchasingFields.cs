using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Storeman.Migrations
{
    /// <inheritdoc />
    public partial class AddPurchasingFields : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "ExpectedDeliveryDate",
                table: "SystemNodeComponents",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "OrderDate",
                table: "SystemNodeComponents",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "Ordered",
                table: "SystemNodeComponents",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "QuoteDocumentPath",
                table: "SystemNodeComponents",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<DateTime>(
                name: "QuoteReceivedDate",
                table: "SystemNodeComponents",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "QuoteRequestedBy",
                table: "SystemNodeComponents",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<DateTime>(
                name: "QuoteRequestedDate",
                table: "SystemNodeComponents",
                type: "datetime2",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ExpectedDeliveryDate",
                table: "SystemNodeComponents");

            migrationBuilder.DropColumn(
                name: "OrderDate",
                table: "SystemNodeComponents");

            migrationBuilder.DropColumn(
                name: "Ordered",
                table: "SystemNodeComponents");

            migrationBuilder.DropColumn(
                name: "QuoteDocumentPath",
                table: "SystemNodeComponents");

            migrationBuilder.DropColumn(
                name: "QuoteReceivedDate",
                table: "SystemNodeComponents");

            migrationBuilder.DropColumn(
                name: "QuoteRequestedBy",
                table: "SystemNodeComponents");

            migrationBuilder.DropColumn(
                name: "QuoteRequestedDate",
                table: "SystemNodeComponents");
        }
    }
}
