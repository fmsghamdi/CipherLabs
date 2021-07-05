using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace CL.ActiveEngine.Core.Migrations
{
    public partial class RemoveDatesSyncDriver : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "OrderByName",
                table: "SyncDriver");

            migrationBuilder.DropColumn(
                name: "ToRun",
                table: "SyncDriver");

            migrationBuilder.DropColumn(
                name: "UpdateChekerName",
                table: "SyncDriver");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "OrderByName",
                table: "SyncDriver",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ToRun",
                table: "SyncDriver",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UpdateChekerName",
                table: "SyncDriver",
                type: "nvarchar(max)",
                nullable: true);
        }
    }
}
