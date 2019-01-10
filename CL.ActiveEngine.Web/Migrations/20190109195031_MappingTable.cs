using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

namespace CL.ActiveEngine.Web.Migrations
{
    public partial class MappingTable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ColumnAttributeMapping",
                columns: table => new
                {
                    MappingID = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    ColumnName = table.Column<string>(nullable: true),
                    AttributeName = table.Column<string>(nullable: true),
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
        }
    }
}
