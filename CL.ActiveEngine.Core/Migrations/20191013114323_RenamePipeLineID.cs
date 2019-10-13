using Microsoft.EntityFrameworkCore.Migrations;

namespace CL.ActiveEngine.Core.Migrations
{
    public partial class RenamePipeLineID : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "PipeLineTaskID",
                table: "PipelineTask",
                newName: "PipelineTaskID");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "PipelineTaskID",
                table: "PipelineTask",
                newName: "PipeLineTaskID");
        }
    }
}
