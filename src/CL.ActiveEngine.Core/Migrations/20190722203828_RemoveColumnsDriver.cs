using Microsoft.EntityFrameworkCore.Migrations;

namespace CL.ActiveEngine.Core.Migrations
{
    public partial class RemoveColumnsDriver : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DatabaseName",
                table: "SyncDriver");

            migrationBuilder.DropColumn(
                name: "IntegratedSecurity",
                table: "SyncDriver");

            migrationBuilder.DropColumn(
                name: "ServerName",
                table: "SyncDriver");

            migrationBuilder.DropColumn(
                name: "TnsConnection",
                table: "SyncDriver");

            migrationBuilder.DropColumn(
                name: "UserName",
                table: "SyncDriver");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "DatabaseName",
                table: "SyncDriver",
                nullable: true);

            migrationBuilder.AddColumn<short>(
                name: "IntegratedSecurity",
                table: "SyncDriver",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ServerName",
                table: "SyncDriver",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TnsConnection",
                table: "SyncDriver",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UserName",
                table: "SyncDriver",
                nullable: true);
        }
    }
}
