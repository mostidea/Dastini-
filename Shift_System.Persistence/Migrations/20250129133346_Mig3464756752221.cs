using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Shift_System.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class Mig3464756752221 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "OperationTypeId",
                table: "ModuleOfStores",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_ModuleOfStores_OperationTypeId",
                table: "ModuleOfStores",
                column: "OperationTypeId");

            migrationBuilder.AddForeignKey(
                name: "FK_ModuleOfStores_OperationTypes_OperationTypeId",
                table: "ModuleOfStores",
                column: "OperationTypeId",
                principalTable: "OperationTypes",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ModuleOfStores_OperationTypes_OperationTypeId",
                table: "ModuleOfStores");

            migrationBuilder.DropIndex(
                name: "IX_ModuleOfStores_OperationTypeId",
                table: "ModuleOfStores");

            migrationBuilder.DropColumn(
                name: "OperationTypeId",
                table: "ModuleOfStores");
        }
    }
}
