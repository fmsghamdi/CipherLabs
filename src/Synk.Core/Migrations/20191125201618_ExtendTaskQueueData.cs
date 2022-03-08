using Microsoft.EntityFrameworkCore.Migrations;

namespace CL.ActiveEngine.Core.Migrations
{
    public partial class ExtendTaskQueueData : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "NoOfRetry",
                table: "PipelineTaskQueue",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "Resolve",
                table: "PipelineTaskQueue",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "NoOfRetry",
                table: "PipelineTaskQueue");

            migrationBuilder.DropColumn(
                name: "Resolve",
                table: "PipelineTaskQueue");
        }
    }
}
