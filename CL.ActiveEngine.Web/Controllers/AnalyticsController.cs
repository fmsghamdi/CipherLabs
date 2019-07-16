using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CL.ActiveEngine.Core.Data;
using CL.ActiveEngine.Core.Data.Automation;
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
        public async Task<IActionResult> Index()
        {
            var logList = await _context.SyncLogs.Take(1000).ToListAsync();
            return View(logList);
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
    }
}