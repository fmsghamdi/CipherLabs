using CL.ActiveEngine.AD.Jobs.Queues;
using CL.ActiveEngine.Core.Connectors;
using CL.ActiveEngine.Core.Data;
using CL.ActiveEngine.Core.Extensions;
using CL.ActiveEngine.Core.Models;
using CL.ActiveEngine.Core.Models.Connectors;
using CL.ActiveEngine.Core.Models.Deprovision;
using CL.ActiveEngine.Core.Models.Synchronize;
using CL.ActiveEngine.Core.Models.User;
using CL.ActiveEngine.Core.ViewModel;
using CL.ActiveEngine.Core.ViewModel.Deprovision;
using CL.ActiveEngine.Core.ViewModel.Driver;
using CL.ActiveEngine.Web.Models;
using CL.ActiveEngine.Web.Services;
using CL.ActiveEngine.Workflow.ADSync;
using CL.ActiveEngine.Workflow.ADSync.Extensions;
using CL.ActiveEngine.Workflow.ADSync.Services;
using CL.ActiveEngine.Workflow.ADSync.Services.OfficeApp;
using CL.ActiveEngine.Workflow.ADSync.Utility;
using CL.Entity.SyncAD;
using CL.Entity.SyncAD.Hooks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json.Schema;
using OfficeOpenXml;
using OfficeOpenXml.Style;
using Synk.Core.Extensions;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.DirectoryServices;
using System.DirectoryServices.AccountManagement;
using System.DirectoryServices.ActiveDirectory;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using DbType = CL.ActiveEngine.Core.Models.DbType;

namespace CL.ActiveEngine.Web.Controllers
{
    public class SyncController : Controller
    {
        private readonly ActiveContext _context;
        private readonly ITaskService _taskService;
        private readonly IBackgroundTaskQueue _taskQueue;
        private readonly IServiceProvider _service;
        private readonly IApiReaderService _apiReader;
        string[] _scopes = new string[] { "Directory.ReadWrite.All", "User.ReadWrite.All" };
        public SyncController(ActiveContext context, ITaskService taskService, IBackgroundTaskQueue taskQueue,
            IServiceProvider services,
            IApiReaderService apiReader)
        {
            _context = context;
            _taskService = taskService;
            _taskQueue = taskQueue;
            _service = services;
            _apiReader = apiReader;
        }
        public async Task<IActionResult> Index()
        {
            //Load all drivers
            var driverList = await _context.SyncDrivers.Include(s => s.SyncDataSource).ToListAsync();
            return View(driverList);
        }
        #region Create/Edit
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
            driver.SyncType = SyncType.Provesioning;
            driver.SyncItemTypeOption = syncDriver.SyncItemTypeOption;
            driver.DomainSourceType = syncDriver.DomainSourceType;
            if (driver.DomainSourceType == DomainSourceOption.ActiveDirectory)
            {
                driver.DomainSourceID = syncDriver.ADDomainID;
                driver.SyncItemTypeOption = SyncItemTypeOption.User;
            }
            else
            {
                driver.DomainSourceID = syncDriver.OfficeAppID;
            }
            _context.SyncDrivers.Add(driver);
            await _context.SaveChangesAsync();
            return RedirectToAction("mapping", "sync", new { id = driver.SyncDriverID });
        }
        public async Task<IActionResult> EditSync(int id)
        {
            //Load driver
            var driver = await _context.SyncDrivers.Where(s => s.SyncDriverID == id).Select
                (s => new SyncEditViewModel
                {
                    SyncDescription = s.SyncDescription,
                    SyncID = s.SyncDriverID,
                    SyncName = s.SyncName,
                    SyncItemTypeOption = s.SyncItemTypeOption.Value

                }).FirstOrDefaultAsync();
            return View(driver);
        }
        [HttpPost]
        public async Task<IActionResult> EditSync(SyncEditViewModel syncEdit, int id)
        {
            if (!ModelState.IsValid)
                return View(syncEdit);
            //Load driver
            var driver = await _context.SyncDrivers.Where(s => s.SyncDriverID == id)
                .FirstOrDefaultAsync();
            driver.SyncDescription = syncEdit.SyncDescription;
            driver.SyncName = syncEdit.SyncName;
            _context.Entry(driver).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return RedirectToAction("mapping", "sync", new { id });

        }
        public async Task<IActionResult> DeleteJob(int id)
        {
            var currentSync = await _context.SyncDrivers.Where(s => s.SyncDriverID == id).FirstOrDefaultAsync();
            _context.Entry(currentSync).State = EntityState.Deleted;
            await _context.SaveChangesAsync();
            return RedirectToAction("index", "sync");
        }
        #endregion
        #region Mapping
        public async Task<IActionResult> Mapping(int id)
        {
            var syncMapping = await _context.ColumnAttributeMappings
                   .Where(s => s.SyncDriverID == id).ToListAsync();
            ViewBag.MappingList = syncMapping;
            var itemDate = await _context.SyncDrivers.Where(s => s.SyncDriverID == id).Select(s => new { s.TableName, s.SyncItemTypeOption }).FirstOrDefaultAsync();
            ViewBag.ItemType = itemDate.SyncItemTypeOption;
            ViewBag.TableName = itemDate.TableName;

            return View();
        }

