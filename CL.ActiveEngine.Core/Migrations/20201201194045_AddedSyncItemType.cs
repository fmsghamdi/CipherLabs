using Microsoft.EntityFrameworkCore.Migrations;

namespace CL.ActiveEngine.Core.Migrations
{
    public partial class AddedSyncItemType : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "SyncItemTypeOption",
                table: "SyncDriver",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "SyncItemTypeOption",
                table: "SyncDriver");
        }
    }
}
