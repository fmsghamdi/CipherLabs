using Microsoft.EntityFrameworkCore.Migrations;

namespace CL.ActiveEngine.Core.Migrations
{
    public partial class ReformatPipelineTaskName : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PipeLineTask_PipelineDefinition_DefinitionID",
                table: "PipeLineTask");

            migrationBuilder.DropPrimaryKey(
                name: "PK_PipeLineTask",
                table: "PipeLineTask");

            migrationBuilder.RenameTable(
                name: "PipeLineTask",
                newName: "PipelineTask");

            migrationBuilder.RenameIndex(
                name: "IX_PipeLineTask_DefinitionID",
                table: "PipelineTask",
                newName: "IX_PipelineTask_DefinitionID");

            migrationBuilder.AddPrimaryKey(
                name: "PK_PipelineTask",
                table: "PipelineTask",
                column: "PipeLineTaskID");

            migrationBuilder.AddForeignKey(
                name: "FK_PipelineTask_PipelineDefinition_DefinitionID",
                table: "PipelineTask",
                column: "DefinitionID",
                principalTable: "PipelineDefinition",
                principalColumn: "PipelineDefinitionID",
                onDelete: ReferentialAction.Cascade);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PipelineTask_PipelineDefinition_DefinitionID",
                table: "PipelineTask");

            migrationBuilder.DropPrimaryKey(
                name: "PK_PipelineTask",
                table: "PipelineTask");

            migrationBuilder.RenameTable(
                name: "PipelineTask",
                newName: "PipeLineTask");

            migrationBuilder.RenameIndex(
                name: "IX_PipelineTask_DefinitionID",
                table: "PipeLineTask",
                newName: "IX_PipeLineTask_DefinitionID");

            migrationBuilder.AddPrimaryKey(
                name: "PK_PipeLineTask",
                table: "PipeLineTask",
                column: "PipeLineTaskID");

            migrationBuilder.AddForeignKey(
                name: "FK_PipeLineTask_PipelineDefinition_DefinitionID",
                table: "PipeLineTask",
                column: "DefinitionID",
                principalTable: "PipelineDefinition",
                principalColumn: "PipelineDefinitionID",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
