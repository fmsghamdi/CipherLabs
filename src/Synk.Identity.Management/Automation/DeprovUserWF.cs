using CL.ActiveEngine.AD.Jobs.Queues;
using CL.ActiveEngine.Core.Connectors;
using CL.ActiveEngine.Core.Data;
using CL.ActiveEngine.Core.DBUtility;
using CL.ActiveEngine.Core.Extensions;
using CL.ActiveEngine.Core.Models;
using CL.ActiveEngine.Core.Models.Deprovision;
using CL.ActiveEngine.Core.Models.Domain;
using CL.ActiveEngine.Core.Models.Synchronize;
using CL.ActiveEngine.Core.Package.Pagination;
using CL.ActiveEngine.Workflow.ADSync.Services;
using CL.ActiveEngine.Workflow.ADSync.Services.OfficeApp;
using Microsoft.EntityFrameworkCore;
using Microsoft.Graph;
using Synk.Core.Extensions;
using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CL.ActiveEngine.Workflow.ADSync.Deprovision
{
    public class DeprovUserWF
    {
        private readonly ActiveContext _context;
        private readonly ITaskService _taskService;
        private readonly IBackgroundTaskQueue _taskQueue;
        private readonly IServiceProvider _service;
        private readonly IApiReaderService _apiReader;
        private GraphServiceClient _graphClient;
        string[] _scopes = new string[] { "Directory.ReadWrite.All", "User.ReadWrite.All" };
        public DeprovUserWF(ActiveContext context, ITaskService taskService,
            IBackgroundTaskQueue taskQueue,
            IServiceProvider services,
            IApiReaderService apiReader)
        {
            _context = context;
            _taskService = taskService;
            _taskQueue = taskQueue;
            _service = services;
            _apiReader = apiReader;
        }
        public async Task StartProcessingAsync()
        {
            var driverList = await _context.SyncDrivers
                .Include(s => s.SyncDataSource)
               .Where(s => s.SyncType == Core.Models.Synchronize.SyncType.DeProvesioning
               && s.SyncStatus == SyncStatus.Running)
               .AsNoTracking()
               .ToListAsync();
            //Check again for finished sync
            if (driverList.Count == 0)
                driverList = await _context.SyncDrivers
                .Include(s => s.SyncDataSource)
                .Where(s => s.SyncType == Core.Models.Synchronize.SyncType.DeProvesioning
                && (s.SyncStatus == SyncStatus.Configured || s.SyncStatus == SyncStatus.Completed))
                .AsNoTracking()
                .ToListAsync();
            ItemMap mapper = new ItemMap(_context);
            DeprovisionPagination deprovisionPagination;
            bool dispatchToDb = default;
            foreach (var driver in driverList)
            {
                var connection = await DbFactory.CreateConnectionAsync(driver.SyncDataSource.DbType,
                   driver.MapConnection());
                dispatchToDb = false;
                //read command
                int pageSize = 100;
                var totalRows = await TotalRowsAsync(connection, driver.TableName);
                var pages = Calculator.TotalPages(pageSize, totalRows);
                PaginationSetting settings = new PaginationSetting();
                settings.TableName = driver.TableName;
                settings.PkName = driver.PKName;
                settings.pageSize = pageSize;
                settings.DriverType = driver.DbType;
                deprovisionPagination = new DeprovisionPagination(connection.CreateCommand());
                //Load derpovions settings
                var deprovSync = await _context.SyncDeprovisions
                    .Where(s => s.SyncDriverID == driver.SyncDriverID)
                    .FirstOrDefaultAsync();
                OfficeGraph officeGraph = default;
               
                //Check sync type AD or Office
                if (driver.DomainSourceType == DomainSourceOption.OfficeGraph)
                {
                    officeGraph = await _context.OfficeGraphs
                         .Where(s => s.OfficeGraphID == driver.DomainSourceID)
                         .FirstOrDefaultAsync();
                    _graphClient = new DaemonGraphBuilder()
                               .SetAppId(officeGraph.ClientID)
                               .SetClientSecret(officeGraph.ClientSecret)
                               .SetTenantId(officeGraph.TenantID)
                               .SetAppScopes(_scopes)
                               .Build();
                }
                for (int currentPage = 0; currentPage < pages; currentPage++)
                {
                    settings.CurrentPage = currentPage;
                    var pageCommand = deprovisionPagination.CreateDataPage(settings);
                    var itemList = await mapper.StartItemDeprovisionAsync(driver.PKName, pageCommand);
                    //loop through values and deprovisiong them
                    foreach (var item in itemList)
                    {
                        var deprovItem = await _context.SyncDeprovisionItems
                            .Where(s => s.ItemID == item)
                            .FirstOrDefaultAsync();
                        //Check if user not exist
                        if (deprovItem == null)
                        {
                            //save user and exit the loop
                            deprovItem = new SyncDeprovisionItem();
                            deprovItem.ItemID = item;
                            deprovItem.CratedAt = DateTime.Now;
                            deprovItem.SyncDeprovisionID = deprovSync.SyncDeprovisionID;
                            _context.SyncDeprovisionItems.Add(deprovItem);
                            dispatchToDb = true;
                            continue; //exist the current loop
                        }
                        if (deprovItem.UserRemoved) //exit the connection
                            continue;

                        //Start removing
                        dispatchToDb = await RemoveItemAsync(item, deprovItem, officeGraph, deprovSync);
                    }
                    //Dispatch items to deprov item
                    if (dispatchToDb)
                        await _context.SaveChangesAsync();
                }
            }
        }

        private async Task<bool> RemoveItemAsync(string itemName, SyncDeprovisionItem deprovItem, OfficeGraph graph, SyncDeprovision deprovSettings)
        {
            bool userDeleted = default, userGroupDelete = default, userLicenseDeleted = default;
            //check if delete users 
            var timeToDelete = deprovItem.CratedAt.AddMonths(deprovSettings.DeleteAfter);
            if (timeToDelete < DateTime.Now)
            {
                try
                {
                    await _graphClient.Users[itemName].Request().DeleteAsync(); //remove user
                    deprovItem.UserRemoved = true;
                    userDeleted = true;
                    LogItem(itemName, userDeleted, userLicenseDeleted, userGroupDelete, deprovSettings.SyncDeprovisionID);
                }
                catch(Exception ex)
                {
                    LogItem(itemName, userDeleted, userLicenseDeleted, userGroupDelete, deprovSettings.SyncDeprovisionID, ex);
                    return true;
                }
            }
            if (deprovSettings.RemoveGroup)
            {
                deprovItem.GroupRemoved = true;
                userGroupDelete = true; //remove group
            }
            if (deprovSettings.RemoveLicense)
            {
                deprovItem.LicenseRemoved = true;
                userLicenseDeleted = true; //remove license
            }
            var dispatchToDB = userDeleted || userGroupDelete || userLicenseDeleted;
            if (dispatchToDB)
            {
                _context.Entry(deprovItem).State = EntityState.Modified;
                LogItem(itemName, userDeleted, userLicenseDeleted, userGroupDelete,deprovSettings.SyncDeprovisionID);
            }
            return dispatchToDB;

        }
        public void LogItem(string itemID,bool userDeleted,bool licenseDelete,bool groupDeleted, int deprovID,Exception exception=null)
        {
            SyncDeprovisionLog log = new SyncDeprovisionLog();
            log.ItemID = itemID;
            log.CreatedAt = DateTime.Now;
            log.UserRemoved = userDeleted;
            log.GroupRemoved = groupDeleted;
            log.LicenseRemoved = licenseDelete;
            log.SyncDeprovisionID = deprovID;
            if (exception != null)
                log.Message = exception.Message;
            _context.SyncDeprovisionLogs.Add(log);
        }
        public async Task<int> TotalRowsAsync(DbConnection connection, string tableName)
        {
            object totalRows = 0;
            using (var command = connection.CreateCommand())
            {
                command.CommandText = $"select count(1) from {tableName}";
                totalRows = await command.ExecuteScalarAsync();
            }
            return int.Parse(totalRows.ToString());
        }
    }
}
