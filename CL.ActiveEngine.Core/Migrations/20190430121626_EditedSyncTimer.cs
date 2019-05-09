using Microsoft.EntityFrameworkCore.Migrations;

namespace CL.ActiveEngine.Core.Migrations
{
    public partial class EditedSyncTimer : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "LastRun",
                table: "SyncTimer",
                newName: "RunAt");

            migrationBuilder.AddColumn<string>(
                name: "TimerPath",
                table: "SyncTimer",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "TimerPath",
                table: "SyncTimer");

            migrationBuilder.RenameColumn(
                name: "RunAt",
                table: "SyncTimer",
                newName: "LastRun");
        }
    }
}
