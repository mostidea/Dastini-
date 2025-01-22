using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Shift_System.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class Mig31131454222689787952 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "BarcodePath",
                table: "Products");

            migrationBuilder.RenameColumn(
                name: "QrCodePath",
                table: "Products",
                newName: "QRCodeImage");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "QRCodeImage",
                table: "Products",
                newName: "QrCodePath");

            migrationBuilder.AddColumn<string>(
                name: "BarcodePath",
                table: "Products",
                type: "nvarchar(max)",
                nullable: true);
        }
    }
}
