using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PropertyManagementSystem.Migrations
{
    /// <inheritdoc />
    public partial class NewTables : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "PaidAmount",
                table: "Payment");

            migrationBuilder.RenameColumn(
                name: "Status",
                table: "Payment",
                newName: "BuyerName");

            migrationBuilder.RenameColumn(
                name: "ReferenceNo",
                table: "Payment",
                newName: "Reference");

            migrationBuilder.RenameColumn(
                name: "PropertyId",
                table: "Payment",
                newName: "BuyerCNIC");

            migrationBuilder.AlterColumn<DateOnly>(
                name: "PurchaseDate",
                table: "Property",
                type: "date",
                nullable: false,
                oldClrType: typeof(DateTime),
                oldType: "datetime2");

            migrationBuilder.AddColumn<int>(
                name: "BuyerCNIC",
                table: "Property",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "BuyerName",
                table: "Property",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AlterColumn<DateOnly>(
                name: "PaymentDate",
                table: "Payment",
                type: "date",
                nullable: false,
                oldClrType: typeof(DateTime),
                oldType: "datetime2");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "BuyerCNIC",
                table: "Property");

            migrationBuilder.DropColumn(
                name: "BuyerName",
                table: "Property");

            migrationBuilder.RenameColumn(
                name: "Reference",
                table: "Payment",
                newName: "ReferenceNo");

            migrationBuilder.RenameColumn(
                name: "BuyerName",
                table: "Payment",
                newName: "Status");

            migrationBuilder.RenameColumn(
                name: "BuyerCNIC",
                table: "Payment",
                newName: "PropertyId");

            migrationBuilder.AlterColumn<DateTime>(
                name: "PurchaseDate",
                table: "Property",
                type: "datetime2",
                nullable: false,
                oldClrType: typeof(DateOnly),
                oldType: "date");

            migrationBuilder.AlterColumn<DateTime>(
                name: "PaymentDate",
                table: "Payment",
                type: "datetime2",
                nullable: false,
                oldClrType: typeof(DateOnly),
                oldType: "date");

            migrationBuilder.AddColumn<decimal>(
                name: "PaidAmount",
                table: "Payment",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);
        }
    }
}
