using Microsoft.EntityFrameworkCore.Migrations;

namespace CL.ActiveEngine.Core.Migrations
{
    public partial class ImprovePipelineQueue : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "SyncID",
                table: "PipelineTaskOutput");

            migrationBuilder.RenameColumn(
                name: "SyncID",
                table: "PipelineTaskQueue",
                newName: "PipelineTaskID");

            migrationBuilder.AddColumn<int>(
                name: "SyncTransactionID",
                table: "PipelineTaskOutput",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_PipelineTaskQueue_PipelineTaskID",
                table: "PipelineTaskQueue",
                column: "PipelineTaskID");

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

            migrationBuilder.AddForeignKey(
                name: "FK_PipelineTaskQueue_PipelineTask_PipelineTaskID",
                table: "PipelineTaskQueue",
                column: "PipelineTaskID",
                principalTable: "PipelineTask",
                principalColumn: "PipelineTaskID",
                onDelete: ReferentialAction.Cascade);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PipelineTaskOutput_SyncTransaction_SyncTransactionID",
                table: "PipelineTaskOutput");

            migrationBuilder.DropForeignKey(
                name: "FK_PipelineTaskQueue_PipelineTask_PipelineTaskID",
                table: "PipelineTaskQueue");

            migrationBuilder.DropIndex(
                name: "IX_PipelineTaskQueue_PipelineTaskID",
                table: "PipelineTaskQueue");

            migrationBuilder.DropIndex(
                name: "IX_PipelineTaskOutput_SyncTransactionID",
                table: "PipelineTaskOutput");

            migrationBuilder.DropColumn(
                name: "SyncTransactionID",
                table: "PipelineTaskOutput");

            migrationBuilder.RenameColumn(
                name: "PipelineTaskID",
                table: "PipelineTaskQueue",
                newName: "SyncID");

            migrationBuilder.AddColumn<int>(
                name: "SyncID",
                table: "PipelineTaskOutput",
                nullable: false,
                defaultValue: 0);
        }
    }
}
