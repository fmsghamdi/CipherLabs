using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

namespace CL.ActiveEngine.Core.Migrations
{
    public partial class AddedDataSource : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "SyncDataSource",
                columns: table => new
                {
                    SyncDataSourceID = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    DataSourceName = table.Column<string>(nullable: false),
                    TableName = table.Column<string>(nullable: false),
                    UserName = table.Column<string>(nullable: true),
                    Password = table.Column<string>(nullable: true),
                    DbType = table.Column<int>(nullable: false),
                    ServerName = table.Column<string>(nullable: true),
                    DatabaseName = table.Column<string>(nullable: true),
                    IntegratedSecurity = table.Column<short>(nullable: true),
                    TnsConnection = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SyncDataSource", x => x.SyncDataSourceID);
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "SyncDataSource");
        }
    }
}
