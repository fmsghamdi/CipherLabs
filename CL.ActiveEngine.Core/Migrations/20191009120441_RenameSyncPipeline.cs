using Microsoft.EntityFrameworkCore.Migrations;

namespace CL.ActiveEngine.Core.Migrations
{
    public partial class RenameSyncPipeline : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "SyncName",
                table: "PipelineDefinition");

            migrationBuilder.AddColumn<string>(
                name: "SyncID",
                table: "PipelineDefinition",
                nullable: false,
                defaultValue: "");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "SyncID",
                table: "PipelineDefinition");

            migrationBuilder.AddColumn<string>(
                name: "SyncName",
                table: "PipelineDefinition",
                nullable: true);
        }
    }
}
