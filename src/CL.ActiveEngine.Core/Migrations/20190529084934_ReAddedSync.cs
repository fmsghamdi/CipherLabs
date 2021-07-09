using System;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

namespace CL.ActiveEngine.Core.Migrations
{
    public partial class ReAddedSync : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "SyncLogs",
                columns: table => new
                {
                    SyncLogID = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    ItemID = table.Column<string>(nullable: true),
                    Exception = table.Column<string>(nullable: true),
                    CreateAt = table.Column<DateTime>(nullable: false),
                    ActionType = table.Column<int>(nullable: false),
                    SyncTransactionID = table.Column<int>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SyncLogs", x => x.SyncLogID);
                    table.ForeignKey(
                        name: "FK_SyncLogs_SyncTransaction_SyncTransactionID",
                        column: x => x.SyncTransactionID,
                        principalTable: "SyncTransaction",
                        principalColumn: "SyncTransactionID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_SyncLogs_SyncTransactionID",
                table: "SyncLogs",
                column: "SyncTransactionID");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "SyncLogs");
        }
    }
}
