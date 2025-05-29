using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Shift_System.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class mig5465765875685686765765 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "YurticiCargoKey",
                table: "OrdersMarkets",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "YurticiInvoiceKey",
                table: "OrdersMarkets",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "YurticiJobId",
                table: "OrdersMarkets",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "YurticiCargoKey",
                table: "OrdersMarkets");

            migrationBuilder.DropColumn(
                name: "YurticiInvoiceKey",
                table: "OrdersMarkets");

            migrationBuilder.DropColumn(
                name: "YurticiJobId",
                table: "OrdersMarkets");
        }
    }
}
