using Microsoft.EntityFrameworkCore.Migrations;

namespace CL.ActiveEngine.Web.Migrations
{
    public partial class AddedSyncStatus : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "SyncStatus",
                table: "SyncDriver",
                nullable: false,
                defaultValue: 0);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "SyncStatus",
                table: "SyncDriver");
        }
    }
}
