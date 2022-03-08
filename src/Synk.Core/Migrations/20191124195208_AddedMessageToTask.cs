using Microsoft.EntityFrameworkCore.Migrations;

namespace CL.ActiveEngine.Core.Migrations
{
    public partial class AddedMessageToTask : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "NoOfRetry",
                table: "PipelineTaskOutput");

            migrationBuilder.DropColumn(
                name: "Resolved",
                table: "PipelineTaskOutput");

            migrationBuilder.AddColumn<string>(
                name: "Message",
                table: "PipelineTaskQueue",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Message",
                table: "PipelineTaskOutput",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Message",
                table: "PipelineTaskQueue");

            migrationBuilder.DropColumn(
                name: "Message",
                table: "PipelineTaskOutput");

            migrationBuilder.AddColumn<int>(
                name: "NoOfRetry",
                table: "PipelineTaskOutput",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<bool>(
                name: "Resolved",
                table: "PipelineTaskOutput",
                nullable: true);
        }
    }
}