        private async Task LoadDataSourceData(SyncDriver driver)
        {
            List<DataSourceTable> tableList = new List<DataSourceTable>();

            //Check the data source either 
            var dataSource = driver.SyncDataSource;
            if (dataSource.DbType == DbType.API)
            {

                var data = await _apiReader.ReadViewsAsync(dataSource.BaseAddress);
                foreach (var view in data)
                {
                    tableList.Add(new DataSourceTable
                    {
                        TableName = view
                    });
                }
            }
            else
            {
                //2- Load all views based on driver data source
                tableList = await GeTableList(dataSource);
            }
            //3-Save tables as viewbag
            ViewBag.TableList = new SelectList(tableList, "TableName", "TableName");
            //4- Set ViewBag DataSource ID
            ViewBag.DataSourceID = driver.SyncDataSource.SyncDataSourceID;
        }

        private async Task<List<DataSourceTable>> GeTableList(SyncDataSource dataSource)
        {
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
            return tableList;
        }

        public async Task<IActionResult> GetColumns(int id)
        {

            var tableName = await SetLookupBag(id, null);
            return PartialView("_MappingColumns", new SyncMapping { TableName = tableName });
        }

        private async Task<string> SetLookupBag(int id, string tableName)
        {
            //1-set 
            //1- Load driver based on id and its data source

            var driver = await _context.SyncDrivers
                .Include(d => d.SyncDataSource)
                .Where(d => d.SyncDriverID == id)
                .FirstOrDefaultAsync();
            //var driver = dataSource.SyncDriver;
            if (!string.IsNullOrEmpty(driver.TableName)) //Check if mapping configured or not
            {
                tableName = driver.TableName;
                ViewBag.ShowTables = false;
                ViewBag.TableName = driver.TableName;
                ViewBag.DataSourceID = driver.SyncDataSource.SyncDataSourceID;
                await ViewColumnsBag(driver.SyncDataSource, driver.TableName);
            }
            else
            {
                ViewBag.ShowTables = true;
                await LoadDataSourceData(driver);
            }

            var attributeList = await GetActiveDirectoryAttributeAsync(driver.DomainSourceType.Value, driver.DomainSourceID.Value, driver.SyncItemTypeOption.Value);

            //Load Active Directory Attribute
            ViewBag.AttributeList = new SelectList(attributeList
                , "AttributeName", "AttributeName");
            //return tableName 
            return tableName;
        }

        private async Task ViewColumnsBag(SyncDataSource syncDataSource, string tableName)
        {
            List<DbColumn> columnList = await GetViewColumns(syncDataSource, tableName);
            ViewBag.ColumnList = new SelectList(columnList.OrderBy(c => c.ColumnName).ToList(), "ColumnName", "ColumnName");
        }

        private async Task<List<DbColumn>> GetViewColumns(SyncDataSource syncDataSource, string tableName)
        {
            List<DbColumn> columnList = new List<DbColumn>();
            //check datasource type
            if (syncDataSource.DbType == DbType.API)
            {
                var responseColumns = await _apiReader.ReadColumns(syncDataSource.BaseAddress, tableName);
                foreach (var column in responseColumns)
                {
                    columnList.Add(new DbColumn
                    {
                        TableName = tableName,
                        ColumnName = column.ColumnName
                    });
                }
            }
            else
            {
                using (var connection = await DbFactory.CreateConnectionAsync(syncDataSource.DbType, syncDataSource.MapConnection()))
                {
                    using (var command = connection.CreateCommand())
                    {
                        command.CommandText = DbFactory.CreateSchemaView(syncDataSource.DbType).SchemaColumnView;
                        //Get Parameter provider 
                        var dbParameter = DbFactory.CreateDbParameter(syncDataSource.DbType);
                        var parm = command.CreateParameter();
                        parm.ParameterName = dbParameter.TableName;
                        parm.Value = tableName;
                        command.Parameters.Add(parm);
                        var reader = await command.ExecuteReaderAsync();

                        while (reader.Read())
                        {
                            columnList.Add(new DbColumn
                            {
                                TableName = reader["TABLE_NAME"].ToString(),
                                ColumnName = reader["COLUMN_NAME"].ToString()
                            });
                        }


                    }
                }
            }

            return columnList;
        }

