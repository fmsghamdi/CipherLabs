using Microsoft.EntityFrameworkCore.Migrations;

namespace CL.ActiveEngine.Core.Migrations
{
    public partial class RenamedPipelineDescription : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "PipeLineDescription",
                table: "PipelineDefinition",
                newName: "PipelineDescription");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "PipelineDescription",
                table: "PipelineDefinition",
                newName: "PipeLineDescription");
        }
    }
}
