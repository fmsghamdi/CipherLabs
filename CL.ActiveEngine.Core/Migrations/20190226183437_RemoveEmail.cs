using Microsoft.EntityFrameworkCore.Migrations;

namespace CL.ActiveEngine.Core.Migrations
{
    public partial class RemoveEmail : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "EmailColumn",
                table: "SyncDriver");

            migrationBuilder.DropColumn(
                name: "EmailDomain",
                table: "SyncDriver");

            migrationBuilder.DropColumn(
                name: "EmailPrefix",
                table: "SyncDriver");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "EmailColumn",
                table: "SyncDriver",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "EmailDomain",
                table: "SyncDriver",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "EmailPrefix",
                table: "SyncDriver",
                nullable: true);
        }
    }
}
