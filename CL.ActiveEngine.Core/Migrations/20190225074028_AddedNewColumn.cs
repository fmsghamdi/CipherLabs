using Microsoft.EntityFrameworkCore.Migrations;

namespace CL.ActiveEngine.Core.Migrations
{
    public partial class AddedNewColumn : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Order",
                table: "ColumnAttributeMapping");

            migrationBuilder.AddColumn<bool>(
                name: "DynamicType",
                table: "ColumnAttributeMapping",
                nullable: false,
                defaultValue: false);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DynamicType",
                table: "ColumnAttributeMapping");

            migrationBuilder.AddColumn<int>(
                name: "Order",
                table: "ColumnAttributeMapping",
                nullable: false,
                defaultValue: 0);
        }
    }
}
