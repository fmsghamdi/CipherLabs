using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

namespace CL.ActiveEngine.Core.Migrations
{
    public partial class AddedPipeLineTask : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "PipeLineTask",
                columns: table => new
                {
                    PipeLineTaskID = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    SyncID = table.Column<int>(nullable: false),
                    TaskName = table.Column<string>(nullable: false),
                    TaksType = table.Column<int>(nullable: false),
                    CallWhen = table.Column<int>(nullable: false),
                    PayLoad = table.Column<string>(nullable: true),
                    ContentType = table.Column<int>(nullable: false),
                    Secret = table.Column<string>(nullable: true),
                    Script = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PipeLineTask", x => x.PipeLineTaskID);
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "PipeLineTask");
        }
    }
}
