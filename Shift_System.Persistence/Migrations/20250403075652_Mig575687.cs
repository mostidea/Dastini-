using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Shift_System.Persistence.Migrations
{
  /// <inheritdoc />
  public partial class Mig575687 : Migration
  {
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
      migrationBuilder.CreateTable(
          name: "TicketMarkets",
          columns: table => new
          {
            Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
            NameSurname = table.Column<string>(type: "nvarchar(max)", nullable: true),
            EMail = table.Column<string>(type: "nvarchar(max)", nullable: true),
            Phone = table.Column<string>(type: "nvarchar(max)", nullable: true),
            Message = table.Column<string>(type: "nvarchar(max)", nullable: true),
            Subject = table.Column<string>(type: "nvarchar(max)", nullable: true),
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
            table.PrimaryKey("PK_TicketMarkets", x => x.Id);
          });
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
      migrationBuilder.DropTable(
          name: "TicketMarkets");
    }
  }
}
