using Microsoft.EntityFrameworkCore.Migrations;

namespace CL.ActiveEngine.Web.Migrations
{
    public partial class AddedOracleSupport : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "TableName",
                table: "SyncDriver",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TnsConnection",
                table: "SyncDriver",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "TableName",
                table: "SyncDriver");

            migrationBuilder.DropColumn(
                name: "TnsConnection",
                table: "SyncDriver");
        }
    }
}
