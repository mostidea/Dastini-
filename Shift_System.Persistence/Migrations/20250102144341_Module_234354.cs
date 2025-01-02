using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Shift_System.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class Module_234354 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "ModulePackageId",
                table: "UsersOfModules",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UserId",
                table: "UsersOfModules",
                type: "nvarchar(450)",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_UsersOfModules_ModulePackageId",
                table: "UsersOfModules",
                column: "ModulePackageId");

            migrationBuilder.CreateIndex(
                name: "IX_UsersOfModules_UserId",
                table: "UsersOfModules",
                column: "UserId");

            migrationBuilder.AddForeignKey(
                name: "FK_UsersOfModules_AspNetUsers_UserId",
                table: "UsersOfModules",
                column: "UserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_UsersOfModules_ModulePackages_ModulePackageId",
                table: "UsersOfModules",
                column: "ModulePackageId",
                principalTable: "ModulePackages",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_UsersOfModules_AspNetUsers_UserId",
                table: "UsersOfModules");

            migrationBuilder.DropForeignKey(
                name: "FK_UsersOfModules_ModulePackages_ModulePackageId",
                table: "UsersOfModules");

            migrationBuilder.DropIndex(
                name: "IX_UsersOfModules_ModulePackageId",
                table: "UsersOfModules");

            migrationBuilder.DropIndex(
                name: "IX_UsersOfModules_UserId",
                table: "UsersOfModules");

            migrationBuilder.DropColumn(
                name: "ModulePackageId",
                table: "UsersOfModules");

            migrationBuilder.DropColumn(
                name: "UserId",
                table: "UsersOfModules");
        }
    }
}
