using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Shift_System.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class Mig375676522222 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Subject",
                table: "TicketMarkets");

            migrationBuilder.AddColumn<Guid>(
                name: "SubjectId",
                table: "TicketMarkets",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "TicketSubjects",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Slug = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Status = table.Column<bool>(type: "bit", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: true),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TicketSubjects", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_TicketMarkets_SubjectId",
                table: "TicketMarkets",
                column: "SubjectId");

            migrationBuilder.AddForeignKey(
                name: "FK_TicketMarkets_TicketSubjects_SubjectId",
                table: "TicketMarkets",
                column: "SubjectId",
                principalTable: "TicketSubjects",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_TicketMarkets_TicketSubjects_SubjectId",
                table: "TicketMarkets");

            migrationBuilder.DropTable(
                name: "TicketSubjects");

            migrationBuilder.DropIndex(
                name: "IX_TicketMarkets_SubjectId",
                table: "TicketMarkets");

            migrationBuilder.DropColumn(
                name: "SubjectId",
                table: "TicketMarkets");

            migrationBuilder.AddColumn<string>(
                name: "Subject",
                table: "TicketMarkets",
                type: "nvarchar(max)",
                nullable: true);
        }
    }
}
