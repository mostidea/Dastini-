using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Shift_System.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class Mig457667455645622 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "MngBarcode",
                table: "OrdersMarkets",
                newName: "MNGShipperBranchCode");

            migrationBuilder.AddColumn<bool>(
                name: "MNGBarcoded",
                table: "OrdersMarkets",
                type: "bit",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "MNGOrderInvoiceId",
                table: "OrdersMarkets",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "MNGReferenceId",
                table: "OrdersMarkets",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "MNGBarcoded",
                table: "OrdersMarkets");

            migrationBuilder.DropColumn(
                name: "MNGOrderInvoiceId",
                table: "OrdersMarkets");

            migrationBuilder.DropColumn(
                name: "MNGReferenceId",
                table: "OrdersMarkets");

            migrationBuilder.RenameColumn(
                name: "MNGShipperBranchCode",
                table: "OrdersMarkets",
                newName: "MngBarcode");
        }
    }
}
