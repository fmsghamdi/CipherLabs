using Microsoft.EntityFrameworkCore.Migrations;

namespace CL.ActiveEngine.Core.Migrations
{
    public partial class UpdatingSummaryTransactionDateView : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"ALTER view [dbo].WeeklySummaryView as
                                 with cte as (
                                 select cast(GETDATE()-7 as date) MyDay
                                 union all
                                 select DATEADD(day, 1, MyDay) from cte
                                 where MyDay < cast(GETDATE() as date)
                                 )
                                select MyDay, ActionType, SUM(case when ActionType is null then 0 else 1 end) TotalTransaction from cte
                                 left join SyncLogs[T] on cte.MyDay = CAST(T.CreateAt as date)
                                group by MyDay,ActionType");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {

        }
    }
}
