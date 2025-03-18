using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Shift_System.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class Mig98707895465 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "CouponId",
                table: "OrdersMarkets",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_OrdersMarkets_CouponId",
                table: "OrdersMarkets",
                column: "CouponId");

            migrationBuilder.AddForeignKey(
                name: "FK_OrdersMarkets_Coupons_CouponId",
                table: "OrdersMarkets",
                column: "CouponId",
                principalTable: "Coupons",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_OrdersMarkets_Coupons_CouponId",
                table: "OrdersMarkets");

            migrationBuilder.DropIndex(
                name: "IX_OrdersMarkets_CouponId",
                table: "OrdersMarkets");

            migrationBuilder.DropColumn(
                name: "CouponId",
                table: "OrdersMarkets");
        }
    }
}
