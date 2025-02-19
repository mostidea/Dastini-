using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Shift_System.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class Mig54761311313 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsMarket",
                table: "OrdersMarkets");

            migrationBuilder.AddColumn<string>(
                name: "OrderNumber",
                table: "OrdersMarkets",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "OrderNumber",
                table: "OrdersMarkets");

            migrationBuilder.AddColumn<bool>(
                name: "IsMarket",
                table: "OrdersMarkets",
                type: "bit",
                nullable: true);
        }
    }
}
