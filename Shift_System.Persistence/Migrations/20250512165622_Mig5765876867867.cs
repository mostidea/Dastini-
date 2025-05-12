using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Shift_System.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class Mig5765876867867 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "CargoCompany",
                table: "OrdersMarkets",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "Shipped",
                table: "OrdersMarkets",
                type: "bit",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CargoCompany",
                table: "OrdersMarkets");

            migrationBuilder.DropColumn(
                name: "Shipped",
                table: "OrdersMarkets");
        }
    }
}
