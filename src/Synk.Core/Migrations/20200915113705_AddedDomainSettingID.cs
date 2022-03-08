using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

namespace CL.ActiveEngine.Core.Migrations
{
    public partial class AddedDomainSettingID : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_DomainSettings",
                table: "DomainSettings");

            migrationBuilder.AlterColumn<string>(
                name: "DomainName",
                table: "DomainSettings",
                nullable: false,
                oldClrType: typeof(string));

            migrationBuilder.AddColumn<int>(
                name: "DomainSettingID",
                table: "DomainSettings",
                nullable: false,
                defaultValue: 0)
                .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn);

            migrationBuilder.AddPrimaryKey(
                name: "PK_DomainSettings",
                table: "DomainSettings",
                column: "DomainSettingID");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_DomainSettings",
                table: "DomainSettings");

            migrationBuilder.DropColumn(
                name: "DomainSettingID",
                table: "DomainSettings");

            migrationBuilder.AlterColumn<string>(
                name: "DomainName",
                table: "DomainSettings",
                nullable: false,
                oldClrType: typeof(string));

            migrationBuilder.AddPrimaryKey(
                name: "PK_DomainSettings",
                table: "DomainSettings",
                column: "DomainName");
        }
    }
}
