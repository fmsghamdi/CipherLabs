using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;
using CL.ActiveEngine.Core.Data;
using CL.ActiveEngine.Core.Data.Automation;
using CL.ActiveEngine.Core.DBUtility;
using CL.ActiveEngine.Core.Extensions;
using CL.ActiveEngine.Core.Models;
using CL.ActiveEngine.Core.Models.Analytics;
using CL.ActiveEngine.Core.Models.Logs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using OfficeOpenXml;
using OfficeOpenXml.Style;
using Synk.Core.Extensions;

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
            var logReport = await _context.SyncLogs
                .Include(s => s.SyncTransaction)
                .ThenInclude(s => s.SyncDriver)
                .OrderByDescending(s => s.CreateAt)
                .Where(s=>s.ActionType!=ActionTypeOption.Pipeline)
                .Select(s => new TransactionGrid
                {
                    SyncName = s.SyncTransaction.SyncDriver.SyncName,
                    ActionType = s.ActionType,
                    CreateAt = s.CreateAt,
                    Exception = s.Exception,
                    ItemID = s.ItemID,
                    Data = s.Data,
                    Message = s.Message,
                    SyncDriverID = s.SyncTransaction.SyncDriverID,
                    SyncLogID = s.SyncLogID,
                    SyncTransactionID = s.SyncTransactionID
                })
                .Skip(skipSize)
                .Take(100)
                .ToListAsync();
            SetUpPagination(currentPage: page ?? 1);
            return View("_ItemData", logReport); //if empty
        }

        #region Excel
        public async Task<IActionResult> Export()
        {
            //Load all SyncLogs
            var logs = await _context.SyncLogs
                .Include(s => s.SyncTransaction)
                .ThenInclude(s => s.SyncDriver)
                .ToListAsync();
            var file = new MemoryStream();
            int index = 2;
            using (ExcelPackage package = new ExcelPackage(file))
            {
                ExcelWorksheet workSheet = package.Workbook.Worksheets.Add("Synk");
                workSheet.Cells["A1:E1"].Style.Fill.PatternType = ExcelFillStyle.Solid;
                workSheet.Cells["A1:E1"].Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.Azure);
                workSheet.Cells.AutoFitColumns();
                workSheet.Cells[1, 1].Value = "Item ID";
                workSheet.Cells[1, 2].Value = "Sync Name";
                workSheet.Cells[1, 3].Value = "Action Type";
                workSheet.Cells[1, 4].Value = "Item Status";
                workSheet.Cells[1, 5].Value = "Message";

                foreach (var log in logs)
                {


                    workSheet.Cells[index, 1].Value = log.ItemID;
                    workSheet.Cells[index, 2].Value = log.SyncTransaction.SyncDriver.SyncName;
                    workSheet.Cells[index, 3].Value = log.ActionType;

                    if (log.ActionType == ActionTypeOption.Create)
                        workSheet.Cells[index, 4].Value = "Item Created";
                    else if (log.ActionType == ActionTypeOption.Update)
                        workSheet.Cells[index, 4].Value = "Item Updated";
                    else
                        workSheet.Cells[index, 4].Value = "Unable to sync item";

                    if (log.ActionType == ActionTypeOption.Error)
                        workSheet.Cells[index, 5].Value = log.Exception;
                    else
                        workSheet.Cells[index, 5].Value = log.Message;
                    index++;
                }

                //Response.ContentType = 
                //Response.AddHeader("content-disposition", "attachment;filename=" + HttpUtility.UrlEncode("Logs.xlsx", System.Text.Encoding.UTF8));
                System.Net.Mime.ContentDisposition cd = new System.Net.Mime.ContentDisposition
                {
                    FileName = $"logs-{DateTime.Now.ToString("yyyyMMddHHmmss")}.xlsx",
                    Inline = true  // false = prompt the user for downloading;  true = browser to try to show the file inline
                };
                Response.Headers.Add("Content-Disposition", cd.ToString());
                Response.Headers.Add("X-Content-Type-Options", "nosniff");
                return File(package.GetAsByteArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet");
            }

        }
        #endregion
        #region API
        public async Task<IActionResult> GetItem(int id, ActionTypeOption type)
        {
            if (type == ActionTypeOption.Create || type == ActionTypeOption.Update || type == ActionTypeOption.Error)
            {
                //Joint transaction with Driver id
                var item = await _context.SyncLogs.Where(s => s.SyncLogID == id)
                    .Include(s => s.SyncTransaction.SyncDriver)
                    .Select(s => new ItemDetail
                    {
                        ActionType = s.ActionType,
                        CreatedAt = s.CreateAt,
                        JobName = s.SyncTransaction.SyncDriver.SyncName,
                        LogID = s.SyncLogID,
                        NewItemLog =s.ActionType==ActionTypeOption.Create ? JsonConvert.DeserializeObject<NewItemLog>(s.Data) : null,
                        UpdatedItemLog =s.ActionType==ActionTypeOption.Update ? JsonConvert.DeserializeObject<UpdatedItemLog>(s.Data) : null,
                        Exception = s.Exception
                    })
                    .FirstOrDefaultAsync();
                if (type == ActionTypeOption.Error)
                {
                    
                    return PartialView("_ItemError", item);
                }

                //var data = JsonConvert.DeserializeObject<Dictionary<string, string>>(item.Data);
                ////Mappint to item detail class
                //ItemDetail detail = new ItemDetail();
                if (item.ActionType == ActionTypeOption.Create)
                    return PartialView("_ItemCreate", item);
                if (item.ActionType == ActionTypeOption.Update)
                {
                    //Need to improve the query
                    return PartialView("_ItemUpdate", item);
                }

            }
            //Item Policy
            //Get transaction ID
            var itemDetail = await _context.SyncLogs.Where(s => s.SyncLogID == id).Select(s => new {s.SyncLogID, s.SyncTransactionID, s.ItemID }).FirstOrDefaultAsync();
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
            var policyDetail = new ItemDetail();
            policyDetail.ActionType = ActionTypeOption.Policy;
            policyDetail.JobName = driver.SyncName;
            policyDetail.LogID = itemDetail.SyncLogID;
            policyDetail.PolicyItems = items;

            return PartialView("_ItemPolicy", policyDetail);
        }
        #endregion
        #region Dashboard
        private async Task SetDashboardBag(FindBuilder builder = null)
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
            ViewBag.Error = await _context.SyncLogs.Where(s => s.ActionType == ActionTypeOption.Error
            || s.ActionType == ActionTypeOption.Policy || s.ActionType == ActionTypeOption.Constraint).CountAsync();
            //Total constraint violation
            //ViewBag.Constraint = await _context.SyncLogs.Where(s => s.ActionType == ActionTypeOption.Constraint).CountAsync();
            ////Total Policy violation
            //ViewBag.Policy = await _context.SyncLogs.Where(s => s.ActionType == ActionTypeOption.Policy).CountAsync();
            var syncList = await _context.SyncDrivers.Select(s => new { s.SyncDriverID, s.SyncName }).ToListAsync();
            ViewBag.SyncList = new SelectList(syncList, "SyncDriverID", "SyncName");
            //Set Find builder
            ViewBag.FindBuilder = builder;
        }

        public async Task<IActionResult> Search(FindBuilder find)
        {

            //Declare total account
            int totalCount;

            int pageSize = 100;
            if (find.PageSize > 0)
                pageSize = find.PageSize;

            //Consider pagination
            int skipSize = ((find.Page ?? 1) - 1) * 100; //Default pageSize

            IQueryable<SyncLog> logReport;
            //Check oreder by
            if (find.OrderBy == 1)
                logReport = _context.SyncLogs.OrderByDescending(s => s.CreateAt);
            else if (find.OrderBy == 2)
                logReport = _context.SyncLogs.OrderBy(s => s.CreateAt);
            else //Default descnding
                logReport = _context.SyncLogs.OrderByDescending(s => s.CreateAt);
            //Check type
            if (find.Type > ActionTypeOption.NoAction)
            {
                if (find.Type == ActionTypeOption.Error || find.Type == ActionTypeOption.Constraint
                    || find.Type == ActionTypeOption.Policy || find.Type == ActionTypeOption.Pipeline)
                {
                    Expression<Func<SyncLog, bool>> actionType = a => (a.ActionType == ActionTypeOption.Error || a.ActionType == ActionTypeOption.Constraint
                    || a.ActionType == ActionTypeOption.Policy);
                    logReport = logReport.Where(actionType);
                }
                else
                {
                    Expression<Func<SyncLog, bool>> actionType = a => a.ActionType == find.Type;
                    logReport = logReport.Where(actionType);
                }
              
              
            }
            //Check driver
            if (find.SyncDriverID > 0)
            {
                Expression<Func<SyncLog, bool>> actionType = a => a.SyncTransaction.SyncDriverID == find.SyncDriverID;
                //totalCount = await _context.SyncLogs.Where(actionType).CountAsync();
                logReport = logReport.Where(actionType);
            }
            //Check date 
            if (find.Date > 0)
            {
                Expression<Func<SyncLog, bool>> actionType;

                if (find.Date == 1) // Last day
                    actionType = a => a.CreateAt >= DateTime.Now.AddDays(-1).Date && a.CreateAt < DateTime.Now;
                else if (find.Date == 2)
                    actionType = a => a.CreateAt >= DateTime.Now.AddDays(-7).Date;
                else
                    actionType = a => a.CreateAt >= DateTime.Now.AddDays(-30).Date;

                logReport = logReport.Where(actionType);

            }
            //Apply Count first
            totalCount = await logReport.CountAsync();

            //Apply pagination take/skip
            logReport = logReport.Skip(skipSize).Take(pageSize);
            var logReportList = await logReport
                .Select(s => new TransactionGrid
                {
                    SyncName = s.SyncTransaction.SyncDriver.SyncName,
                    ActionType = s.ActionType,
                    CreateAt = s.CreateAt,
                    Exception = s.Exception,
                    ItemID = s.ItemID,
                    Data = s.Data,
                    Message = s.Message,
                    SyncDriverID = s.SyncTransaction.SyncDriverID,
                    SyncLogID = s.SyncLogID,
                    SyncTransactionID = s.SyncTransactionID
                }).ToListAsync();

            SetUpPagination(totalCount, find.Page ?? 1);
            await SetDashboardBag(find);
            return View("_ItemData", logReportList); //if empty
        }
        #endregion
        #region Pagination
        private void SetUpPagination(int totalCount = 0, int? currentPage = 1)
        {
            int pageSize = 100;
            //Get Count of synclogs
            if (totalCount == 0)
                totalCount = _context.SyncLogs.Count();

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
                ViewBag.Pages = allPages + 1; //just for indicator
            else
                ViewBag.Pages = (startIndex) + (allPages > 10 ? 10 : allPages);// Increase by page size and increase 1 for value
        }
        #endregion
    }
}