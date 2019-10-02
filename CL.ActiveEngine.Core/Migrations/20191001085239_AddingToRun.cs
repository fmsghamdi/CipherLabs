using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace CL.ActiveEngine.Core.Migrations
{
    public partial class AddingToRun : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<bool>(
                name: "SyncInstant",
                table: "SyncTransaction",
                nullable: true,
                oldClrType: typeof(bool));

            migrationBuilder.AddColumn<DateTime>(
                name: "ToRun",
                table: "SyncDriver",
                nullable: true);
        
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {          

            migrationBuilder.DropColumn(
                name: "ToRun",
                table: "SyncDriver");

            migrationBuilder.AlterColumn<bool>(
                name: "SyncInstant",
                table: "SyncTransaction",
                nullable: false,
                oldClrType: typeof(bool),
                oldNullable: true);
        }
    }
}
