using Microsoft.EntityFrameworkCore.Migrations;

namespace CL.ActiveEngine.Core.Migrations
{
    public partial class AlterGraphTable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "GraphDiscription",
                table: "OfficeGraph",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "GraphName",
                table: "OfficeGraph",
                maxLength: 50,
                nullable: false,
                defaultValue: "");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "GraphDiscription",
                table: "OfficeGraph");

            migrationBuilder.DropColumn(
                name: "GraphName",
                table: "OfficeGraph");
        }
    }
}
