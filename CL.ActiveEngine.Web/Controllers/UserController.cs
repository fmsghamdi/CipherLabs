using CL.ActiveEngine.Core.Data;
using CL.ActiveEngine.Core.Extensions;
using CL.ActiveEngine.Core.Models;
using CL.ActiveEngine.Core.ViewModel;
using CL.ActiveEngine.Web.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.DirectoryServices;
using System.DirectoryServices.AccountManagement;
using System.DirectoryServices.ActiveDirectory;
using System.Threading.Tasks;

// For more information on enabling MVC for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace CL.ActiveEngine.Web.Controllers
{
    public class UserController : Controller
    {
        private readonly ActiveContext _context;
        public UserController(ActiveContext context)
        {
            _context = context;
        }
        // GET: /<controller>/
        public IActionResult Index()
        {
            return View();
        }
        /// <summary>
        /// Change User Name Password
        /// </summary>
        /// <returns></returns>
        public IActionResult ChangePassword(string userName)
        {
            if (!string.IsNullOrEmpty(userName))
            {
                var user = SetUserInfo(userName);
                if (user is null) //Returrn error view if user not found
                    return RedirectToAction("notfound");
                return View("ADUserInformation", user);
            }
            else
                return View();
        }
        [HttpPost]
        public IActionResult ChangePassword(ADUser user, string userName)
        {
            try
            {
                var context = new PrincipalContext(ContextType.Domain);
                var adUser = UserPrincipal.FindByIdentity(context, IdentityType.SamAccountName, userName);
                adUser.SetPassword(user.NewPassword);

                adUser.Save();
            }
            catch (System.Exception)
            {

                return RedirectToAction("Error");
            }

            return RedirectToAction("Success");
        }
        public IActionResult UserLock()
        {
            return View();
        }
        public new IActionResult NotFound()
        {
            return View();
        }
        public IActionResult Success()
        {
            return View();
        }
        public IActionResult Error()
        {
            return View();
        }
        #region Wizard
        //1-First Page
        public async Task<IActionResult> Automate()
        {
            //Load All automation settings
            var syncList = await _context.SyncDrivers.ToListAsync();
            return View(syncList);
        }
        //X-Resume The automation Wizard
        public async Task<IActionResult> Resume(int id)
        {
            ////Load the mapping view
            var syncData = await _context.SyncDrivers.FindAsync(id);

            //Retrive connection
            if (syncData.DbType == DbType.SQLServer) //Load Setting from Sql
            {
                return await GetSqlServerSetting(syncData);
            }
            if (syncData.DbType == DbType.Oracle)
            {
                return await GetOracleSetting(syncData);
            }
            //Check if Mapping exist so load to final step
            return PartialView("_MappingData");
        }
        public async Task<IActionResult> Mapping(int id)
        {
            ////Load the mapping view
            var syncData = await _context.SyncDrivers.FindAsync(id);

            //Retrive connection
            if (syncData.DbType == DbType.SQLServer) //Load Setting from Sql
            {
                return await GetSqlServerSetting(syncData);
            }
            if (syncData.DbType == DbType.Oracle)
            {
                return await GetOracleSetting(syncData);
            }
            //Check if Mapping exist so load to final step
            return PartialView("_MappingData");
        }

        public async Task<IActionResult> Settings(int id)
        {
            ////Load the mapping view
            var syncData = await _context.SyncDrivers.FindAsync(id);

            //Retrive connection
            if (syncData.DbType == DbType.SQLServer) //Load Setting from Sql
            {
                await SetupSyncSetting(syncData);
                return PartialView("_SyncSettings");
            }
            if (syncData.DbType == DbType.Oracle)
            {
                await SetupSyncSetting(syncData);
                return PartialView("_SyncSettings");
            }
            //Check if Mapping exist so load to final step
            return PartialView("_SyncSettings");
        }
        private async Task<IActionResult> GetOracleSetting(SyncDriver syncData)
        {
            var oracleSetting = syncData.MapConnection();
            var connection = await DbFactory.CreateConnectionAsync(DbType.Oracle, oracleSetting);
            var command = connection.CreateCommand();
            command.CommandText = DbFactory.CreateSchemaView(DbType.Oracle).SchemaTableView;
            var ownerParm = command.CreateParameter();
            ownerParm.ParameterName = DbFactory.CreateDbParameter(DbType.Oracle).OwnerName;
            ownerParm.Value = syncData.UserName.ToUpper();
            command.Parameters.Add(ownerParm);
            var reader = await command.ExecuteReaderAsync();
            List<DbTable> tableList = new List<DbTable>();
            while (reader.Read())
            {
                tableList.Add(new DbTable { TableName = reader["TABLE_NAME"]?.ToString() });
            }
            ViewBag.TableList = new SelectList(tableList, "TableName", "TableName");
            ViewBag.SyncID = syncData.SyncDriverID;
            return PartialView("_MappingData");
        }

        private async Task<IActionResult> GetSqlServerSetting(SyncDriver syncData)
        {
            var sqlSetting = syncData.MapConnection();
            var connection = await DbFactory.CreateConnectionAsync(DbType.SQLServer, sqlSetting);
            var command = connection.CreateCommand();
            command.CommandText = DbFactory.CreateSchemaView(DbType.SQLServer).SchemaTableView;
            var reader = await command.ExecuteReaderAsync();
            List<DbTable> tableList = new List<DbTable>();
            while (reader.Read())
            {
                tableList.Add(new DbTable { TableName = reader["TABLE_NAME"]?.ToString() });
            }
            ViewBag.TableList = new SelectList(tableList, "TableName", "TableName");
            ViewBag.SyncID = syncData.SyncDriverID;
            return PartialView("_MappingData");
        }

        /// <summary>
        /// 3- Mapping the attribute between Db and Active Directory
        /// </summary>
        /// <param name="id">Sync ID</param>
        /// <param name="mappingList">Mapping List</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> SaveMapping(int id, string t, string output)
        {
            var mappingList = JsonConvert.DeserializeObject<List<ActiveDirectoryMapping>>(output);


            foreach (var map in mappingList)
            {

                ColumnAttributeMapping col = new ColumnAttributeMapping();
                col.AttributeName = map.AdAttribute;
                col.ColumnName = map.ColumnValue;
                col.Prefix = map.Prefix ?? null;
                col.PostFix = map.PostFix ?? null;
                col.DynamicType = map.Dynamic;
                col.SyncDriverID = id;
                _context.ColumnAttributeMappings.Add(col);

            }

            //Load SyncDriver
            var syncData = await _context.SyncDrivers.FindAsync(id);
            //Set Table Name
            syncData.TableName = t;

            _context.Entry(syncData).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            //Load Table and columns
            await SetupSyncSetting(syncData);
            return PartialView("_SyncSettings");
        }

        private async Task SetupSyncSetting(SyncDriver syncData)
        {
            var connection = await DbFactory.CreateConnectionAsync(syncData.DbType, syncData.MapConnection());
            var command = connection.CreateCommand();
            command.CommandText = DbFactory.CreateSchemaView(syncData.DbType).SchemaColumnDateTimeView;

            var parameter = command.CreateParameter();
            parameter.ParameterName = DbFactory.CreateDbParameter(syncData.DbType).TableName;
            parameter.Value = syncData.TableName;
            command.Parameters.Add(parameter);
            var reader = await command.ExecuteReaderAsync();
            //Read DateTime forTable
            List<DbDateTime> dateTimeList = new List<DbDateTime>();
            while (reader.Read())
            {
                dateTimeList.Add(new DbDateTime { DateTimeName = reader["COLUMN_NAME"].ToString() });
            }
            //Close Reader
            reader.Close();
            ViewBag.DateTimeList = new SelectList(dateTimeList, "DateTimeName", "DateTimeName");

            //Get Primary Key List
            command.CommandText = DbFactory.CreateSchemaView(syncData.DbType).SchemaPKColumnView;

            reader = await command.ExecuteReaderAsync();
            List<DbPirmaryKeyColumn> pkList = new List<DbPirmaryKeyColumn>();
            while (reader.Read())
            {
                pkList.Add(new DbPirmaryKeyColumn { ColumnName = reader["COLUMN_NAME"].ToString() });
            }
            reader.Close();
            ViewBag.PkList = new SelectList(pkList, "ColumnName", "ColumnName");
            //Set Pirmary Key Bag
            var ouList = GetActiveDirectoryOu();
            ViewBag.OUList = new SelectList(ouList, "OUName", "OUName");
            //Set SyncId Bag
            ViewBag.SyncID = syncData.SyncDriverID;

            //Passwrd Pattern Bag   
            command = connection.CreateCommand();
            command.CommandText = DbFactory.CreateSchemaView(syncData.DbType).SchemaOnlyNumberView;
            parameter = command.CreateParameter();
            parameter.ParameterName = DbFactory.CreateDbParameter(syncData.DbType).TableName;
            parameter.Value = syncData.TableName;
            command.Parameters.Add(parameter);
            reader = await command.ExecuteReaderAsync();
            List<DbPasswordColumn> columnList = new List<DbPasswordColumn>();
            while (reader.Read())
            {
                columnList.Add(new DbPasswordColumn
                {
                    ColumnName = reader["COLUMN_NAME"].ToString()
                });
            }
            ViewBag.PatternList = new SelectList(columnList, "ColumnName", "ColumnName");
        }

        //4-Save Settings
        [HttpPost]
        public async Task<IActionResult> SaveSetting(int id, SyncSettingViewModel setting)
        {
            //Load Sync Driver for setting
            var driver = await _context.SyncDrivers.FindAsync(id);
            driver.OUName = setting.OUName;
            driver.RunAt = setting.RunAt;
            driver.Scheduling = setting.Scheduling;
            driver.PKName = setting.PKName;
            driver.OrderByName = setting.OrderByName;
            driver.UpdateChekerName = setting.UpdateChecker;
            driver.PasswordType = setting.PasswordType;
            driver.PasswordSuffix = setting.PasswordSuffix;
            driver.PasswordSuffixValue = setting.PasswordSuffixValue;
            driver.PasswordFixedValue = setting.PasswordFixedValue;
            driver.SyncStatus = SyncStatus.Configured;
            //Save Changes
            _context.Entry(driver).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return RedirectToAction("Automate");
        }
        //[HttpPost]
        //public IActionResult Mapping(int? id)
        //{
        //    var tableList = GetTableFromDb(null);
        //    ViewBag.TableList = new SelectList(tableList, "TableName", "TableName");
        //    return View();
        //}
        //public IActionResult Mapping()
        //{
        //    return View();
        //}
        public IActionResult PasswordOptions()
        {
            return View();
        }
        public async Task<IActionResult> GetColumns(int id, string t)
        {
            //Load Table Columns
            //ViewBag.ColumnList = GetTableCoulumn(t);
            var syncDriver = await _context.SyncDrivers.FindAsync(id);
            var connection = await DbFactory.CreateConnectionAsync(syncDriver.DbType, syncDriver.MapConnection());
            var command = connection.CreateCommand();
            command.CommandText = DbFactory.CreateSchemaView(syncDriver.DbType).SchemaColumnView;
            //Get Parameter provider 
            var dbParameter = DbFactory.CreateDbParameter(syncDriver.DbType);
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
            return PartialView();
        }
        #endregion
        #region  WizardAjax
        /// <summary>
        /// 1 - Get data source
        /// </summary>
        /// <returns></returns>
        public IActionResult GetDataSource()
        {
            var dataSourceList = DataSourceFactory.GetDataSourceList();
            ViewBag.DataSource = new SelectList(dataSourceList, "DataSourceID", "DataSourceName");
            return PartialView("_DataSource");
        }
        /// <summary>
        /// 2- Save Data Source
        /// </summary>
        /// <param name="driver"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> SaveDataSource(SyncDriverViewModel driverViewModel)
        {
            SyncDriver driver = driverViewModel.MapFromViewModel();
            _context.SyncDrivers.Add(driver);
            await _context.SaveChangesAsync();
            ////Return the get coloumn
            //var dbSetting = new DbSetting
            //{
            //    ServerName = driver.ServerName,
            //    DataBaseName = driver.DatabaseName
            //};
            //var tableList = GetTableFromDb(dbSetting);
            var connection = await DbFactory.CreateConnectionAsync(driver.DbType, driver.MapConnection());
            var command = connection.CreateCommand();
            command.CommandText = DbFactory.CreateSchemaView(driver.DbType).SchemaTableView;
            if (driverViewModel.DbType == DbType.Oracle)
            {
                var ownerName = DbFactory.CreateDbParameter(driverViewModel.DbType).OwnerName;
                var ownerParm = command.CreateParameter();
                ownerParm.ParameterName = DbFactory.CreateDbParameter(DbType.Oracle).OwnerName;
                ownerParm.Value = driverViewModel.OracleUserName.ToUpper();
                command.Parameters.Add(ownerParm);
            }
            var reader = await command.ExecuteReaderAsync();
            List<DbTable> tableList = new List<DbTable>();
            while (reader.Read())
            {
                tableList.Add(new DbTable { TableName = reader["TABLE_NAME"]?.ToString() });
            }
            ViewBag.TableList = new SelectList(tableList, "TableName", "TableName");
            //Set SyncID for save
            ViewBag.SyncID = driver.SyncDriverID;


            return PartialView("_MappingData");
        }
        #endregion
        #region Methods
        private ADUser SetUserInfo(string userName)
        {
            var context = new PrincipalContext(ContextType.Domain);
            var user = UserPrincipal.FindByIdentity(context, IdentityType.SamAccountName, userName);
            if (user is null)
                return null;

            return new ADUser
            {
                FullName = user.DisplayName,
                DistinguishedName = user.DistinguishedName,
                LastLogon = user.LastLogon,
                LastBadPasswordAttempt = user.LastBadPasswordAttempt,
                EmailAddress = user.EmailAddress,
            };
        }
        private IEnumerable<DbTable> GetTableFromDb(DbSetting setting)
        {
            var connectionString = $"Server={setting.ServerName};Database={setting.DataBaseName};Trusted_Connection=True;MultipleActiveResultSets=true";
            SqlConnection connection = new SqlConnection(connectionString);
            connection.Open();
            SqlCommand command = new SqlCommand("select * from INFORMATION_SCHEMA.TABLES", connection);
            var reader = command.ExecuteReader();
            List<DbTable> tableList = new List<DbTable>();
            while (reader.Read())
            {
                tableList.Add(new DbTable { TableName = reader["TABLE_NAME"]?.ToString() });
            }
            return tableList;
        }

        private static List<DbColumn> GetTableCoulumn(string tableName)
        {
            SqlConnection connection = new SqlConnection("Server=.;Database=UQU;Trusted_Connection=True;MultipleActiveResultSets=true");
            connection.Open();
            SqlCommand command = new SqlCommand($"select * from INFORMATION_SCHEMA.COLUMNS where Table_Name=N'{tableName}'", connection);
            var reader = command.ExecuteReader();
            List<DbColumn> columnList = new List<DbColumn>();
            while (reader.Read())
            {
                columnList.Add(new DbColumn
                {
                    TableName = reader["TABLE_NAME"].ToString(),
                    ColumnName = reader["COLUMN_NAME"].ToString()
                });
            }

            return columnList;
        }
        private static List<DbPasswordColumn> GetPasswordPattern(string tableName)
        {
            SqlConnection connection = new SqlConnection("Server=.;Database=UQU;Trusted_Connection=True;MultipleActiveResultSets=true");
            connection.Open();
            SqlCommand command = new SqlCommand($"select COLUMN_NAME from INFORMATION_SCHEMA.COLUMNS where TABLE_NAME=N'{tableName}' and( DATA_TYPE='float' or DATA_TYPE='int')", connection);
            var reader = command.ExecuteReader();
            List<DbPasswordColumn> columnList = new List<DbPasswordColumn>();
            while (reader.Read())
            {
                columnList.Add(new DbPasswordColumn
                {
                    ColumnName = reader["COLUMN_NAME"].ToString()
                });
            }
            return columnList;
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
        //Retrive all AD OU
        public List<ADOrganizationUnit> GetActiveDirectoryOu()
        {



            DirectoryEntry rootDSE = new DirectoryEntry("LDAP://RootDSE");

            string defaultContext = rootDSE.Properties["defaultNamingContext"][0].ToString();
            List<ADOrganizationUnit> orgUnits = new List<ADOrganizationUnit>();

            DirectoryEntry startingPoint = new DirectoryEntry($"LDAP://{defaultContext}");

            DirectorySearcher searcher = new DirectorySearcher(startingPoint);
            searcher.Filter = "(objectCategory=organizationalUnit)";

            foreach (SearchResult res in searcher.FindAll())
            {
                orgUnits.Add(new ADOrganizationUnit { OUName = res.Path });
            }
            return orgUnits;
        }
        #endregion
    }
}
