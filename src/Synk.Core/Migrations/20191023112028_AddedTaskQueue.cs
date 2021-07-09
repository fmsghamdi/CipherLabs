using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

namespace CL.ActiveEngine.Core.Migrations
{
    public partial class AddedTaskQueue : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "PipelineTaskQueue",
                columns: table => new
                {
                    TaskQueueID = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    ItemID = table.Column<string>(nullable: true),
                    PipelineTaskID = table.Column<int>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PipelineTaskQueue", x => x.TaskQueueID);
                    table.ForeignKey(
                        name: "FK_PipelineTaskQueue_PipelineTask_PipelineTaskID",
                        column: x => x.PipelineTaskID,
                        principalTable: "PipelineTask",
                        principalColumn: "PipelineTaskID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_PipelineTaskQueue_PipelineTaskID",
                table: "PipelineTaskQueue",
                column: "PipelineTaskID");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "PipelineTaskQueue");
        }
    }
}
