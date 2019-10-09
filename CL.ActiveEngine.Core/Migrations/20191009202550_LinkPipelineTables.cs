using Microsoft.EntityFrameworkCore.Migrations;

namespace CL.ActiveEngine.Core.Migrations
{
    public partial class LinkPipelineTables : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "SyncID",
                table: "PipeLineTask",
                newName: "DefinitionID");

            migrationBuilder.CreateIndex(
                name: "IX_PipeLineTask_DefinitionID",
                table: "PipeLineTask",
                column: "DefinitionID");

            migrationBuilder.AddForeignKey(
                name: "FK_PipeLineTask_PipelineDefinition_DefinitionID",
                table: "PipeLineTask",
                column: "DefinitionID",
                principalTable: "PipelineDefinition",
                principalColumn: "PipelineDefinitionID",
                onDelete: ReferentialAction.Cascade);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PipeLineTask_PipelineDefinition_DefinitionID",
                table: "PipeLineTask");

            migrationBuilder.DropIndex(
                name: "IX_PipeLineTask_DefinitionID",
                table: "PipeLineTask");

            migrationBuilder.RenameColumn(
                name: "DefinitionID",
                table: "PipeLineTask",
                newName: "SyncID");
        }
    }
}
