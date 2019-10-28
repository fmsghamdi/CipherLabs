using Microsoft.EntityFrameworkCore.Migrations;

namespace CL.ActiveEngine.Core.Migrations
{
    public partial class RemoveTransactionFromTaskAgainAgain : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PipelineTaskOutput_SyncTransaction_SyncTransactionID",
                table: "PipelineTaskOutput");

            migrationBuilder.DropIndex(
                name: "IX_PipelineTaskOutput_SyncTransactionID",
                table: "PipelineTaskOutput");

            migrationBuilder.DropColumn(
                name: "SyncTransactionID",
                table: "PipelineTaskOutput");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "SyncTransactionID",
                table: "PipelineTaskOutput",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_PipelineTaskOutput_SyncTransactionID",
                table: "PipelineTaskOutput",
                column: "SyncTransactionID");

            migrationBuilder.AddForeignKey(
                name: "FK_PipelineTaskOutput_SyncTransaction_SyncTransactionID",
                table: "PipelineTaskOutput",
                column: "SyncTransactionID",
                principalTable: "SyncTransaction",
                principalColumn: "SyncTransactionID",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
