using Microsoft.EntityFrameworkCore.Migrations;

namespace CL.ActiveEngine.Core.Migrations
{
    public partial class NullTransactionID : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_SyncEvent_SyncTransaction_SyncTransactionID",
                table: "SyncEvent");

            migrationBuilder.AlterColumn<int>(
                name: "SyncTransactionID",
                table: "SyncEvent",
                nullable: true,
                oldClrType: typeof(int));

            migrationBuilder.AddForeignKey(
                name: "FK_SyncEvent_SyncTransaction_SyncTransactionID",
                table: "SyncEvent",
                column: "SyncTransactionID",
                principalTable: "SyncTransaction",
                principalColumn: "SyncTransactionID",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_SyncEvent_SyncTransaction_SyncTransactionID",
                table: "SyncEvent");

            migrationBuilder.AlterColumn<int>(
                name: "SyncTransactionID",
                table: "SyncEvent",
                nullable: false,
                oldClrType: typeof(int),
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_SyncEvent_SyncTransaction_SyncTransactionID",
                table: "SyncEvent",
                column: "SyncTransactionID",
                principalTable: "SyncTransaction",
                principalColumn: "SyncTransactionID",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
