using System;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

namespace CL.ActiveEngine.Core.Migrations
{
    public partial class AddedDevprovisionTables : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "SyncDeprovision",
                columns: table => new
                {
                    SyncDeprovisionID = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    DeleteAfter = table.Column<int>(nullable: false),
                    RemoveLicense = table.Column<bool>(nullable: false),
                    RemoveGroup = table.Column<bool>(nullable: false),
                    LicenseList = table.Column<string>(nullable: true),
                    GroupList = table.Column<string>(nullable: true),
                    SyncDriverID = table.Column<int>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SyncDeprovision", x => x.SyncDeprovisionID);
                    table.ForeignKey(
                        name: "FK_SyncDeprovision_SyncDriver_ID",
                        column: x => x.SyncDriverID,
                        principalTable: "SyncDriver",
                        principalColumn: "SyncDriverID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "SyncDeprovisionItem",
                columns: table => new
                {
                    ItemID = table.Column<string>(nullable: false),
                    UserRemoved = table.Column<bool>(nullable: false),
                    LicenseRemoved = table.Column<bool>(nullable: false),
                    GroupRemoved = table.Column<bool>(nullable: false),
                    CratedAt = table.Column<DateTime>(nullable: false),
                    ModifiedAt = table.Column<DateTime>(nullable: false),
                    NoOfTry = table.Column<int>(nullable: false),
                    Message = table.Column<string>(nullable: true),
                    SyncDeprovisionID = table.Column<int>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SyncDeprovisionItem", x => x.ItemID);
                    table.ForeignKey(
                        name: "FK_SyncDeprovisionItem_SyncDeprovision_DeprovisionID",
                        column: x => x.SyncDeprovisionID,
                        principalTable: "SyncDeprovision",
                        principalColumn: "SyncDeprovisionID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_SyncDeprovision_SyncDriverID",
                table: "SyncDeprovision",
                column: "SyncDriverID");

            migrationBuilder.CreateIndex(
                name: "IX_SyncDeprovisionItem_SyncDeprovisionID",
                table: "SyncDeprovisionItem",
                column: "SyncDeprovisionID");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "SyncDeprovisionItem");

            migrationBuilder.DropTable(
                name: "SyncDeprovision");
        }
    }
}
