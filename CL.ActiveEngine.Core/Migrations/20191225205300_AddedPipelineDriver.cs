using System;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

namespace CL.ActiveEngine.Core.Migrations
{
    public partial class AddedPipelineDriver : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PipelineDefinition_SyncDriver_SyncID",
                table: "PipelineDefinition");

            migrationBuilder.DropIndex(
                name: "IX_PipelineDefinition_SyncID",
                table: "PipelineDefinition");

            migrationBuilder.DropColumn(
                name: "SyncID",
                table: "PipelineDefinition");

            migrationBuilder.AddColumn<int>(
                name: "SyncDriverID",
                table: "PipelineTaskQueue",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "SyncDriverID",
                table: "PipelineDefinition",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "PipelineDefinitionDrivers",
                columns: table => new
                {
                    PipelineDriverID = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    SyncDriverID = table.Column<int>(nullable: false),
                    PipelineDefinitionID = table.Column<int>(nullable: false),
                    CreatedAt = table.Column<DateTime>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PipelineDefinitionDrivers", x => x.PipelineDriverID);
                    table.ForeignKey(
                        name: "FK_PipelineDefinitionDrivers_PipelineDefinition_PipelineDefinitionID",
                        column: x => x.PipelineDefinitionID,
                        principalTable: "PipelineDefinition",
                        principalColumn: "PipelineDefinitionID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_PipelineDefinitionDrivers_SyncDriver_SyncDriverID",
                        column: x => x.SyncDriverID,
                        principalTable: "SyncDriver",
                        principalColumn: "SyncDriverID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_PipelineTaskQueue_SyncDriverID",
                table: "PipelineTaskQueue",
                column: "SyncDriverID");

            migrationBuilder.CreateIndex(
                name: "IX_PipelineDefinition_SyncDriverID",
                table: "PipelineDefinition",
                column: "SyncDriverID");

            migrationBuilder.CreateIndex(
                name: "IX_PipelineDefinitionDrivers_PipelineDefinitionID",
                table: "PipelineDefinitionDrivers",
                column: "PipelineDefinitionID");

            migrationBuilder.CreateIndex(
                name: "IX_PipelineDefinitionDrivers_SyncDriverID",
                table: "PipelineDefinitionDrivers",
                column: "SyncDriverID");

            migrationBuilder.AddForeignKey(
                name: "FK_PipelineDefinition_SyncDriver_SyncDriverID",
                table: "PipelineDefinition",
                column: "SyncDriverID",
                principalTable: "SyncDriver",
                principalColumn: "SyncDriverID",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_PipelineTaskQueue_SyncDriver_SyncDriverID",
                table: "PipelineTaskQueue",
                column: "SyncDriverID",
                principalTable: "SyncDriver",
                principalColumn: "SyncDriverID",
                onDelete: ReferentialAction.Cascade);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PipelineDefinition_SyncDriver_SyncDriverID",
                table: "PipelineDefinition");

            migrationBuilder.DropForeignKey(
                name: "FK_PipelineTaskQueue_SyncDriver_SyncDriverID",
                table: "PipelineTaskQueue");

            migrationBuilder.DropTable(
                name: "PipelineDefinitionDrivers");

            migrationBuilder.DropIndex(
                name: "IX_PipelineTaskQueue_SyncDriverID",
                table: "PipelineTaskQueue");

            migrationBuilder.DropIndex(
                name: "IX_PipelineDefinition_SyncDriverID",
                table: "PipelineDefinition");

            migrationBuilder.DropColumn(
                name: "SyncDriverID",
                table: "PipelineTaskQueue");

            migrationBuilder.DropColumn(
                name: "SyncDriverID",
                table: "PipelineDefinition");

            migrationBuilder.AddColumn<int>(
                name: "SyncID",
                table: "PipelineDefinition",
                nullable: false,
                defaultValue: 0);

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
    }
}
