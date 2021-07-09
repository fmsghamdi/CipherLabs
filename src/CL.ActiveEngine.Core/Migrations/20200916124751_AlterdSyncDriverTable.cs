using Microsoft.EntityFrameworkCore.Migrations;

namespace CL.ActiveEngine.Core.Migrations
{
    public partial class AlterdSyncDriverTable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "DomainSource",
                table: "SyncDriver",
                newName: "DomainSourceID");

            migrationBuilder.AddColumn<int>(
                name: "DomainSourceType",
                table: "SyncDriver",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DomainSourceType",
                table: "SyncDriver");

            migrationBuilder.RenameColumn(
                name: "DomainSourceID",
                table: "SyncDriver",
                newName: "DomainSource");
        }
    }
}
