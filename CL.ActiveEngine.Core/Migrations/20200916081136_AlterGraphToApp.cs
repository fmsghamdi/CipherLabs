using Microsoft.EntityFrameworkCore.Migrations;

namespace CL.ActiveEngine.Core.Migrations
{
    public partial class AlterGraphToApp : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "GraphName",
                table: "OfficeGraph",
                newName: "AppName");

            migrationBuilder.RenameColumn(
                name: "GraphDescription",
                table: "OfficeGraph",
                newName: "AppDescription");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "AppName",
                table: "OfficeGraph",
                newName: "GraphName");

            migrationBuilder.RenameColumn(
                name: "AppDescription",
                table: "OfficeGraph",
                newName: "GraphDescription");
        }
    }
}