        [HttpPost]
        public IActionResult AddMapping(int id, SyncMapping mapping)
        {
            //Load sync driver
            var driver = _context.SyncDrivers.Where(s => s.SyncDriverID == id).FirstOrDefault();
            //Check if create or update
            if (mapping.MapID == 0) //update
            {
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
            }
            else //Update
            {
                var colMapping = _context.ColumnAttributeMappings.Where(c => c.MappingID == mapping.MapID).FirstOrDefault();
                colMapping.AttributeName = mapping.AdAttributeName;
                colMapping.MinLength = mapping.MinLength;
                colMapping.TitleCase = mapping.TitleCase?.ToLower() == "on" ? true : false;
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
                    colMapping.ColumnName =  mapping.DbColumnName;
                }
                _context.Entry(colMapping).State = EntityState.Modified;
            }
            _context.SaveChanges();
            return RedirectToAction("mapping", "sync", new { id });
        }
        #endregion
        #region  EditMap
        public async Task<IActionResult> Edit(int id)
        {
            //Load map data based on id
            var mapdata = await _context.ColumnAttributeMappings.Where(c => c.MappingID == id).FirstOrDefaultAsync();

            //Load table name
            var dataSource = await _context.SyncDrivers.Where(s => s.SyncDriverID == mapdata.SyncDriverID).Include(s => s.SyncDataSource)
                .Select(s => new { s.SyncDataSource.SyncDataSourceID, s.TableName }).FirstOrDefaultAsync();

            //map to sync
            var mapData = await _context.ColumnAttributeMappings
                .Where(c => c.MappingID == id)
                 .Select(c => new SyncMapping
                 {
                     TableName = dataSource.TableName,
                     AdAttributeName = c.AttributeName,
                     ItemName = c.ItemName,
                     MapID = c.MappingID,
                     PostFix = c.PostFix,
                     Prefix = c.Prefix,
                     MinLength = c.MinLength,
                     TitleCase = c.TitleCase == true ? "on" : "off",
                     ValueType = c.DynamicType == true ? SyncMappingValueOptions.DataBaseValue : SyncMappingValueOptions.FixedValue,
                     DbColumnName = c.ColumnName
                 })
                .FirstOrDefaultAsync();
            await SetLookupBag(mapdata.SyncDriverID, dataSource.TableName);

            return PartialView("_MappingColumns", mapData);
        }
        #endregion
        #region SyncSettings()
        public async Task<IActionResult> Settings(int id)
        {
            var syncData = await _context.SyncDrivers
                .Include(s => s.SyncDataSource)
                .Where(s => s.SyncDriverID == id)
                //.Select(s=>new {s.OUName,s.Scheduling,s.PKName,s.OrderByName,s.UpdateChekerName,s.RunAt,s.ConstraintOption,s.SyncItemTypeOption })
                .FirstOrDefaultAsync();


            await SetupSyncSetting(syncData);
            //Return the model and mapp
            SyncSettingViewModel settings = new SyncSettingViewModel();

            settings.OUName = syncData.OUName;
            settings.Scheduling = syncData.Scheduling;
            settings.PKName = syncData.PKName;
            settings.SyncItemTypeOption = syncData.SyncItemTypeOption;
            if (syncData.RunAt.HasValue)
                settings.RunAt = syncData.RunAt.Value.ToString("HH:mm");
            if (syncData.ConstraintOption.HasValue)
                settings.ConstraintOption = syncData.ConstraintOption.Value;

            return View(settings);
        }
        //4-Save Settings
        [HttpPost]
        public async Task<IActionResult> Settings(int id, SyncSettingViewModel setting)
        {

            //Load Sync Driver for setting
            var driver = await _context.SyncDrivers.FindAsync(id);

            //Calculate 
            if (setting.Scheduling == SchedulingOption.Dayliy)
            {
                var hours = setting.RunAt.Split(':');
                //Create new TimeSpan
                var time = new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day, int.Parse(hours.First()), int.Parse(hours.Last()), 0);
                driver.RunAt = time;
            }
            //check if update or insert              
            driver.OUName = setting.OUName;
            driver.Scheduling = setting.Scheduling;
            driver.PKName = setting.PKName;
            driver.SyncStatus = SyncStatus.Configured;
            driver.ConstraintOption = setting.ConstraintOption;
            //Save Changes
            _context.Entry(driver).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return RedirectToAction("index", "sync");

        }
        private async Task SetupPatternBagAsync(SyncDriver syncData)
        {
            var dataSource = syncData.SyncDataSource;
            List<DbPasswordColumn> columnList = new List<DbPasswordColumn>();
            if (dataSource.DbType == DbType.API)
            {
                var columns = await _apiReader.ReadColumns(dataSource.BaseAddress, syncData.TableName);
                var numberColumns = columns.Where(c => c.DataType == DataCatalogType.Numer).OrderBy(c => c.ColumnName)
                    .ToList();
                foreach (var digit in numberColumns)
                {
                    columnList.Add(new DbPasswordColumn
                    {
                        ColumnName = digit.ColumnName
                    });
                }
            }
            else
            {
                using (var connection = await DbFactory
                     .CreateConnectionAsync(syncData.SyncDataSource.DbType, syncData.SyncDataSource.MapConnection()))
                {
                    using (var command = connection.CreateCommand())
                    {
                        command.CommandText = DbFactory.CreateSchemaView(syncData.SyncDataSource.DbType).SchemaColumnView;
                        var parameter = command.CreateParameter();
                        parameter.ParameterName = DbFactory.CreateDbParameter(syncData.SyncDataSource.DbType).TableName;
                        parameter.Value = syncData.TableName;
                        command.Parameters.Add(parameter);
                        using (var reader = await command.ExecuteReaderAsync())
                        {
                            while (reader.Read())
                            {
                                columnList.Add(new DbPasswordColumn
                                {
                                    ColumnName = reader["COLUMN_NAME"].ToString()
                                });
                            }
                        }
                    }
                }
            }
            ViewBag.PatternList = new SelectList(columnList, "ColumnName", "ColumnName");

        }
        private async Task SetupSyncSetting(SyncDriver syncData)
        {
            List<DbDateTime> dateTimeList = new List<DbDateTime>();
            List<DbPirmaryKeyColumn> pkList = new List<DbPirmaryKeyColumn>();
            //Check if API DataSource or not
            var dataSource = syncData.SyncDataSource;
            if (dataSource.DbType == DbType.API)
            {
                var columns = await _apiReader.ReadColumns(dataSource.BaseAddress, syncData.TableName);
                var dateTimeColumns = columns.Where(c => c.DataType == DataCatalogType.Date).ToList();
                var pkColumns = columns.Where(c => c.IsPK == true).ToList();
                foreach (var dateTime in dateTimeColumns)
                {
                    dateTimeList.Add(new DbDateTime
                    {
                        DateTimeName = dateTime.ColumnName
                    });
                }
                foreach (var pk in pkColumns)
                {
                    pkList.Add(new DbPirmaryKeyColumn { ColumnName = pk.ColumnName });
                }
            }
            else
            {
                var connection = await DbFactory.CreateConnectionAsync(syncData.SyncDataSource.DbType, syncData.SyncDataSource.MapConnection());
                var command = connection.CreateCommand();
                command.CommandText = DbFactory.CreateSchemaView(syncData.SyncDataSource.DbType).SchemaColumnDateTimeView;
                var parameter = command.CreateParameter();
                parameter.ParameterName = DbFactory.CreateDbParameter(syncData.SyncDataSource.DbType).TableName;
                parameter.Value = syncData.TableName;
                command.Parameters.Add(parameter);
                var reader = await command.ExecuteReaderAsync();
                //Read DateTime forTable

                while (reader.Read())
                {
                    dateTimeList.Add(new DbDateTime { DateTimeName = reader["COLUMN_NAME"].ToString() });
                }
                //Close Reader
                reader.Close();
                //Get Primary Key List
                command.CommandText = DbFactory.CreateSchemaView(syncData.SyncDataSource.DbType).SchemaPKColumnView;
                reader = await command.ExecuteReaderAsync();
                while (reader.Read())
                {
                    pkList.Add(new DbPirmaryKeyColumn { ColumnName = reader["COLUMN_NAME"].ToString() });
                }
                reader.Close();
                //Close & dispose objects
                connection.Dispose();
                command.Dispose();
                reader.Close();
            }
            //check if domain source
            if (syncData.DomainSourceType == DomainSourceOption.ActiveDirectory)
            {
                var ouList = GetActiveDirectoryOu();
                ViewBag.OUList = new SelectList(ouList, "OUName", "OUName", syncData.OUName);
            }
            else
            {
                var emptyOu = Enumerable.Empty<ADOrganizationUnit>();
                ViewBag.OUList = new SelectList(emptyOu, "OUName", "OUName");
            }
            //Set SyncId Bag
            ViewBag.SyncID = syncData.SyncDriverID;
            ViewBag.DateTimeList = new SelectList(dateTimeList, "DateTimeName", "DateTimeName");
            ViewBag.PkList = new SelectList(pkList.OrderBy(pk => pk.ColumnName).ToList(), "ColumnName", "ColumnName");
        }
        #endregion
        #region PasswordSetting
        public async Task<IActionResult> PasswordSetting(int id)
        {
            //Load sync driver
            var driver = _context.SyncDrivers.Include(s => s.SyncDataSource).Where(s => s.SyncDriverID == id).FirstOrDefault();
            SyncPasswordSetting setting = new SyncPasswordSetting();
            setting.SyncName = driver.SyncName;
            await SetupPatternBagAsync(driver);
            return View(setting);
        }
        [HttpPost]
        public async Task<IActionResult> PasswordSetting(int id, SyncPasswordSetting passwordSetting)
        {
            //Load driver
            var driver = await _context.SyncDrivers.Where(s => s.SyncDriverID == id).FirstOrDefaultAsync();
            driver.PasswordType = passwordSetting.PasswordType;
            driver.PasswordSuffix = passwordSetting.PasswordSuffix;
            driver.PasswordSuffixValue = passwordSetting.PasswordSuffixValue;
            driver.PasswordFixedValue = passwordSetting.PasswordFixedValue;
            _context.Entry(driver).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return RedirectToAction("index", "sync");
        }
        #endregion
        #region Delete
        public IActionResult Delete(int id, int item)
        {
            //load column map
            var columnMap = _context.ColumnAttributeMappings.Where(c => c.MappingID == item).FirstOrDefault();
            _context.Entry(columnMap).State = EntityState.Deleted;
            _context.SaveChanges();
            return RedirectToAction("mapping", "sync", new { id });
        }
        #endregion
        #region Mode

        public IActionResult Mode(int id)
        {
            var istransactionExist = _context.SyncTransactions.Where(s => s.SyncDriverID == id
            && (s.SyncStarted == null || s.SyncFinished == null)).Any();
            if (istransactionExist)
                return View("_SyncModeError");
            //Check again if there is full sync occured or not
            var fullSyncExist = _context.SyncTransactions.Where(s => s.SyncMode == SyncMode.Full && s.SyncDriverID == id).Any();
            if (!fullSyncExist)
                return View("_SyncFullError");
            //Load Driver name and id
            var driver = _context.SyncDrivers.Where(s => s.SyncDriverID == id)
                .Select(s => new { s.SyncName, s.SyncDriverID }).
                FirstOrDefault();
            var modeSetting = new SyncModeSetting();
            modeSetting.SyncID = driver.SyncDriverID;
            modeSetting.SyncName = driver.SyncName;

            return View(modeSetting);
        }
        [HttpPost]
        public async Task<IActionResult> Mode(SyncModeSetting modeSetting)
        {
            if (!ModelState.IsValid)
                return View(modeSetting);
            //Check if there is exist job


            //Added new SyncTransaction
            var transaction = new SyncTransaction();
            transaction.SyncMode = SyncMode.Full;
            transaction.SyncInstant = modeSetting.RunNow == "true" ? true : false;
            transaction.SyncDriverID = modeSetting.SyncID;
            _context.SyncTransactions.Add(transaction);

            await _context.SaveChangesAsync();
            return RedirectToAction("index", "sync");
        }
        public IActionResult Run(int id)
        {
            var istransactionExist = _context.SyncTransactions.Where(s => s.SyncDriverID == id
           && (s.SyncStarted == null || s.SyncFinished == null)).Any();
            if (istransactionExist)
                return View("_SyncModeError");

            var transaction = new SyncTransaction();
            transaction.SyncMode = SyncMode.Full;
            transaction.SyncInstant = true;
            transaction.SyncDriverID = id;
            _context.SyncTransactions.Add(transaction);
            _context.SaveChanges();
            return RedirectToAction("index", "sync");
        }
        #endregion
        #region  Helpers
        private async Task SetDataSourceBagAsync()
        {
            var dataSources = await _context.SyncDataSources.Select(s => new { s.DataSourceName, s.SyncDataSourceID }).ToListAsync(); ;
            ViewBag.DataSource = new SelectList(dataSources, "SyncDataSourceID", "DataSourceName");
            //Set Domain controller list
            var domainList = await _context.DomainSettings.Select(s => new { s.DomainSettingID, s.DomainName }).ToListAsync();
            ViewBag.DomainList = new SelectList(domainList, "DomainSettingID", "DomainName");
            //Set Office 365 list
            var officeApps = await _context.OfficeGraphs.Select(s => new { s.OfficeGraphID, s.AppName }).ToListAsync();
            ViewBag.OfficeAppList = new SelectList(officeApps, "OfficeGraphID", "AppName");
        }
        private async Task<List<ActiveDirecotryAttribute>> GetActiveDirectoryAttributeAsync(DomainSourceOption option, int domainSourceId, SyncItemTypeOption itemType)
        {
            List<ActiveDirecotryAttribute> attributeList;
            if (option == DomainSourceOption.ActiveDirectory)
            {
                //Load Delegation Account
                var domain = await _context.DomainSettings.Where(d => d.DomainSettingID == domainSourceId).FirstOrDefaultAsync();
                attributeList = new List<ActiveDirecotryAttribute>();
                var context = new DirectoryContext(DirectoryContextType.Forest,
                    domain.DomainName,
                    domain.DelegationAccountName,
                    domain.DelegationPassword);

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
            }
            else
            {
                if (itemType == SyncItemTypeOption.User)
                    attributeList = OfficeAttributeService.AttributeItems();
                else
                    attributeList = OfficeAttributeService.ContactItems();
            }
            return attributeList;
        }
        public List<ADOrganizationUnit> GetActiveDirectoryOu()
        {


            //Load delegation
            var domain = _context.DomainSettings.FirstOrDefault();
            var domainPath = domain.DomainName.ConvertDomainToPath();
            PrincipalContext pc = new PrincipalContext(ContextType.Domain, domain.DomainName,
                domain.DelegationAccountName, domain.DelegationPassword);
            //DirectoryEntry rootDSE = new DirectoryEntry("LDAP://RootDSE");

            //string defaultContext = rootDSE.Properties["defaultNamingContext"][0].ToString();


            List<ADOrganizationUnit> orgUnits = new List<ADOrganizationUnit>();

            DirectoryEntry startingPoint = new DirectoryEntry($"LDAP://{pc.ConnectedServer}/{domainPath}", domain.DelegationAccountName, domain.DelegationPassword);

            DirectorySearcher searcher = new DirectorySearcher(startingPoint);
            searcher.Filter = "(objectCategory=organizationalUnit)";

            foreach (SearchResult res in searcher.FindAll())
            {
                orgUnits.Add(new ADOrganizationUnit { OUName = res.Path });
            }
            return orgUnits;
        }

        #endregion
        #region Emulate
        public async Task<IActionResult> Print(int id)
        {
            var generator = PasswordFactory.CreatePasswordGenerator();
            var driver = await _context.SyncDrivers
                .Include(s => s.SyncDataSource)
                .Where(s => s.SyncDriverID == id).AsNoTracking().FirstOrDefaultAsync();
            var syncColumns = _context.ColumnAttributeMappings.Where(c => c.SyncDriverID == driver.SyncDriverID).ToList();
            var columngroups = syncColumns.Select(c => c.ColumnName).ToArray();
            var columnsList = columngroups.ToList();
            columnsList.Add(driver.PKName);
            var columnsArray = columnsList.GroupBy(s => s).Select(s => s.First()).ToArray();
            var columnsString = string.Join(",", columnsArray.Where(s => s != null));
            var connection = await DbFactory.CreateConnectionAsync(driver.SyncDataSource.DbType,
                   driver.MapConnection());
            string commandText = $"select top 10 {columnsString} from {driver.TableName}";
            SqlDataAdapter adapter = new SqlDataAdapter();
            adapter.SelectCommand = new SqlCommand(commandText, connection as SqlConnection);
            DataTable table = new DataTable();
            adapter.Fill(table);
            ItemMap itemMap = new ItemMap(_context);
            Dictionary<string, BasicData> mapperList = new Dictionary<string, BasicData>();
            var dataTable = itemMap.StartItemMapAsync(driver, 0, syncColumns, mapperList, generator, table);
            //Export excel
            var file = new MemoryStream();
            int row = 1,cols=1;
            ExcelPackage.LicenseContext = OfficeOpenXml.LicenseContext.NonCommercial;
            using (ExcelPackage package = new ExcelPackage(file))
            {
                ExcelWorksheet workSheet = package.Workbook.Worksheets.Add("Synk");
                workSheet.Cells["A1:B1"].Style.Fill.PatternType = ExcelFillStyle.Solid;
                workSheet.Cells["A1:B1"].Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.Azure);
                workSheet.Cells.AutoFitColumns();
                workSheet.Cells[1, 1].Value = "ad Attribute";
                workSheet.Cells[1, 2].Value = "ad Value";
                var items=mapperList.Values.Select(v => v.Items).First();
                var adAttributes = items.Select(s => s.AttributeName).ToList();
                foreach(var attribute in adAttributes)
                {
                    workSheet.Cells[row, cols].Value = attribute;
                    cols = cols + 1;

                }
                row = row + 1;
                cols = 1;
                foreach (var map in mapperList)
                {

                    foreach (var item in map.Value.Items)
                    {
                        workSheet.Cells[row, cols].Value = item.ColumnValue;
                        cols = cols + 1;
                    }
                    row = row + 1;
                    cols = 1;
                }              
                System.Net.Mime.ContentDisposition cd = new System.Net.Mime.ContentDisposition
                {
                    FileName = $"samples-{DateTime.Now.ToString("yyyyMMddHHmmss")}.xlsx",
                    Inline = true  // false = prompt the user for downloading;  true = browser to try to show the file inline
                };
                Response.Headers.Add("Content-Disposition", cd.ToString());
                Response.Headers.Add("X-Content-Type-Options", "nosniff");
                return File(package.GetAsByteArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet");
            }
        }
        #endregion
        #region IndividualSync
        [HttpPost]
        public async Task<IActionResult> SyncNow(IndividualSync individualSync)
        {
            //Load sync driver
            var driver = await _context.SyncDrivers.Include(s => s.SyncDataSource)
                .Include(s => s.SyncDataSource)
                .Where(s => s.SyncDriverID == individualSync.SyncID)
                .FirstOrDefaultAsync();



            var dataSource = driver.SyncDataSource;

            // Tuple<Dictionary<string, BasicData>,object entryDate,object updatDate> itemList = new Dictionary<string, BasicData>();
            Tuple<Dictionary<string, BasicData>> itemList;
            //Start sync user
            var userBbuilder = new UserBuilder();
            var officeBuilder = new OfficeUserBuilder();
            if (dataSource.DbType == DbType.API)
            {
                var result = await _apiReader.ItemDetail(dataSource.BaseAddress, driver.TableName, driver.PKName, individualSync.PrimaryKey);
                //Get colmns
                var syncColumns = await _context.ColumnAttributeMappings
                    .Where(c => c.SyncDriverID == driver.SyncDriverID)
                    .ToListAsync();
                BasicData item = new BasicData();
                var password = PasswordFactory.CreatePasswordGenerator();
                itemList = result.MapColumn(syncColumns, driver, password);

                //itemList.Add(individualSync.PrimaryKey, item);
            }
            else
                itemList = await GetItemAsync(driver, individualSync.PrimaryKey);

            var basicData = itemList.Item1.Values.FirstOrDefault();


            //Create instance
            if (itemList.Item1.Count > 0)
            {
                //Declare new synctransaction
                var transaction = new SyncTransaction
                {
                    SyncDriverID = driver.SyncDriverID,
                    CurrentPage = 0,
                    SyncMode = SyncMode.Individual,
                    SyncStarted = DateTime.Now
                };
                //Add transaction to context
                _context.SyncTransactions.Add(transaction);
                if (driver.DomainSourceType == DomainSourceOption.ActiveDirectory)
                {
                    //Declare domain settings
                    var domainSettings = await _context.DomainSettings.FirstOrDefaultAsync();
                    //Create user
                    await userBbuilder.CreateUserAsync(driver.OUName, itemList.Item1, _context,
                        transaction, driver.ConstraintOption.Value,
                        _taskService, _taskQueue, _service,
                        domainSettings.DomainName, domainSettings.DelegationAccountName,
                        domainSettings.DelegationPassword, null, null);
                    //Set basic data as column vale
                    basicData.Items.ForEach(item =>
                    {
                        if (item.AttributeName != "whenCreated" && item.AttributeName != "whenChanged")
                            item.AttributeValue = item.ColumnValue;
                    });
                    //////Set created date and update date
                    //var entryDate = basicData.Items.Where(i => i.AttributeName == "whenCreated").FirstOrDefault();     
                    //entryDate.ColumnValue = itemList.Item2;

                    //var updateDate = basicData.Items.Where(i => i.AttributeName == "whenChanged").FirstOrDefault();
                    //updateDate.ColumnValue = itemList.Item3;
                }
                else
                {
                    var appData = await _context.OfficeGraphs.Where(app => app.OfficeGraphID == driver.DomainSourceID).FirstOrDefaultAsync();
                    DaemonGraphBuilder graphBuilder = new DaemonGraphBuilder();
                    var graphClient = graphBuilder
                          .SetAppId(appData.ClientID)
                          .SetTenantId(appData.TenantID)
                          .SetClientSecret(appData.ClientSecret)
                          .SetAppScopes(_scopes)
                          .Build();
                    await officeBuilder.CreateUserAsync(itemList.Item1, graphClient,
                        _context, transaction,
                          _taskService,
                        _taskQueue, _service);
                    //Retrive  items
                    basicData.Items.ForEach(item =>
                    {
                        item.AttributeValue = item.ColumnValue;
                    });
                    basicData.Items = basicData.Items.ToList();

                }
                //update transaction sync end
                transaction.SyncFinished = DateTime.Now;

                await _context.SaveChangesAsync();
            }
            ViewBag.ItemValid = true;
            ViewBag.ExistAD = true;




            //Add logs
            ViewBag.Logs = await _context.SyncLogs.Where(s => s.ItemID == individualSync.PrimaryKey).OrderByDescending(s => s.CreateAt).Take(20).ToListAsync();
            //Set SyncDriver ID
            basicData.SyncID = driver.SyncDriverID;
            return PartialView("_ItemSearch", basicData);
        }
        public async Task<Tuple<Dictionary<string, BasicData>>> GetItemAsync(SyncDriver syncDriver, string itemID)
        {

            //Declare MapperList
            Dictionary<string, BasicData> mapperList = new Dictionary<string, BasicData>();
            List<string> columnItems = new List<string>();
            //Get driver columns
            var syncColumns = await _context.ColumnAttributeMappings.Where(c => c.SyncDriverID == syncDriver.SyncDriverID).ToListAsync();
            var columnAttributes = syncColumns.Select(c => c.ColumnName).ToList();
            columnItems.AddRange(columnAttributes);
            columnItems.Add(syncDriver.PKName);

            var columnList = string.Join(",", columnItems.GroupBy(column => column).Select(c => c.First()));
            using (var connection = await DbFactory.CreateConnectionAsync(syncDriver.SyncDataSource.DbType, syncDriver.SyncDataSource.MapConnection()))
            {
                //2- Define Command
                var command = connection.CreateCommand();

                //3- Define View
                var findView = DbFactory.CreateSchemaView(syncDriver.SyncDataSource.DbType).FindItemByPkView;
                command.CommandText = string.Format(findView, columnList, syncDriver.TableName, syncDriver.PKName);

                //Get Parameter provider 
                var dbParameter = DbFactory.CreateDbParameter(syncDriver.SyncDataSource.DbType).Pk;
                var parm = command.CreateParameter();
                parm.ParameterName = dbParameter;
                parm.Value = itemID;
                command.Parameters.Add(parm);
                ItemMap itemMap = new ItemMap(_context);
                //Get password generator
                var generator = PasswordFactory.CreatePasswordGenerator();
                itemMap.StartItemMapAsync(syncDriver, 0, syncColumns, mapperList, generator, null, false);
                return null;

            }
        }
        #endregion
        #region DeProvesioning
        public async Task<IActionResult> Deprovisioning()
        {
            await SetDataSourceBagAsync();
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Deprovisioning(SyncDeprovisionViewModel syncDriver)
        {
            await SetDataSourceBagAsync();
            //Create new sync for deprovesiongs
            SyncDriver driver = new SyncDriver();
            driver.SyncName = syncDriver.SyncName;
            driver.SyncDescription = syncDriver.SyncDescription;
            driver.DataSourceID = syncDriver.DataSourceID;
            driver.SyncType = SyncType.DeProvesioning;
            driver.DomainSourceType = syncDriver.DomainSourceType;
            if (syncDriver.DomainSourceType == DomainSourceOption.ActiveDirectory)
                driver.DomainSourceID = syncDriver.ADDomainID;
            else
                driver.DomainSourceID = syncDriver.OfficeAppID;
            driver.TableName = syncDriver.TableName;
            driver.PasswordType = Core.Models.PaswordTypeOption.None;
            _context.SyncDrivers.Add(driver);
            //adding sync to deprov settings
            SyncDeprovision syncDeprovision = new SyncDeprovision();
            syncDeprovision.DeleteAfter = syncDriver.DeleteAfter;
            syncDeprovision.RemoveGroup = syncDriver.RemoveGroup ?? false;
            syncDeprovision.GroupList = syncDriver.GroupList;
            syncDeprovision.RemoveLicense = syncDriver.RemoveLicense ?? false;
            syncDeprovision.LicenseList = syncDriver.LicneseList;
            syncDeprovision.SyncDriverID = driver.SyncDriverID;
            _context.SyncDeprovisions.Add(syncDeprovision);
            await _context.SaveChangesAsync();
            return View();
        }
        public async Task<IActionResult> EditDeprov(int id)
        {
            await SetDataSourceBagAsync();
            //load driver 
            var driver = await _context.SyncDrivers.Include(s => s.SyncDataSource)
                .Where(s => s.SyncDriverID == id)
                .Select(s => new SyncDeprovisionViewModel
                {
                    SyncID = s.SyncDriverID,
                    SyncDescription = s.SyncDescription,
                    SyncName = s.SyncName,
                    DataSourceID = s.SyncDataSource.SyncDataSourceID,
                    DomainSourceType = s.DomainSourceType.Value,
                    TableName = s.TableName,
                    UserPrincipleName = s.PKName,
                    OfficeAppID = s.DomainSourceID

                }).FirstOrDefaultAsync();
            //Load datasourc name
            driver.DataSourceName = await _context.SyncDataSources
                .Where(s => s.SyncDataSourceID == driver.DataSourceID)
                .Select(s => s.DataSourceName).FirstOrDefaultAsync();
            //Load deprovision setting
            var deprovisionSettings = await _context.SyncDeprovisions
                .Where(s => s.SyncDriverID == driver.SyncID)
                .FirstOrDefaultAsync();
            driver.DeleteAfter = deprovisionSettings.DeleteAfter;
            driver.RemoveLicense = deprovisionSettings.RemoveLicense;
            driver.RemoveGroup = deprovisionSettings.RemoveGroup;
            driver.LicneseList = deprovisionSettings.LicenseList;
            driver.GroupList = deprovisionSettings.GroupList;
            return View(driver);
        }

        [HttpPost]
        public async Task<IActionResult> EditDeprov(int id, SyncDeprovisionViewModel syncDeprovision)
        {
            if (!ModelState.IsValid)
                return View(syncDeprovision);
            //load deprovision setting
            var deprovSettings = await _context
                .SyncDeprovisions
                .Where(s => s.SyncDeprovisionID == id)
                .FirstOrDefaultAsync();
            deprovSettings.RemoveGroup = syncDeprovision.RemoveGroup ?? false;
            deprovSettings.GroupList = syncDeprovision.GroupList;
            deprovSettings.LicenseList = syncDeprovision.LicneseList;
            deprovSettings.RemoveLicense = syncDeprovision.RemoveLicense ?? false;
            deprovSettings.DeleteAfter = syncDeprovision.DeleteAfter;
            _context.Entry(deprovSettings).State = EntityState.Modified;
            //Load driver
            var driver = await _context.SyncDrivers
                .Where(s => s.SyncDriverID == deprovSettings.SyncDriverID)
                .FirstOrDefaultAsync();
            if (syncDeprovision.DomainSourceType == DomainSourceOption.OfficeGraph)
                driver.DomainSourceID = syncDeprovision.OfficeAppID;
            else
                driver.DomainSourceID = syncDeprovision.ADDomainID;
            _context.Entry(driver).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return RedirectToAction("index", "sync");
        }
        public async Task<IActionResult> DeprvSetting(int id)
        {
            //1- load sync driver
            var driver = await _context.SyncDrivers.Include(s => s.SyncDataSource)
                .Where(s => s.SyncDriverID == id).FirstOrDefaultAsync();
            await LoadDataSourceData(driver);
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> DeprvSetting(int id, DeprovisionSettingViewModel syncSetting)
        {
            //Load driver
            var driver = await _context.SyncDrivers.FindAsync(id);
            driver.TableName = syncSetting.TableName;
            driver.RunAt = syncSetting.RunAt;
            driver.PKName = syncSetting.EmployeeID;
            driver.Scheduling = syncSetting.Scheduling;
            _context.Entry(driver).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return View();
        }

        public async Task<IActionResult> ColumnList(int id, string dsName)
        {
            var driver = await _context.SyncDrivers
                .Include(s => s.SyncDataSource)
                .Where(s => s.SyncDriverID == id).FirstOrDefaultAsync();
            using (var connection = await DbFactory.CreateConnectionAsync(driver.SyncDataSource.DbType, driver.SyncDataSource.MapConnection()))
            {
                using (var command = connection.CreateCommand())
                {
                    command.CommandText = DbFactory.CreateSchemaView(driver.SyncDataSource.DbType).SchemaColumnView;
                    //Get Parameter provider 
                    var dbParameter = DbFactory.CreateDbParameter(driver.SyncDataSource.DbType);
                    var parm = command.CreateParameter();
                    parm.ParameterName = dbParameter.TableName;
                    parm.Value = dsName;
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

                    return Json(columnList.Select(c => new { Column = c.ColumnName }).ToList());

                }
            }
        }
        #endregion
        #region API
        [HttpPost]
        public async Task<IActionResult> Columns(int id, string viewName)
        {
            //Load DataSource
            var dataSource = await _context.SyncDrivers
                 .Where(s => s.SyncDriverID == id)
                 .Include(s => s.SyncDataSource)
                 .Select(s => s.SyncDataSource).FirstOrDefaultAsync();
            var columnList = await GetViewColumns(dataSource, viewName);
            return Json(columnList.Select(c => new { c.ColumnName }));
        }
        [HttpPost]
        public async Task<IActionResult> DeprovColumns(int id, string viewName)
        {
            //Load DataSource
            var dataSource = await _context.SyncDataSources
                .Where(s => s.SyncDataSourceID == id)
                 .FirstOrDefaultAsync();
            var columnList = await GetViewColumns(dataSource, viewName);
            return Json(columnList.Select(c => new { c.ColumnName }));
        }
        public async Task<List<DataSourceTable>> Tables(int id)
        {
            //get data source
            var dataSource = await _context.SyncDataSources.Where(s => s.SyncDataSourceID == id)
                .FirstOrDefaultAsync();
            var tableList = await GeTableList(dataSource);
            return tableList;
        }
        #endregion
    }
}