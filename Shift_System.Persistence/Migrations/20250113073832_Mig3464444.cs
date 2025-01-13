using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Shift_System.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class Mig3464444 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "District",
                table: "Addresses",
                newName: "DistrictId");

            migrationBuilder.RenameColumn(
                name: "Country",
                table: "Addresses",
                newName: "CountryId");

            migrationBuilder.RenameColumn(
                name: "City",
                table: "Addresses",
                newName: "CityId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "DistrictId",
                table: "Addresses",
                newName: "District");

            migrationBuilder.RenameColumn(
                name: "CountryId",
                table: "Addresses",
                newName: "Country");

            migrationBuilder.RenameColumn(
                name: "CityId",
                table: "Addresses",
                newName: "City");
        }
    }
}
