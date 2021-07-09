using Microsoft.EntityFrameworkCore.Migrations;

namespace CL.ActiveEngine.Core.Migrations
{
    public partial class AddSyncDriverFk : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<int>(
                name: "SyncID",
                table: "PipelineDefinition",
                nullable: false,
                oldClrType: typeof(string));

            migrationBuilder.CreateIndex(
                name: "IX_PipelineDefinition_SyncID",
                table: "PipelineDefinition",
                column: "SyncID");

            migrationBuilder.AddForeignKey(
                name: "FK_PipelineDefinition_SyncDriver_SyncID",
                table: "PipelineDefinition",
                column: "SyncID",
                principalTable: "SyncDriver",
                principalColumn: "SyncDriverID",
                onDelete: ReferentialAction.Cascade);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PipelineDefinition_SyncDriver_SyncID",
                table: "PipelineDefinition");

            migrationBuilder.DropIndex(
                name: "IX_PipelineDefinition_SyncID",
                table: "PipelineDefinition");

            migrationBuilder.AlterColumn<string>(
                name: "SyncID",
                table: "PipelineDefinition",
                nullable: false,
                oldClrType: typeof(int));
        }
    }
}
