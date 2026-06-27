using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Storeman.Migrations
{
    /// <inheritdoc />
    public partial class AddPurchaseOrderFieldsToSupplierQuote : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "PurchaseOrderDate",
                table: "SupplierQuotes",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PurchaseOrderNumber",
                table: "SupplierQuotes",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "PurchaseOrderPath",
                table: "SupplierQuotes",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<bool>(
                name: "PurchaseOrderRaised",
                table: "SupplierQuotes",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "PurchaseOrderDate",
                table: "SupplierQuotes");

            migrationBuilder.DropColumn(
                name: "PurchaseOrderNumber",
                table: "SupplierQuotes");

            migrationBuilder.DropColumn(
                name: "PurchaseOrderPath",
                table: "SupplierQuotes");

            migrationBuilder.DropColumn(
                name: "PurchaseOrderRaised",
                table: "SupplierQuotes");
        }
    }
}
