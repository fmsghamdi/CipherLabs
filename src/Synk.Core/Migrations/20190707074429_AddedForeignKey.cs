using Microsoft.EntityFrameworkCore.Migrations;

namespace CL.ActiveEngine.Core.Migrations
{
    public partial class AddedForeignKey : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "DataSourceID",
                table: "SyncDriver",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_SyncDriver_DataSourceID",
                table: "SyncDriver",
                column: "DataSourceID");

            migrationBuilder.AddForeignKey(
                name: "FK_SyncDriver_SyncDataSource_DataSourceID",
                table: "SyncDriver",
                column: "DataSourceID",
                principalTable: "SyncDataSource",
                principalColumn: "SyncDataSourceID",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_SyncDriver_SyncDataSource_DataSourceID",
                table: "SyncDriver");

            migrationBuilder.DropIndex(
                name: "IX_SyncDriver_DataSourceID",
                table: "SyncDriver");

            migrationBuilder.DropColumn(
                name: "DataSourceID",
                table: "SyncDriver");
        }
    }
}
