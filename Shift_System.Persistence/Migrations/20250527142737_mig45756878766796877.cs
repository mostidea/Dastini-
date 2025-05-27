using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Shift_System.Persistence.Migrations
{
  /// <inheritdoc />
  public partial class mig45756878766796877 : Migration
  {
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
      migrationBuilder.RenameColumn(
          name: "MNGZplContentJson",
          table: "OrdersMarkets",
          newName: "DHLZplContentJson");

      migrationBuilder.RenameColumn(
          name: "MNGShipperBranchCode",
          table: "OrdersMarkets",
          newName: "DHLShipperBranchCode");

      migrationBuilder.RenameColumn(
          name: "MNGReferenceId",
          table: "OrdersMarkets",
          newName: "DHLReferenceId");

      migrationBuilder.RenameColumn(
          name: "MNGOrderInvoiceId",
          table: "OrdersMarkets",
          newName: "DHLOrderInvoiceId");

      migrationBuilder.RenameColumn(
          name: "MNGBarcoded",
          table: "OrdersMarkets",
          newName: "DHLBarcoded");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
      migrationBuilder.RenameColumn(
          name: "DHLZplContentJson",
          table: "OrdersMarkets",
          newName: "MNGZplContentJson");

      migrationBuilder.RenameColumn(
          name: "DHLShipperBranchCode",
          table: "OrdersMarkets",
          newName: "MNGShipperBranchCode");

      migrationBuilder.RenameColumn(
          name: "DHLReferenceId",
          table: "OrdersMarkets",
          newName: "MNGReferenceId");

      migrationBuilder.RenameColumn(
          name: "DHLOrderInvoiceId",
          table: "OrdersMarkets",
          newName: "MNGOrderInvoiceId");

      migrationBuilder.RenameColumn(
          name: "DHLBarcoded",
          table: "OrdersMarkets",
          newName: "MNGBarcoded");
    }
  }
}
