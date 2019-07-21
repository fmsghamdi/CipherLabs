using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;
using CL.ActiveEngine.Core.Data;
using CL.ActiveEngine.Core.Data.Automation;
using CL.ActiveEngine.Core.DBUtility;
using CL.ActiveEngine.Core.Extensions;
using CL.ActiveEngine.Core.Models;
using CL.ActiveEngine.Core.Models.Analytics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;

namespace CL.ActiveEngine.Web.Controllers
{
    public class AnalyticsController : Controller
    {
        private readonly ActiveContext _context;
        public AnalyticsController(ActiveContext context)
        {
            _context = context;
        }
        public async Task<IActionResult> Index(int? page)
        {

            await SetDashboardBag();
            int skipSize = ((page ?? 1) - 1) * 100;
            //Load 100 default
            var logReport = await _context.SyncLogs.OrderByDescending(s => s.CreateAt)                
                .Skip(skipSize)
                .Take(100)
                .ToListAsync();
            SetUpPagination(page ?? 1);
            return View("_ItemData", logReport); //if empty
        }


        #region API
        public async Task<IActionResult> GetItem(int id, ActionTypeOption type)
        {
            if (type == ActionTypeOption.Create || type == ActionTypeOption.Update)
            {
                var item = await _context.SyncLogs.Where(s => s.SyncLogID == id).FirstOrDefaultAsync();
                var data = JsonConvert.DeserializeObject<Dictionary<string, string>>(item.Data);
                return PartialView("_ItemCreated", data);
            }
            //Get transaction ID
            var itemDetail = await _context.SyncLogs.Where(s => s.SyncLogID == id).Select(s => new { s.SyncTransactionID, s.ItemID }).FirstOrDefaultAsync();
            //Get Driver id
            var driverId = await _context.SyncTransactions.Where(s => s.SyncTransactionID == itemDetail.SyncTransactionID).Select(s => s.SyncDriverID).FirstOrDefaultAsync();
            //Load driver
            var driver = _context.SyncDrivers.Include(s => s.SyncDataSource).Where(d => d.SyncDriverID == driverId).FirstOrDefault();
            //Load columns
            var columnArray = _context.ColumnAttributeMappings.Where(c => c.SyncDriverID == driver.SyncDriverID && c.MinLength.HasValue).Select(s => new { s.MinLength, s.ItemName, s.ColumnName }).ToArray();
            var columns = string.Join(",", columnArray.Select(s => s.ColumnName).ToArray());
            var connection = await DbFactory.CreateConnectionAsync(driver.SyncDataSource.DbType, driver.SyncDataSource.MapConnection());
            var command = connection.CreateCommand();
            var query = DbFactory.CreateSchemaView(driver.SyncDataSource.DbType).SelectItemView;
            //build query
            var queryFinal = string.Format(query, columns, driver.TableName, driver.PKName);
            command.CommandText = queryFinal;
            var parameter = command.CreateParameter();
            parameter.ParameterName = DbFactory.CreateDbParameter(driver.SyncDataSource.DbType).Pk;
            parameter.Value = itemDetail.ItemID;
            command.Parameters.Add(parameter);
            var reader = command.ExecuteReader();
            Dictionary<string, List<PolicyItem>> items = new Dictionary<string, List<PolicyItem>>();
            PolicyItem policyItem;
            while (reader.Read())
            {
                foreach (var columnName in columnArray)
                {
                    //Loop if concat
                    var itemsName = columnName.ColumnName.Split(',');
                    var dataItem = new List<PolicyItem>();
                    foreach (var item in itemsName)
                    {
                        policyItem = new PolicyItem();
                        var value = reader[item] as string;
                        if (value != null && columnName.MinLength.HasValue && value.Length < columnName.MinLength.Value)
                        {
                            policyItem.RealName = item;
                            policyItem.IsValid = false;
                            policyItem.ItemValue = value;
                            policyItem.MinValue = columnName.MinLength.Value;
                            dataItem.Add(policyItem);
                        }
                    }
                    if (dataItem.Count > 0)
                        items.Add(columnName.ItemName, dataItem);
                }
            }
            return PartialView("_ItemPolicy", items);
        }
        #endregion
        #region Dashboard
        private async Task SetDashboardBag(FindBuilder builder=null)
        {
            var totalUsers = await _context.SyncLogs.CountAsync();
            ViewBag.TotalUser = totalUsers;
            //success
            var successUser = await _context.SyncLogs.Where(s => s.ActionType == ActionTypeOption.Create || s.ActionType == ActionTypeOption.Update).CountAsync();
            ViewBag.Success = successUser;
            //faileds
            var failedUsers = await _context.SyncLogs.Where(s => s.ActionType >= ActionTypeOption.Error && s.ActionType <= ActionTypeOption.Constraint).CountAsync();
            ViewBag.Failed = failedUsers;

            //Total Create
            ViewBag.Create = await _context.SyncLogs.Where(s => s.ActionType == ActionTypeOption.Create).CountAsync();
            //Total Update
            ViewBag.Update = await _context.SyncLogs.Where(s => s.ActionType == ActionTypeOption.Update).CountAsync();
            //Total Error
            ViewBag.Error = await _context.SyncLogs.Where(s => s.ActionType == ActionTypeOption.Error).CountAsync();
            //Total constraint violation
            ViewBag.Constraint = await _context.SyncLogs.Where(s => s.ActionType == ActionTypeOption.Constraint).CountAsync();
            //Total Policy violation
            ViewBag.Policy = await _context.SyncLogs.Where(s => s.ActionType == ActionTypeOption.Policy).CountAsync();
            //Set Find builder
            ViewBag.FindBuilder = builder;
        }

