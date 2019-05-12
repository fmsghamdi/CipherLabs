using System;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

namespace CL.ActiveEngine.Core.Migrations
{
    public partial class AddedSyncTimer : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "SyncTimer",
                columns: table => new
                {
                    SyncTimerID = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    TimerName = table.Column<string>(nullable: true),
                    TimerDescription = table.Column<string>(nullable: true),
                    Activate = table.Column<bool>(nullable: false),
                    LastRun = table.Column<DateTime>(nullable: true),
                    Scheduling = table.Column<int>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SyncTimer", x => x.SyncTimerID);
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "SyncTimer");
        }
    }
}
