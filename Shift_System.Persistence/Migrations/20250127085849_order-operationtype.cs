using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Shift_System.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class orderoperationtype : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_OrderDetails_Stores_StoreId",
                table: "OrderDetails");

            migrationBuilder.DropIndex(
                name: "IX_OrderDetails_StoreId",
                table: "OrderDetails");

            migrationBuilder.DropColumn(
                name: "StoreId",
                table: "OrderDetails");

            migrationBuilder.AddColumn<Guid>(
                name: "OperationTypeId",
                table: "Orders",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "Quantity",
                table: "OrderDetails",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Orders_OperationTypeId",
                table: "Orders",
                column: "OperationTypeId");

            migrationBuilder.AddForeignKey(
                name: "FK_Orders_OperationTypes_OperationTypeId",
                table: "Orders",
                column: "OperationTypeId",
                principalTable: "OperationTypes",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Orders_OperationTypes_OperationTypeId",
                table: "Orders");

            migrationBuilder.DropIndex(
                name: "IX_Orders_OperationTypeId",
                table: "Orders");

            migrationBuilder.DropColumn(
                name: "OperationTypeId",
                table: "Orders");

            migrationBuilder.AlterColumn<int>(
                name: "Quantity",
                table: "OrderDetails",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddColumn<Guid>(
                name: "StoreId",
                table: "OrderDetails",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_OrderDetails_StoreId",
                table: "OrderDetails",
                column: "StoreId");

            migrationBuilder.AddForeignKey(
                name: "FK_OrderDetails_Stores_StoreId",
                table: "OrderDetails",
                column: "StoreId",
                principalTable: "Stores",
                principalColumn: "Id");
        }
    }
}
