using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Shift_System.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class Mig457568733465655 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_OrdersMarkets_Cities_CityId",
                table: "OrdersMarkets");

            migrationBuilder.AddColumn<string>(
                name: "AddressLine1",
                table: "OrdersMarkets",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "AddressLine2",
                table: "OrdersMarkets",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "DistrictId",
                table: "OrdersMarkets",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PostalCode",
                table: "OrdersMarkets",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_OrdersMarkets_DistrictId",
                table: "OrdersMarkets",
                column: "DistrictId");

            migrationBuilder.AddForeignKey(
                name: "FK_OrdersMarkets_Cities_CityId",
                table: "OrdersMarkets",
                column: "CityId",
                principalTable: "Cities",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_OrdersMarkets_Districts_DistrictId",
                table: "OrdersMarkets",
                column: "DistrictId",
                principalTable: "Districts",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_OrdersMarkets_Cities_CityId",
                table: "OrdersMarkets");

            migrationBuilder.DropForeignKey(
                name: "FK_OrdersMarkets_Districts_DistrictId",
                table: "OrdersMarkets");

            migrationBuilder.DropIndex(
                name: "IX_OrdersMarkets_DistrictId",
                table: "OrdersMarkets");

            migrationBuilder.DropColumn(
                name: "AddressLine1",
                table: "OrdersMarkets");

            migrationBuilder.DropColumn(
                name: "AddressLine2",
                table: "OrdersMarkets");

            migrationBuilder.DropColumn(
                name: "DistrictId",
                table: "OrdersMarkets");

            migrationBuilder.DropColumn(
                name: "PostalCode",
                table: "OrdersMarkets");

            migrationBuilder.AddForeignKey(
                name: "FK_OrdersMarkets_Cities_CityId",
                table: "OrdersMarkets",
                column: "CityId",
                principalTable: "Cities",
                principalColumn: "Id");
        }
    }
}
