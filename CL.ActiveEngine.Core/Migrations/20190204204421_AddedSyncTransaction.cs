using System;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

namespace CL.ActiveEngine.Core.Migrations
{
    public partial class AddedSyncTransaction : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "SyncTransaction",
                columns: table => new
                {
                    SyncTransactionID = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    TotalCounts = table.Column<int>(nullable: false),
                    SuccessSync = table.Column<int>(nullable: false),
                    FailedSync = table.Column<int>(nullable: false),
                    SyncStarted = table.Column<DateTime>(nullable: false),
                    SyncFinished = table.Column<DateTime>(nullable: true),
                    SyncDriverID = table.Column<int>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SyncTransaction", x => x.SyncTransactionID);
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "SyncTransaction");
        }
    }
}
