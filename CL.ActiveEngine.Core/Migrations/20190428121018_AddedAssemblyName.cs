using Microsoft.EntityFrameworkCore.Migrations;

namespace CL.ActiveEngine.Core.Migrations
{
    public partial class AddedAssemblyName : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "NameSpace",
                table: "SyncEvent",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "NameSpace",
                table: "SyncEvent");
        }
    }
}
