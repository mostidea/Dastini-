using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Shift_System.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class mİ54Y4545GH5333 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Campaigns_Categories_CategoryId",
                table: "Campaigns");

            migrationBuilder.DropForeignKey(
                name: "FK_Campaigns_Categories_CategoryId1",
                table: "Campaigns");

            migrationBuilder.DropForeignKey(
                name: "FK_Campaigns_MainCategories_MainCategoryId",
                table: "Campaigns");

            migrationBuilder.DropForeignKey(
                name: "FK_Campaigns_MainCategories_MainCategoryId1",
                table: "Campaigns");

            migrationBuilder.DropIndex(
                name: "IX_Campaigns_CategoryId",
                table: "Campaigns");

            migrationBuilder.DropIndex(
                name: "IX_Campaigns_CategoryId1",
                table: "Campaigns");

            migrationBuilder.DropIndex(
                name: "IX_Campaigns_MainCategoryId",
                table: "Campaigns");

            migrationBuilder.DropIndex(
                name: "IX_Campaigns_MainCategoryId1",
                table: "Campaigns");

            migrationBuilder.DropColumn(
                name: "CategoryId",
                table: "Campaigns");

            migrationBuilder.DropColumn(
                name: "CategoryId1",
                table: "Campaigns");

            migrationBuilder.DropColumn(
                name: "MainCategoryId",
                table: "Campaigns");

            migrationBuilder.DropColumn(
                name: "MainCategoryId1",
                table: "Campaigns");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "CategoryId",
                table: "Campaigns",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "CategoryId1",
                table: "Campaigns",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "MainCategoryId",
                table: "Campaigns",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "MainCategoryId1",
                table: "Campaigns",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Campaigns_CategoryId",
                table: "Campaigns",
                column: "CategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_Campaigns_CategoryId1",
                table: "Campaigns",
                column: "CategoryId1");

            migrationBuilder.CreateIndex(
                name: "IX_Campaigns_MainCategoryId",
                table: "Campaigns",
                column: "MainCategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_Campaigns_MainCategoryId1",
                table: "Campaigns",
                column: "MainCategoryId1");

            migrationBuilder.AddForeignKey(
                name: "FK_Campaigns_Categories_CategoryId",
                table: "Campaigns",
                column: "CategoryId",
                principalTable: "Categories",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Campaigns_Categories_CategoryId1",
                table: "Campaigns",
                column: "CategoryId1",
                principalTable: "Categories",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Campaigns_MainCategories_MainCategoryId",
                table: "Campaigns",
                column: "MainCategoryId",
                principalTable: "MainCategories",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Campaigns_MainCategories_MainCategoryId1",
                table: "Campaigns",
                column: "MainCategoryId1",
                principalTable: "MainCategories",
                principalColumn: "Id");
        }
    }
}
