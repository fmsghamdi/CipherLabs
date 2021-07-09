using Microsoft.EntityFrameworkCore.Migrations;

namespace CL.ActiveEngine.Core.Migrations
{
    public partial class AddedSyncDriverToEvent : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_SyncEvent_SyncTransaction_SyncTransactionID",
                table: "SyncEvent");

            migrationBuilder.DropIndex(
                name: "IX_SyncEvent_SyncTransactionID",
                table: "SyncEvent");

            migrationBuilder.DropColumn(
                name: "SyncTransactionID",
                table: "SyncEvent");

            migrationBuilder.AddColumn<int>(
                name: "SyncDriverID",
                table: "SyncEvent",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_SyncEvent_SyncDriverID",
                table: "SyncEvent",
                column: "SyncDriverID");

            migrationBuilder.AddForeignKey(
                name: "FK_SyncEvent_SyncDriver_SyncDriverID",
                table: "SyncEvent",
                column: "SyncDriverID",
                principalTable: "SyncDriver",
                principalColumn: "SyncDriverID",
                onDelete: ReferentialAction.Cascade);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_SyncEvent_SyncDriver_SyncDriverID",
                table: "SyncEvent");

            migrationBuilder.DropIndex(
                name: "IX_SyncEvent_SyncDriverID",
                table: "SyncEvent");

            migrationBuilder.DropColumn(
                name: "SyncDriverID",
                table: "SyncEvent");

            migrationBuilder.AddColumn<int>(
                name: "SyncTransactionID",
                table: "SyncEvent",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_SyncEvent_SyncTransactionID",
                table: "SyncEvent",
                column: "SyncTransactionID");

            migrationBuilder.AddForeignKey(
                name: "FK_SyncEvent_SyncTransaction_SyncTransactionID",
                table: "SyncEvent",
                column: "SyncTransactionID",
                principalTable: "SyncTransaction",
                principalColumn: "SyncTransactionID",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