        public async Task<IActionResult> Search(FindBuilder find)
        {
            
            await SetDashboardBag(find);

            int pageSize = 100;
            if (find.PageSize > 0)
                pageSize = find.PageSize;

            SetUpPagination(find.Page??1);
            //Consider pagination
            int skipSize = ((find.Page ?? 1) - 1) * 100; //Default pageSize
            
            IQueryable<SyncLog> logReport;
            //Check type
            if (find.Type == ActionTypeOption.NoAction)
                logReport = _context.SyncLogs.Skip(skipSize).Take(pageSize);
            else
            {
                Expression<Func<SyncLog, bool>> actionType = a => a.ActionType == find.Type;
                logReport = _context.SyncLogs.Where(actionType).Skip(pageSize).Take(pageSize);
            }
            //Check oreder by
            if (find.OrderBy == 1)
                logReport = logReport.OrderByDescending(s => s.CreateAt);
            else if (find.OrderBy == 2)
                logReport = logReport.OrderBy(s => s.CreateAt);
            else //Default descnding
                logReport = logReport.OrderByDescending(s => s.CreateAt);

          

           

            var logReportList = await logReport.ToListAsync();
            return View("_ItemData", logReportList); //if empty
        }
        #endregion
        #region Pagination
        private void SetUpPagination(int? currentPage = 1)
        {
            int pageSize = 100;
            //Get Count of synclogs
            var totalCount = _context.SyncLogs.Count();
            var allPages = Calculator.TotalPages(pageSize, totalCount);

            var pageChunk = allPages - currentPage;

            var pageNo = Math.Ceiling((double)(allPages - pageChunk) / 10);
            var pageLoop = pageNo * 10;

            int startIndex = (int)(pageLoop - 10) + 1; //Decrease per page size then increas 1;          
            if (pageNo == 1)
            {
                if (currentPage == pageLoop) //mean reach to end of the first page
                {
                    startIndex = (int)pageLoop - 5;
                }
            }
            else
            {
                startIndex = (int)currentPage - 5;
            }
            ViewBag.LastPage = allPages;
            ViewBag.CurrentPage = currentPage;
            ViewBag.StartIndex = startIndex;
            if (currentPage == allPages) //mean reach to the end
                ViewBag.Pages = allPages+1; //just for indicator
            else
                ViewBag.Pages = (startIndex) + 10;// Increase by page size and increase 1 for value
        }
        #endregion
    }
}