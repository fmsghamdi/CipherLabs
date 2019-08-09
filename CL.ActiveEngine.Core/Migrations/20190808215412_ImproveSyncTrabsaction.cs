using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace CL.ActiveEngine.Core.Migrations
{
    public partial class ImproveSyncTrabsaction : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "TotalCounts",
                table: "SyncTransaction");

            migrationBuilder.AlterColumn<DateTime>(
                name: "SyncStarted",
                table: "SyncTransaction",
                nullable: true,
                oldClrType: typeof(DateTime));

            migrationBuilder.AddColumn<bool>(
                name: "SyncInstant",
                table: "SyncTransaction",
                nullable: false,
                defaultValue: false);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "SyncInstant",
                table: "SyncTransaction");

            migrationBuilder.AlterColumn<DateTime>(
                name: "SyncStarted",
                table: "SyncTransaction",
                nullable: false,
                oldClrType: typeof(DateTime),
                oldNullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TotalCounts",
                table: "SyncTransaction",
                nullable: false,
                defaultValue: 0);
        }
    }
}
