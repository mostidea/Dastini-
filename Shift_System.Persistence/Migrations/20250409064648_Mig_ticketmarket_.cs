using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Shift_System.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class Mig_ticketmarket_ : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "AppUserId",
                table: "TicketMarkets",
                type: "nvarchar(450)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UserId",
                table: "TicketMarkets",
                type: "nvarchar(450)",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_TicketMarkets_AppUserId",
                table: "TicketMarkets",
                column: "AppUserId");

            migrationBuilder.CreateIndex(
                name: "IX_TicketMarkets_UserId",
                table: "TicketMarkets",
                column: "UserId");

            migrationBuilder.AddForeignKey(
                name: "FK_TicketMarkets_AspNetUsers_AppUserId",
                table: "TicketMarkets",
                column: "AppUserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_TicketMarkets_AspNetUsers_UserId",
                table: "TicketMarkets",
                column: "UserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_TicketMarkets_AspNetUsers_AppUserId",
                table: "TicketMarkets");

            migrationBuilder.DropForeignKey(
                name: "FK_TicketMarkets_AspNetUsers_UserId",
                table: "TicketMarkets");

            migrationBuilder.DropIndex(
                name: "IX_TicketMarkets_AppUserId",
                table: "TicketMarkets");

            migrationBuilder.DropIndex(
                name: "IX_TicketMarkets_UserId",
                table: "TicketMarkets");

            migrationBuilder.DropColumn(
                name: "AppUserId",
                table: "TicketMarkets");

            migrationBuilder.DropColumn(
                name: "UserId",
                table: "TicketMarkets");
        }
    }
}
