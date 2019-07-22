using Microsoft.EntityFrameworkCore.Migrations;

namespace CL.ActiveEngine.Core.Migrations
{
    /// <summary>
    /// View of summary transaction for last week
    /// </summary>
    public partial class SummaryView : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql($"CREATE view WeeklySummaryView as with WeeklySmmary as" +
                $" (select ActionType, cast(CreateAt as date) MyDay from SyncLogs " +
                $"where CreateAt >= (GETDATE() - 7)) " +
                $"select ActionType, MyDay, count(1) TotalTransaction" +
                $" from WeeklySmmary group by ActionType, MyDay");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {

        }
    }
}
