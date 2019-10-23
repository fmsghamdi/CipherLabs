using System;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

namespace CL.ActiveEngine.Core.Migrations
{
    public partial class AddedPipelineTaskOutput : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "PipelineTaskOutput",
                columns: table => new
                {
                    TaskOutputID = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    ItemID = table.Column<string>(nullable: true),
                    SyncID = table.Column<int>(nullable: false),
                    CreateAt = table.Column<DateTime>(nullable: false),
                    TaskStatus = table.Column<int>(nullable: false),
                    Duration = table.Column<string>(nullable: true),
                    NoOfRetry = table.Column<int>(nullable: false),
                    Resolved = table.Column<bool>(nullable: true),
                    PipelineTaskID = table.Column<int>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PipelineTaskOutput", x => x.TaskOutputID);
                    table.ForeignKey(
                        name: "FK_PipelineTaskOutput_PipelineTask_PipelineTaskID",
                        column: x => x.PipelineTaskID,
                        principalTable: "PipelineTask",
                        principalColumn: "PipelineTaskID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_PipelineTaskOutput_PipelineTaskID",
                table: "PipelineTaskOutput",
                column: "PipelineTaskID");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "PipelineTaskOutput");
        }
    }
}
