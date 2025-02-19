using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Shift_System.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class mig14235453656555 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "StoreId",
                table: "OrdersMarkets",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_OrdersMarkets_StoreId",
                table: "OrdersMarkets",
                column: "StoreId");

            migrationBuilder.AddForeignKey(
                name: "FK_OrdersMarkets_Stores_StoreId",
                table: "OrdersMarkets",
                column: "StoreId",
                principalTable: "Stores",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_OrdersMarkets_Stores_StoreId",
                table: "OrdersMarkets");

            migrationBuilder.DropIndex(
                name: "IX_OrdersMarkets_StoreId",
                table: "OrdersMarkets");

            migrationBuilder.DropColumn(
                name: "StoreId",
                table: "OrdersMarkets");
        }
    }
}
