using System;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

namespace CL.ActiveEngine.Core.Migrations
{
    public partial class Init : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "SyncDriver",
                columns: table => new
                {
                    SyncDriverID = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    DbType = table.Column<int>(nullable: false),
                    SyncName = table.Column<string>(nullable: true),
                    SyncDescription = table.Column<string>(nullable: true),
                    ServerName = table.Column<string>(nullable: true),
                    DatabaseName = table.Column<string>(nullable: true),
                    IntegratedSecurity = table.Column<short>(nullable: true),
                    UserName = table.Column<string>(nullable: true),
                    TnsConnection = table.Column<string>(nullable: true),
                    TableName = table.Column<string>(nullable: true),
                    SyncStatus = table.Column<int>(nullable: false),
                    Password = table.Column<string>(nullable: true),
                    LastRun = table.Column<DateTime>(nullable: true),
                    PKName = table.Column<string>(nullable: true),
                    OrderByName = table.Column<string>(nullable: true),
                    Scheduling = table.Column<int>(nullable: false),
                    OUName = table.Column<string>(nullable: true),
                    RunAt = table.Column<string>(nullable: true),
                    PasswordType = table.Column<int>(nullable: false),
                    PasswordFixedValue = table.Column<string>(nullable: true),
                    PasswordSuffix = table.Column<string>(nullable: true),
                    PasswordSuffixValue = table.Column<string>(nullable: true),
                    EmailPrefix = table.Column<string>(nullable: true),
                    EmailColumn = table.Column<string>(nullable: true),
                    EmailDomain = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SyncDriver", x => x.SyncDriverID);
                });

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

            migrationBuilder.CreateTable(
                name: "ColumnAttributeMapping",
                columns: table => new
                {
                    MappingID = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    ColumnName = table.Column<string>(nullable: true),
                    AttributeName = table.Column<string>(nullable: true),
                    Prefix = table.Column<string>(nullable: true),
                    Order = table.Column<int>(nullable: false),
                    SyncDriverID = table.Column<int>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ColumnAttributeMapping", x => x.MappingID);
                    table.ForeignKey(
                        name: "FK_ColumnAttributeMapping_SyncDriver_SyncDriverID",
                        column: x => x.SyncDriverID,
                        principalTable: "SyncDriver",
                        principalColumn: "SyncDriverID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ColumnAttributeMapping_SyncDriverID",
                table: "ColumnAttributeMapping",
                column: "SyncDriverID");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ColumnAttributeMapping");

            migrationBuilder.DropTable(
                name: "SyncTransaction");

            migrationBuilder.DropTable(
                name: "SyncDriver");
        }
    }
}
