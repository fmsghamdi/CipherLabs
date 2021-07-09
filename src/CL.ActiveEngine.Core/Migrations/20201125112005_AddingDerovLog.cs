using System;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

namespace CL.ActiveEngine.Core.Migrations
{
    public partial class AddingDerovLog : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "SyncDeprovisionLogs",
                columns: table => new
                {
                    LogID = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    ItemID = table.Column<string>(nullable: true),
                    CreatedAt = table.Column<DateTime>(nullable: false),
                    UserRemoved = table.Column<bool>(nullable: false),
                    GroupRemoved = table.Column<bool>(nullable: false),
                    LicenseRemoved = table.Column<bool>(nullable: false),
                    Message = table.Column<string>(nullable: true),
                    SyncDeprovisionID = table.Column<int>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SyncDeprovisionLogs", x => x.LogID);
                    table.ForeignKey(
                        name: "FK_SyncDeprovisionLogs_SyncDeprovision_SyncDeprovisionID",
                        column: x => x.SyncDeprovisionID,
                        principalTable: "SyncDeprovision",
                        principalColumn: "SyncDeprovisionID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_SyncDeprovisionLogs_SyncDeprovisionID",
                table: "SyncDeprovisionLogs",
                column: "SyncDeprovisionID");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "SyncDeprovisionLogs");
        }
    }
}
