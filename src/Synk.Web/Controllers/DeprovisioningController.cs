using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CL.ActiveEngine.Core.Data;
using CL.ActiveEngine.Core.Extensions;
using CL.ActiveEngine.Core.Models;
using CL.ActiveEngine.Core.Models.User;
using CL.ActiveEngine.Core.ViewModel.Deprovision;
using CL.ActiveEngine.Web.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Synk.Core.Extensions;

namespace CL.ActiveEngine.Web.Controllers
{
    public class DeprovisioningController : Controller
    {
        private readonly ActiveContext _context;
        public DeprovisioningController(ActiveContext context)
        {
            _context = context;
        }
        #region DeProvesioning
        public async Task<IActionResult> Create()
        {

            await SetDataSourceBagAsync();
            return View();
        }
        [HttpPost]
        public IActionResult Create(DeprovisionSettingViewModel setting)
        {
            //Create new Driver
            if (ModelState.IsValid)
            {
                var driver = new SyncDriver();
                driver.TableName = setting.TableName;
                driver.RunAt = setting.RunAt;
                driver.DataSourceID = setting.SyncID;
                driver.SyncName = setting.SyncName;
                driver.SyncDescription = setting.SyncDescription;
                driver.PKName = setting.EmployeeID;
                driver.SyncType = Core.Models.Synchronize.SyncType.DeProvesioning;
                _context.SyncDrivers.Add(driver);
                _context.SaveChanges();
                return View();
            }
            return View(setting);
        }

        public async Task<IActionResult> Columns(int id, string view)
        {
            var dataSource = await _context.SyncDataSources
                .Where(s => s.SyncDataSourceID == id).FirstOrDefaultAsync();
            using (var connection = await DbFactory.CreateConnectionAsync(dataSource.DbType, dataSource.MapConnection()))
            {
                using (var command = connection.CreateCommand())
                {
                    command.CommandText = DbFactory.CreateSchemaView(dataSource.DbType).SchemaColumnView;
                    //Get Parameter provider 
                    var dbParameter = DbFactory.CreateDbParameter(dataSource.DbType);
                    var parm = command.CreateParameter();
                    parm.ParameterName = dbParameter.TableName;
                    parm.Value = view;
                    command.Parameters.Add(parm);
                    var reader = await command.ExecuteReaderAsync();
                    List<DbColumn> columnList = new List<DbColumn>();
                    while (reader.Read())
                    {
                        columnList.Add(new DbColumn
                        {
                            TableName = reader["TABLE_NAME"].ToString(),
                            ColumnName = reader["COLUMN_NAME"].ToString()
                        });
                    }

                    return Json(columnList.OrderBy(c=>c.ColumnName).Select(c => new { Column = c.ColumnName })
                       .ToList());

                }
            }
        }
        public async Task<IActionResult> Views(int id)
        {
            //1- Load datasource
            var dataSource = await _context.SyncDataSources.Where(s => s.SyncDataSourceID == id)
                .FirstOrDefaultAsync();
            //2- Load all views based on driver data source
            List<DataSourceTable> tableList = new List<DataSourceTable>();
            using (var connection = await DbFactory.CreateConnectionAsync(dataSource.DbType, dataSource.MapConnection()))
            {
                using (var command = connection.CreateCommand())
                {
                    command.CommandText = DbFactory.CreateSchemaView(dataSource.DbType).SchemaTableView;
                    var reader = await command.ExecuteReaderAsync();

                    while (reader.Read())
                    {
                        tableList.Add(new DataSourceTable { TableName = reader["TABLE_NAME"]?.ToString() });
                    }
                }
            }
            return Json(tableList.Select(t => new { ViewName = t.TableName }).ToList());
        }
        #endregion
        #region  Functions
        private async Task SetDataSourceBagAsync()
        {
            var dataSources = await _context.SyncDataSources.Select(s => new { s.DataSourceName, s.SyncDataSourceID }).ToListAsync(); ;
            ViewBag.DataSource = new SelectList(dataSources, "SyncDataSourceID", "DataSourceName");
        }
       
        #endregion
    }
}