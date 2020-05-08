using Microsoft.EntityFrameworkCore.Migrations;

namespace CL.ActiveEngine.Core.Migrations
{
    public partial class AddedApiToDataSource : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "BaseAddress",
                table: "SyncDataSource",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SecureToken",
                table: "SyncDataSource",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "BaseAddress",
                table: "SyncDataSource");

            migrationBuilder.DropColumn(
                name: "SecureToken",
                table: "SyncDataSource");
        }
    }
}
