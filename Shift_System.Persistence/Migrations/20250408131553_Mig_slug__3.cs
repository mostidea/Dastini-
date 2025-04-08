using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Shift_System.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class Mig_slug__3 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Slug",
                table: "WebSiteSettings",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Slug",
                table: "UserLogs",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Slug",
                table: "Tickets",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Slug",
                table: "TicketMarkets",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Slug",
                table: "TicketAnswers",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Slug",
                table: "SubCategories",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Slug",
                table: "StoresLicences",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Slug",
                table: "Stores",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Slug",
                table: "Sliders",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Slug",
                table: "ShiftLists",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Slug",
                table: "ProductStockOfStores",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Slug",
                table: "ProductImages",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Slug",
                table: "PaymentCards",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Slug",
                table: "OrdersMarkets",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Slug",
                table: "Orders",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Slug",
                table: "OrderDetails",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Slug",
                table: "OrderDetailMarkets",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Slug",
                table: "OperationTypes",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Slug",
                table: "Notifications",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Slug",
                table: "Neighbourhoods",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Slug",
                table: "ModulePackages",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Slug",
                table: "ModuleOfStores",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Slug",
                table: "MainCategories",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Slug",
                table: "Favourites",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Slug",
                table: "Districts",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Slug",
                table: "Coupons",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Slug",
                table: "Cities",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Slug",
                table: "Categories",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Slug",
                table: "Brands",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Slug",
                table: "Banners",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Slug",
                table: "Addresses",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Slug",
                table: "WebSiteSettings");

            migrationBuilder.DropColumn(
                name: "Slug",
                table: "UserLogs");

            migrationBuilder.DropColumn(
                name: "Slug",
                table: "Tickets");

            migrationBuilder.DropColumn(
                name: "Slug",
                table: "TicketMarkets");

            migrationBuilder.DropColumn(
                name: "Slug",
                table: "TicketAnswers");

            migrationBuilder.DropColumn(
                name: "Slug",
                table: "SubCategories");

            migrationBuilder.DropColumn(
                name: "Slug",
                table: "StoresLicences");

            migrationBuilder.DropColumn(
                name: "Slug",
                table: "Stores");

            migrationBuilder.DropColumn(
                name: "Slug",
                table: "Sliders");

            migrationBuilder.DropColumn(
                name: "Slug",
                table: "ShiftLists");

            migrationBuilder.DropColumn(
                name: "Slug",
                table: "ProductStockOfStores");

            migrationBuilder.DropColumn(
                name: "Slug",
                table: "ProductImages");

            migrationBuilder.DropColumn(
                name: "Slug",
                table: "PaymentCards");

            migrationBuilder.DropColumn(
                name: "Slug",
                table: "OrdersMarkets");

            migrationBuilder.DropColumn(
                name: "Slug",
                table: "Orders");

            migrationBuilder.DropColumn(
                name: "Slug",
                table: "OrderDetails");

            migrationBuilder.DropColumn(
                name: "Slug",
                table: "OrderDetailMarkets");

            migrationBuilder.DropColumn(
                name: "Slug",
                table: "OperationTypes");

            migrationBuilder.DropColumn(
                name: "Slug",
                table: "Notifications");

            migrationBuilder.DropColumn(
                name: "Slug",
                table: "Neighbourhoods");

            migrationBuilder.DropColumn(
                name: "Slug",
                table: "ModulePackages");

            migrationBuilder.DropColumn(
                name: "Slug",
                table: "ModuleOfStores");

            migrationBuilder.DropColumn(
                name: "Slug",
                table: "MainCategories");

            migrationBuilder.DropColumn(
                name: "Slug",
                table: "Favourites");

            migrationBuilder.DropColumn(
                name: "Slug",
                table: "Districts");

            migrationBuilder.DropColumn(
                name: "Slug",
                table: "Coupons");

            migrationBuilder.DropColumn(
                name: "Slug",
                table: "Cities");

            migrationBuilder.DropColumn(
                name: "Slug",
                table: "Categories");

            migrationBuilder.DropColumn(
                name: "Slug",
                table: "Brands");

            migrationBuilder.DropColumn(
                name: "Slug",
                table: "Banners");

            migrationBuilder.DropColumn(
                name: "Slug",
                table: "Addresses");
        }
    }
}
