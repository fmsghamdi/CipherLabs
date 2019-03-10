using Microsoft.EntityFrameworkCore.Migrations;

namespace CL.ActiveEngine.Core.Migrations
{
    public partial class ReomveCounters : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_SyncLogs_SyncDriver_SyncDriverID",
                table: "SyncLogs");

            migrationBuilder.DropColumn(
                name: "FailedSync",
                table: "SyncTransaction");

            migrationBuilder.DropColumn(
                name: "NewSync",
                table: "SyncTransaction");

            migrationBuilder.DropColumn(
                name: "SuccessSync",
                table: "SyncTransaction");

            migrationBuilder.DropColumn(
                name: "UpdateSync",
                table: "SyncTransaction");

            migrationBuilder.RenameColumn(
                name: "SyncDriverID",
                table: "SyncLogs",
                newName: "SyncTransactionID");

            migrationBuilder.RenameIndex(
                name: "IX_SyncLogs_SyncDriverID",
                table: "SyncLogs",
                newName: "IX_SyncLogs_SyncTransactionID");

            migrationBuilder.AddColumn<int>(
                name: "ActionType",
                table: "SyncLogs",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddForeignKey(
                name: "FK_SyncLogs_SyncTransaction_SyncTransactionID",
                table: "SyncLogs",
                column: "SyncTransactionID",
                principalTable: "SyncTransaction",
                principalColumn: "SyncTransactionID",
                onDelete: ReferentialAction.Cascade);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_SyncLogs_SyncTransaction_SyncTransactionID",
                table: "SyncLogs");

            migrationBuilder.DropColumn(
                name: "ActionType",
                table: "SyncLogs");

            migrationBuilder.RenameColumn(
                name: "SyncTransactionID",
                table: "SyncLogs",
                newName: "SyncDriverID");

            migrationBuilder.RenameIndex(
                name: "IX_SyncLogs_SyncTransactionID",
                table: "SyncLogs",
                newName: "IX_SyncLogs_SyncDriverID");

            migrationBuilder.AddColumn<int>(
                name: "FailedSync",
                table: "SyncTransaction",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "NewSync",
                table: "SyncTransaction",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "SuccessSync",
                table: "SyncTransaction",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "UpdateSync",
                table: "SyncTransaction",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddForeignKey(
                name: "FK_SyncLogs_SyncDriver_SyncDriverID",
                table: "SyncLogs",
                column: "SyncDriverID",
                principalTable: "SyncDriver",
                principalColumn: "SyncDriverID",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
