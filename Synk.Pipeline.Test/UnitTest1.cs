using CL.ActiveEngine.Core.Data;
using CL.ActiveEngine.Core.Extensions;
using CL.ActiveEngine.Core.Models;
using CL.ActiveEngine.Core.Models.Pipeline;
using CL.ActiveEngine.Core.Package.Pagination;
using CL.ActiveEngine.Workflow.ADSync;
using CL.ActiveEngine.Workflow.ADSync.Services;
using CL.ActiveEngine.Workflow.ADSync.Utility;
using CL.Entity.SyncAD;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using PasswordGenerator;
using System.Collections.Generic;
using System.DirectoryServices.AccountManagement;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;

namespace Synk.Pipeline.Test
{
    [TestClass]
    public class UnitTest1
    {
        [TestMethod]
        public async Task TestMethod1()
        {
            var options = new DbContextOptionsBuilder<ActiveContext>()
                .UseSqlServer("Server=.;Database=ActiveEngineDb;Trusted_Connection=True;MultipleActiveResultSets=true")
               .Options;
            var context = new ActiveContext(options);
            //Load oracle testing
            var driver = context.SyncDrivers.Include(s => s.SyncDataSource).Where(s => s.SyncDriverID == 2).FirstOrDefault();
            //Declare connection
            var connection = await DbFactory.CreateConnectionAsync(driver.SyncDataSource.DbType,
                   driver.MapConnection());
            var syncColumns = context.ColumnAttributeMappings.Where(c => c.SyncDriverID == 2).ToList();
            var generator = new Password(8).IncludeNumeric().IncludeLowercase();
            var x = generator.Next();
            Dictionary<string, BasicData> mapperList = new Dictionary<string, BasicData>();
            var itemMap = new ItemMap(context);
            var command = connection.CreateCommand();
            command.CommandText = "select * from vops_all_active_users where employee_id=4410101";
            var (entryDate, editeDate) = await itemMap.StartItemMapAsync(driver, 0, syncColumns, mapperList, command, generator, false);
            HttpClient client = new HttpClient();
            var taskManager = new TaskManager(context);
            var taskReader = taskManager.GetTaskReader();
            var taskList = await taskReader.GetPipelingTask(2);
            var taskService = new TaskWriterService(client);
            var item = mapperList.First().Value;
            //var taskResult = await taskService.GetInsertingTasksAsync(taskList, item);

        }
        [TestMethod]
        public async Task TestPostHooks()
        {
            //var options = new DbContextOptionsBuilder<ActiveContext>()
            //    .UseSqlServer("Server=.;Database=ActiveEngineDb;Trusted_Connection=True;MultipleActiveResultSets=true")
            //   .Options;
            //var context = new ActiveContext(options);
            //HttpClient client = new HttpClient();
            //var taskManager = new TaskManager(context);
            //var taskReader = taskManager.GetTaskReader();
            //var taskService = new TaskWriterService(client);
            //PrincipalContext _context = new PrincipalContext(ContextType.Domain, Domain.GetCurrentDomain().Name);//, "activeeng", "AC.369"))

            //UserPrincipal user = new UserPrincipal(_context);
            //// Create a PrincipalSearcher object to perform the search.
            //PrincipalSearcher ps = new PrincipalSearcher();

            ////// Tell the PrincipalSearcher what to search for.
            ////user.EmployeeId==

            ////Clear Active Directory dictionary
            //ADItem itemData = new ADItem();
            //user.EmployeeId = "4250071";

            //ps.QueryFilter = user;
            //var adUser = ps.FindOne();
            //if (adUser != null)
            //{
            //    var userEntry = adUser.GetUnderlyingObject() as DirectoryEntry;
            //    var item = new PipelineTaskViewModel();
            //    item.ItemID = "4250071";
            //    item.CallWhen = CallOptions.OnInserted;
            //    item.ContentType = ContentTypeOptions.Form;
            //    item.PayLoad = "http://localhost:54932/api/Tasks/SendSMS";
            //    item.TaskID = 2;
            //    item.SyncID = 2;
            //    item.AttributeName = context.ColumnAttributeMappings.Where(s => s.SyncDriverID == 2).Select(c => c.AttributeName);
            //    List<ActiveDirectoryData> activeDirectoryDatas = new List<ActiveDirectoryData>();
            //    foreach (var col in item.AttributeName)
            //    {
            //        ActiveDirectoryData data = new ActiveDirectoryData();
            //        data.AttributeName = col;
            //        data.AttributeValue = userEntry.Properties[col]?.Value;
            //        activeDirectoryDatas.Add(data);
            //    }
            //    itemData.PrimaryKey = item.ItemID;
            //    itemData.Properties = activeDirectoryDatas;
            //    var result = await taskService.GetInsertedTasksAsync(item, itemData);
            //}

        }

    }
}
