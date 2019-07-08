using CL.ActiveEngine.Core.Data;
using CL.ActiveEngine.Core.Extensions;
using CL.ActiveEngine.Core.Models;
using CL.ActiveEngine.Core.Models.Synchronize;
using CL.ActiveEngine.Core.Models.User;
using CL.ActiveEngine.Core.ViewModel;
using CL.ActiveEngine.Web.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.DirectoryServices.ActiveDirectory;
using System.Linq;
using System.Threading.Tasks;

namespace CL.ActiveEngine.Web.Controllers
{
    public class SyncController : Controller
    {
        private readonly ActiveContext _context;
        public SyncController(ActiveContext context)
        {
            _context = context;
        }
        public IActionResult Index()
        {
            return View();
        }
        #region Create
        public async Task<IActionResult> Create()
        {
            //Load DataSource Bag
            await SetDataSourceBagAsync();
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Create(SyncDriverViewModel syncDriver)
        {
            //Create new sync
            SyncDriver driver = new SyncDriver();
            driver.SyncName = syncDriver.SyncName;
            driver.SyncDescription = syncDriver.SyncDescription;
            driver.DataSourceID = syncDriver.SyncID;
            _context.SyncDrivers.Add(driver);
            await _context.SaveChangesAsync();
            return View();
        }
        #endregion
        #region Mapping
        public async Task<IActionResult> Mapping(int id)
        {
            //1- Load driver based on id and its data source
            var driver = await _context.SyncDrivers.Include(d => d.SyncDataSource)
                .Where(d => d.SyncDriverID == id)
                .FirstOrDefaultAsync();
            if (!string.IsNullOrEmpty(driver.TableName)) //Check if mapping configured or not
            {
                ViewBag.ShowTables = false;
                ViewBag.TableName = driver.TableName;
                ViewBag.DataSourceID = driver.SyncDataSource.SyncDataSourceID;
                //Load All SynMapping items
                var syncMapping = await _context.ColumnAttributeMappings.Where(s => s.SyncDriverID == id).ToListAsync();
                ViewBag.MappingList = syncMapping;
            }
            else
            {
                ViewBag.ShowTables = true;
                //2- Load all views based on driver data source
                using (var connection = await DbFactory.CreateConnectionAsync(driver.SyncDataSource.DbType, driver.MapConnection()))
                {
                    using (var command = connection.CreateCommand())
                    {
                        command.CommandText = DbFactory.CreateSchemaView(driver.SyncDataSource.DbType).SchemaTableView;
                        var reader = await command.ExecuteReaderAsync();
                        List<DataSourceTable> tableList = new List<DataSourceTable>();
                        while (reader.Read())
                        {
                            tableList.Add(new DataSourceTable { TableName = reader["TABLE_NAME"]?.ToString() });
                        }
                        //3-Save tables as viewbag
                        ViewBag.TableList = new SelectList(tableList, "TableName", "TableName");
                        //4- Set ViewBag DataSource ID
                        ViewBag.DataSourceID = driver.SyncDataSource.SyncDataSourceID;
                    }
                }
            }
            return View();
        }
        public async Task<IActionResult> GetColumns(int id, string t)
        {

            var syncDataSource = await _context.SyncDataSources.FindAsync(id);
            var connection = await DbFactory.CreateConnectionAsync(syncDataSource.DbType, syncDataSource.MapConnection());
            var command = connection.CreateCommand();
            command.CommandText = DbFactory.CreateSchemaView(syncDataSource.DbType).SchemaColumnView;
            //Get Parameter provider 
            var dbParameter = DbFactory.CreateDbParameter(syncDataSource.DbType);
            var parm = command.CreateParameter();
            parm.ParameterName = dbParameter.TableName;
            parm.Value = t;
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
            ViewBag.ColumnList = new SelectList(columnList, "ColumnName", "ColumnName");
            ViewBag.AttributeList = new SelectList(GetActiveDirectoryAttribute(), "AttributeName", "AttributeName");
            return PartialView("_MappingColumns");
        }
        [HttpPost]
        public IActionResult AddMapping(int id, SyncMapping mapping)
        {
            //Load sync driver
            var driver = _context.SyncDrivers.Where(s => s.SyncDriverID == id).FirstOrDefault();
            driver.TableName = mapping.TableName;
            _context.Entry(driver).State = EntityState.Modified;
            //Start mapping            
            var colMapping = new ColumnAttributeMapping();
            colMapping.AttributeName = mapping.AdAttributeName;
            colMapping.SyncDriverID = id;
            colMapping.MinLength = mapping.MinLength;
            colMapping.TitleCase = mapping.TitleCase?.ToLower() == "on" ? true : false;
            colMapping.ItemName = mapping.ItemName;
            colMapping.PostFix = mapping.PostFix;
            colMapping.Prefix = mapping.Prefix;
            if (mapping.ValueType == SyncMappingValueOptions.FixedValue)
            {
                colMapping.DynamicType = false;
                colMapping.ColumnName = mapping.FixedValue;
            }
            else
            {
                colMapping.DynamicType = true;
                colMapping.ColumnName = mapping.DbColumnName;
            }
            _context.ColumnAttributeMappings.Add(colMapping);
            _context.SaveChanges();
            return RedirectToAction("mapping", "sync", new { id });
        }
        #endregion
        #region Delete
        public IActionResult Delete(int id,int item)
        {
            //load column map
            var columnMap = _context.ColumnAttributeMappings.Where(c => c.MappingID == item).FirstOrDefault();
            _context.Entry(columnMap).State = EntityState.Deleted;
            _context.SaveChanges();
            return RedirectToAction("mapping", "sync", new { id });
        }
        #endregion
        #region  Helpers
        private async Task SetDataSourceBagAsync()
        {
            var dataSources = await _context.SyncDataSources.Select(s => new { s.DataSourceName, s.SyncDataSourceID }).ToListAsync(); ;
            ViewBag.DataSource = new SelectList(dataSources, "SyncDataSourceID", "DataSourceName");
        }
        private List<ActiveDirecotryAttribute> GetActiveDirectoryAttribute()
        {
            var attributeList = new List<ActiveDirecotryAttribute>();
            var context = new DirectoryContext(DirectoryContextType.Forest);

            using (var schema = ActiveDirectorySchema.GetSchema(context))
            {
                var schemalist = schema;
                var userClass = schema.FindClass("user");
                foreach (ActiveDirectorySchemaProperty property in userClass.GetAllProperties())
                {
                    attributeList.Add(new ActiveDirecotryAttribute
                    {
                        AttributeName = property.Name
                    });
                }
            }
            return attributeList;
        }
    }
    #endregion

}