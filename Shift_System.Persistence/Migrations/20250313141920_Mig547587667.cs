using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Shift_System.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class Mig547587667 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_UserLog_AspNetUsers_UserId",
                table: "UserLog");

            migrationBuilder.DropForeignKey(
                name: "FK_UserLog_OperationTypes_OperationTypeId",
                table: "UserLog");

            migrationBuilder.DropPrimaryKey(
                name: "PK_UserLog",
                table: "UserLog");

            migrationBuilder.RenameTable(
                name: "UserLog",
                newName: "UserLogs");

            migrationBuilder.RenameIndex(
                name: "IX_UserLog_UserId",
                table: "UserLogs",
                newName: "IX_UserLogs_UserId");

            migrationBuilder.RenameIndex(
                name: "IX_UserLog_OperationTypeId",
                table: "UserLogs",
                newName: "IX_UserLogs_OperationTypeId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_UserLogs",
                table: "UserLogs",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_UserLogs_AspNetUsers_UserId",
                table: "UserLogs",
                column: "UserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_UserLogs_OperationTypes_OperationTypeId",
                table: "UserLogs",
                column: "OperationTypeId",
                principalTable: "OperationTypes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_UserLogs_AspNetUsers_UserId",
                table: "UserLogs");

            migrationBuilder.DropForeignKey(
                name: "FK_UserLogs_OperationTypes_OperationTypeId",
                table: "UserLogs");

            migrationBuilder.DropPrimaryKey(
                name: "PK_UserLogs",
                table: "UserLogs");

            migrationBuilder.RenameTable(
                name: "UserLogs",
                newName: "UserLog");

            migrationBuilder.RenameIndex(
                name: "IX_UserLogs_UserId",
                table: "UserLog",
                newName: "IX_UserLog_UserId");

            migrationBuilder.RenameIndex(
                name: "IX_UserLogs_OperationTypeId",
                table: "UserLog",
                newName: "IX_UserLog_OperationTypeId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_UserLog",
                table: "UserLog",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_UserLog_AspNetUsers_UserId",
                table: "UserLog",
                column: "UserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_UserLog_OperationTypes_OperationTypeId",
                table: "UserLog",
                column: "OperationTypeId",
                principalTable: "OperationTypes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
