using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Shift_System.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class mİ54Y4545GH5 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "CategoryId1",
                table: "Campaigns",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "MainCategoryId1",
                table: "Campaigns",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "SubCategoryId1",
                table: "Campaigns",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Campaigns_CategoryId1",
                table: "Campaigns",
                column: "CategoryId1");

            migrationBuilder.CreateIndex(
                name: "IX_Campaigns_MainCategoryId1",
                table: "Campaigns",
                column: "MainCategoryId1");

            migrationBuilder.CreateIndex(
                name: "IX_Campaigns_SubCategoryId1",
                table: "Campaigns",
                column: "SubCategoryId1");

            migrationBuilder.AddForeignKey(
                name: "FK_Campaigns_Categories_CategoryId1",
                table: "Campaigns",
                column: "CategoryId1",
                principalTable: "Categories",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Campaigns_MainCategories_MainCategoryId1",
                table: "Campaigns",
                column: "MainCategoryId1",
                principalTable: "MainCategories",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Campaigns_SubCategories_SubCategoryId1",
                table: "Campaigns",
                column: "SubCategoryId1",
                principalTable: "SubCategories",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Campaigns_Categories_CategoryId1",
                table: "Campaigns");

            migrationBuilder.DropForeignKey(
                name: "FK_Campaigns_MainCategories_MainCategoryId1",
                table: "Campaigns");

            migrationBuilder.DropForeignKey(
                name: "FK_Campaigns_SubCategories_SubCategoryId1",
                table: "Campaigns");

            migrationBuilder.DropIndex(
                name: "IX_Campaigns_CategoryId1",
                table: "Campaigns");

            migrationBuilder.DropIndex(
                name: "IX_Campaigns_MainCategoryId1",
                table: "Campaigns");

            migrationBuilder.DropIndex(
                name: "IX_Campaigns_SubCategoryId1",
                table: "Campaigns");

            migrationBuilder.DropColumn(
                name: "CategoryId1",
                table: "Campaigns");

            migrationBuilder.DropColumn(
                name: "MainCategoryId1",
                table: "Campaigns");

            migrationBuilder.DropColumn(
                name: "SubCategoryId1",
                table: "Campaigns");
        }
    }
}
