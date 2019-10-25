using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace CL.ActiveEngine.Core.Migrations
{
    public partial class ExtendTaskQueue : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PipelineTaskQueue_PipelineTask_PipelineTaskID",
                table: "PipelineTaskQueue");

            migrationBuilder.DropIndex(
                name: "IX_PipelineTaskQueue_PipelineTaskID",
                table: "PipelineTaskQueue");

            migrationBuilder.RenameColumn(
                name: "PipelineTaskID",
                table: "PipelineTaskQueue",
                newName: "SyncID");

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                table: "PipelineTaskQueue",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "QueueStatus",
                table: "PipelineTaskQueue",
                nullable: false,
                defaultValue: 0);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CreatedAt",
                table: "PipelineTaskQueue");

            migrationBuilder.DropColumn(
                name: "QueueStatus",
                table: "PipelineTaskQueue");

            migrationBuilder.RenameColumn(
                name: "SyncID",
                table: "PipelineTaskQueue",
                newName: "PipelineTaskID");

            migrationBuilder.CreateIndex(
                name: "IX_PipelineTaskQueue_PipelineTaskID",
                table: "PipelineTaskQueue",
                column: "PipelineTaskID");

            migrationBuilder.AddForeignKey(
                name: "FK_PipelineTaskQueue_PipelineTask_PipelineTaskID",
                table: "PipelineTaskQueue",
                column: "PipelineTaskID",
                principalTable: "PipelineTask",
                principalColumn: "PipelineTaskID",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
