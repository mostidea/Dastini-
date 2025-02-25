using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Shift_System.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class Mig57658675233 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Neighbourhood_Districts_DistrictId",
                table: "Neighbourhood");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Neighbourhood",
                table: "Neighbourhood");

            migrationBuilder.RenameTable(
                name: "Neighbourhood",
                newName: "Neighbourhoods");

            migrationBuilder.RenameIndex(
                name: "IX_Neighbourhood_DistrictId",
                table: "Neighbourhoods",
                newName: "IX_Neighbourhoods_DistrictId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Neighbourhoods",
                table: "Neighbourhoods",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Neighbourhoods_Districts_DistrictId",
                table: "Neighbourhoods",
                column: "DistrictId",
                principalTable: "Districts",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Neighbourhoods_Districts_DistrictId",
                table: "Neighbourhoods");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Neighbourhoods",
                table: "Neighbourhoods");

            migrationBuilder.RenameTable(
                name: "Neighbourhoods",
                newName: "Neighbourhood");

            migrationBuilder.RenameIndex(
                name: "IX_Neighbourhoods_DistrictId",
                table: "Neighbourhood",
                newName: "IX_Neighbourhood_DistrictId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Neighbourhood",
                table: "Neighbourhood",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Neighbourhood_Districts_DistrictId",
                table: "Neighbourhood",
                column: "DistrictId",
                principalTable: "Districts",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
