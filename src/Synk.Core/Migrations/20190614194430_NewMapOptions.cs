using Microsoft.EntityFrameworkCore.Migrations;

namespace CL.ActiveEngine.Core.Migrations
{
    public partial class NewMapOptions : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "MinLength",
                table: "ColumnAttributeMapping",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "TitleCase",
                table: "ColumnAttributeMapping",
                nullable: false,
                defaultValue: false);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "MinLength",
                table: "ColumnAttributeMapping");

            migrationBuilder.DropColumn(
                name: "TitleCase",
                table: "ColumnAttributeMapping");
        }
    }
}
