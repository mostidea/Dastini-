using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Shift_System.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class Mig547613113135222566 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "OperationTypeId",
                table: "OrdersMarkets",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_OrdersMarkets_OperationTypeId",
                table: "OrdersMarkets",
                column: "OperationTypeId");

            migrationBuilder.AddForeignKey(
                name: "FK_OrdersMarkets_OperationTypes_OperationTypeId",
                table: "OrdersMarkets",
                column: "OperationTypeId",
                principalTable: "OperationTypes",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_OrdersMarkets_OperationTypes_OperationTypeId",
                table: "OrdersMarkets");

            migrationBuilder.DropIndex(
                name: "IX_OrdersMarkets_OperationTypeId",
                table: "OrdersMarkets");

            migrationBuilder.DropColumn(
                name: "OperationTypeId",
                table: "OrdersMarkets");
        }
    }
}
