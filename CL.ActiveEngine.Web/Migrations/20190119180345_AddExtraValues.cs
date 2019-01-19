using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace CL.ActiveEngine.Web.Migrations
{
    public partial class AddExtraValues : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "LastRun",
                table: "SyncDriver",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "OUName",
                table: "SyncDriver",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "OrderByName",
                table: "SyncDriver",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PKName",
                table: "SyncDriver",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PasswordFixedValue",
                table: "SyncDriver",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PasswordSuffix",
                table: "SyncDriver",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PasswordSuffixValue",
                table: "SyncDriver",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "PasswordType",
                table: "SyncDriver",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "RunAt",
                table: "SyncDriver",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Scheduling",
                table: "SyncDriver",
                nullable: false,
                defaultValue: 0);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "LastRun",
                table: "SyncDriver");

            migrationBuilder.DropColumn(
                name: "OUName",
                table: "SyncDriver");

            migrationBuilder.DropColumn(
                name: "OrderByName",
                table: "SyncDriver");

            migrationBuilder.DropColumn(
                name: "PKName",
                table: "SyncDriver");

            migrationBuilder.DropColumn(
                name: "PasswordFixedValue",
                table: "SyncDriver");

            migrationBuilder.DropColumn(
                name: "PasswordSuffix",
                table: "SyncDriver");

            migrationBuilder.DropColumn(
                name: "PasswordSuffixValue",
                table: "SyncDriver");

            migrationBuilder.DropColumn(
                name: "PasswordType",
                table: "SyncDriver");

            migrationBuilder.DropColumn(
                name: "RunAt",
                table: "SyncDriver");

            migrationBuilder.DropColumn(
                name: "Scheduling",
                table: "SyncDriver");
        }
    }
}
