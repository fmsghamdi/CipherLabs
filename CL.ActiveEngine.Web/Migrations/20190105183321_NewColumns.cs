using Microsoft.EntityFrameworkCore.Migrations;

namespace CL.ActiveEngine.Web.Migrations
{
    public partial class NewColumns : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "DatabaseName",
                table: "SyncDriver",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IntegratedSecurity",
                table: "SyncDriver",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Password",
                table: "SyncDriver",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ServerName",
                table: "SyncDriver",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UserName",
                table: "SyncDriver",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DatabaseName",
                table: "SyncDriver");

            migrationBuilder.DropColumn(
                name: "IntegratedSecurity",
                table: "SyncDriver");

            migrationBuilder.DropColumn(
                name: "Password",
                table: "SyncDriver");

            migrationBuilder.DropColumn(
                name: "ServerName",
                table: "SyncDriver");

            migrationBuilder.DropColumn(
                name: "UserName",
                table: "SyncDriver");
        }
    }
}
