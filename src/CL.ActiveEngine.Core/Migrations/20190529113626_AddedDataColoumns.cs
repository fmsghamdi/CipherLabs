using Microsoft.EntityFrameworkCore.Migrations;

namespace CL.ActiveEngine.Core.Migrations
{
    public partial class AddedDataColoumns : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Data",
                table: "SyncLogs",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Message",
                table: "SyncLogs",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Data",
                table: "SyncLogs");

            migrationBuilder.DropColumn(
                name: "Message",
                table: "SyncLogs");
        }
    }
}
