using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Shift_System.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class Mig4768798763433456765 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsRejected",
                table: "OrdersMarkets",
                type: "bit",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "RejectedAnswer",
                table: "OrdersMarkets",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsRejected",
                table: "OrdersMarkets");

            migrationBuilder.DropColumn(
                name: "RejectedAnswer",
                table: "OrdersMarkets");
        }
    }
}
