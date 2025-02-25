using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Shift_System.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class Mig232432 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "NeighbourhoodId",
                table: "OrdersMarkets",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_OrdersMarkets_NeighbourhoodId",
                table: "OrdersMarkets",
                column: "NeighbourhoodId");

            migrationBuilder.AddForeignKey(
                name: "FK_OrdersMarkets_Neighbourhoods_NeighbourhoodId",
                table: "OrdersMarkets",
                column: "NeighbourhoodId",
                principalTable: "Neighbourhoods",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_OrdersMarkets_Neighbourhoods_NeighbourhoodId",
                table: "OrdersMarkets");

            migrationBuilder.DropIndex(
                name: "IX_OrdersMarkets_NeighbourhoodId",
                table: "OrdersMarkets");

            migrationBuilder.DropColumn(
                name: "NeighbourhoodId",
                table: "OrdersMarkets");
        }
    }
}
