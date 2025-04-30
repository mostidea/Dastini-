using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Shift_System.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class Mig_75856946768 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "TCNo",
                table: "OrdersMarkets",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TaxNumber",
                table: "OrdersMarkets",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TCNo",
                table: "AspNetUsers",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TaxNumber",
                table: "AspNetUsers",
                type: "int",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "TCNo",
                table: "OrdersMarkets");

            migrationBuilder.DropColumn(
                name: "TaxNumber",
                table: "OrdersMarkets");

            migrationBuilder.DropColumn(
                name: "TCNo",
                table: "AspNetUsers");

            migrationBuilder.DropColumn(
                name: "TaxNumber",
                table: "AspNetUsers");
        }
    }
}
