using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Shift_System.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class Mig346576 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Assignments_Shifts",
                table: "AssignLists");

            migrationBuilder.DropForeignKey(
                name: "FK_Assignments_Teams",
                table: "AssignLists");

            migrationBuilder.DropForeignKey(
                name: "FK_TeamEmployees_Employees",
                table: "TeamEmployees");

            migrationBuilder.DropForeignKey(
                name: "FK_TeamEmployees_Teams",
                table: "TeamEmployees");

            migrationBuilder.DropTable(
                name: "Products");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Teams",
                table: "Teams");

            migrationBuilder.DropPrimaryKey(
                name: "PK_TeamEmployees",
                table: "TeamEmployees");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Employees",
                table: "Employees");

            migrationBuilder.DropPrimaryKey(
                name: "PK_AssignLists",
                table: "AssignLists");

            migrationBuilder.RenameTable(
                name: "Teams",
                newName: "Team");

            migrationBuilder.RenameTable(
                name: "TeamEmployees",
                newName: "TeamEmployee");

            migrationBuilder.RenameTable(
                name: "Employees",
                newName: "Employee");

            migrationBuilder.RenameTable(
                name: "AssignLists",
                newName: "AssignList");

            migrationBuilder.RenameColumn(
                name: "isLeader",
                table: "TeamEmployee",
                newName: "IsLeader");

            migrationBuilder.RenameColumn(
                name: "Team_Id",
                table: "TeamEmployee",
                newName: "TeamId");

            migrationBuilder.RenameColumn(
                name: "Employee_Id",
                table: "TeamEmployee",
                newName: "EmployeeId");

            migrationBuilder.RenameIndex(
                name: "IX_TeamEmployees_Team_Id",
                table: "TeamEmployee",
                newName: "IX_TeamEmployee_TeamId");

            migrationBuilder.RenameIndex(
                name: "IX_TeamEmployees_Employee_Id",
                table: "TeamEmployee",
                newName: "IX_TeamEmployee_EmployeeId");

            migrationBuilder.RenameColumn(
                name: "Team_Id",
                table: "AssignList",
                newName: "TeamId");

            migrationBuilder.RenameColumn(
                name: "Shift_Id",
                table: "AssignList",
                newName: "ShiftId");

            migrationBuilder.RenameIndex(
                name: "IX_AssignLists_Team_Id",
                table: "AssignList",
                newName: "IX_AssignList_TeamId");

            migrationBuilder.RenameIndex(
                name: "IX_AssignLists_Shift_Id",
                table: "AssignList",
                newName: "IX_AssignList_ShiftId");

            migrationBuilder.AlterColumn<Guid>(
                name: "TeamId",
                table: "TeamEmployee",
                type: "uniqueidentifier",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier");

            migrationBuilder.AlterColumn<Guid>(
                name: "EmployeeId",
                table: "TeamEmployee",
                type: "uniqueidentifier",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier");

            migrationBuilder.AlterColumn<Guid>(
                name: "TeamId",
                table: "AssignList",
                type: "uniqueidentifier",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier");

            migrationBuilder.AlterColumn<Guid>(
                name: "ShiftId",
                table: "AssignList",
                type: "uniqueidentifier",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Team",
                table: "Team",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_TeamEmployee",
                table: "TeamEmployee",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Employee",
                table: "Employee",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_AssignList",
                table: "AssignList",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_AssignList_ShiftLists_ShiftId",
                table: "AssignList",
                column: "ShiftId",
                principalTable: "ShiftLists",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_AssignList_Team_TeamId",
                table: "AssignList",
                column: "TeamId",
                principalTable: "Team",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_TeamEmployee_Employee_EmployeeId",
                table: "TeamEmployee",
                column: "EmployeeId",
                principalTable: "Employee",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_TeamEmployee_Team_TeamId",
                table: "TeamEmployee",
                column: "TeamId",
                principalTable: "Team",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AssignList_ShiftLists_ShiftId",
                table: "AssignList");

            migrationBuilder.DropForeignKey(
                name: "FK_AssignList_Team_TeamId",
                table: "AssignList");

            migrationBuilder.DropForeignKey(
                name: "FK_TeamEmployee_Employee_EmployeeId",
                table: "TeamEmployee");

            migrationBuilder.DropForeignKey(
                name: "FK_TeamEmployee_Team_TeamId",
                table: "TeamEmployee");

            migrationBuilder.DropPrimaryKey(
                name: "PK_TeamEmployee",
                table: "TeamEmployee");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Team",
                table: "Team");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Employee",
                table: "Employee");

            migrationBuilder.DropPrimaryKey(
                name: "PK_AssignList",
                table: "AssignList");

            migrationBuilder.RenameTable(
                name: "TeamEmployee",
                newName: "TeamEmployees");

            migrationBuilder.RenameTable(
                name: "Team",
                newName: "Teams");

            migrationBuilder.RenameTable(
                name: "Employee",
                newName: "Employees");

            migrationBuilder.RenameTable(
                name: "AssignList",
                newName: "AssignLists");

            migrationBuilder.RenameColumn(
                name: "IsLeader",
                table: "TeamEmployees",
                newName: "isLeader");

            migrationBuilder.RenameColumn(
                name: "TeamId",
                table: "TeamEmployees",
                newName: "Team_Id");

            migrationBuilder.RenameColumn(
                name: "EmployeeId",
                table: "TeamEmployees",
                newName: "Employee_Id");

            migrationBuilder.RenameIndex(
                name: "IX_TeamEmployee_TeamId",
                table: "TeamEmployees",
                newName: "IX_TeamEmployees_Team_Id");

            migrationBuilder.RenameIndex(
                name: "IX_TeamEmployee_EmployeeId",
                table: "TeamEmployees",
                newName: "IX_TeamEmployees_Employee_Id");

            migrationBuilder.RenameColumn(
                name: "TeamId",
                table: "AssignLists",
                newName: "Team_Id");

            migrationBuilder.RenameColumn(
                name: "ShiftId",
                table: "AssignLists",
                newName: "Shift_Id");

            migrationBuilder.RenameIndex(
                name: "IX_AssignList_TeamId",
                table: "AssignLists",
                newName: "IX_AssignLists_Team_Id");

            migrationBuilder.RenameIndex(
                name: "IX_AssignList_ShiftId",
                table: "AssignLists",
                newName: "IX_AssignLists_Shift_Id");

            migrationBuilder.AlterColumn<Guid>(
                name: "Team_Id",
                table: "TeamEmployees",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"),
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier",
                oldNullable: true);

            migrationBuilder.AlterColumn<Guid>(
                name: "Employee_Id",
                table: "TeamEmployees",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"),
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier",
                oldNullable: true);

            migrationBuilder.AlterColumn<Guid>(
                name: "Team_Id",
                table: "AssignLists",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"),
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier",
                oldNullable: true);

            migrationBuilder.AlterColumn<Guid>(
                name: "Shift_Id",
                table: "AssignLists",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"),
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier",
                oldNullable: true);

            migrationBuilder.AddPrimaryKey(
                name: "PK_TeamEmployees",
                table: "TeamEmployees",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Teams",
                table: "Teams",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Employees",
                table: "Employees",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_AssignLists",
                table: "AssignLists",
                column: "Id");

            migrationBuilder.CreateTable(
                name: "Products",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Category = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: true),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Price = table.Column<float>(type: "real", nullable: false),
                    Status = table.Column<bool>(type: "bit", nullable: true),
                    Stock = table.Column<int>(type: "int", nullable: false),
                    UpdatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Products", x => x.Id);
                });

            migrationBuilder.AddForeignKey(
                name: "FK_Assignments_Shifts",
                table: "AssignLists",
                column: "Shift_Id",
                principalTable: "ShiftLists",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Assignments_Teams",
                table: "AssignLists",
                column: "Team_Id",
                principalTable: "Teams",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_TeamEmployees_Employees",
                table: "TeamEmployees",
                column: "Employee_Id",
                principalTable: "Employees",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_TeamEmployees_Teams",
                table: "TeamEmployees",
                column: "Team_Id",
                principalTable: "Teams",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
