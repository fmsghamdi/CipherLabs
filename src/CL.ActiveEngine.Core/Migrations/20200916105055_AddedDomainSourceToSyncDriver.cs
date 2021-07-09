using Microsoft.EntityFrameworkCore.Migrations;

namespace CL.ActiveEngine.Core.Migrations
{
    public partial class AddedDomainSourceToSyncDriver : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "DomainSource",
                table: "SyncDriver",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DomainSource",
                table: "SyncDriver");
        }
    }
}
