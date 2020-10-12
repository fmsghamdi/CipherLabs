using CL.ActiveEngine.Core.Connectors;
using CL.ActiveEngine.Core.Data;
using CL.ActiveEngine.Core.Extensions;
using CL.ActiveEngine.Core.Models;
using CL.ActiveEngine.Core.Models.Find;
using CL.ActiveEngine.Web.Models;
using CL.ActiveEngine.Workflow.ADSync.Extensions;
using CL.ActiveEngine.Workflow.ADSync.Services.OfficeApp;
using CL.Entity.SyncAD;
using CL.Entity.SyncAD.Hooks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.DirectoryServices;
using System.DirectoryServices.AccountManagement;
using System.DirectoryServices.ActiveDirectory;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace CL.ActiveEngine.Web.Controllers
{
    public class FindController : Controller
    {
        private readonly ActiveContext _context;
        private readonly IApiReaderService _apiReader;
        string[] _scopes = new string[] { "Directory.ReadWrite.All", "User.ReadWrite.All" };
        public FindController(ActiveContext context, IApiReaderService apiReader)
        {
            _context = context;
            _apiReader = apiReader;
        }
        public async Task<IActionResult> Index()
        {
            await SetDriverBagAsync();

            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Index(FindQuery query)
        {
            if (query.SyncName == 0 || string.IsNullOrEmpty(query.ItemName) || string.IsNullOrEmpty(query.KeyWord))
                return View();
            //Get Table Name
            var syncDriver = _context.SyncDrivers
                .Include(s => s.SyncDataSource)
                .Where(s => s.SyncDriverID == query.SyncName)
                .Select(s => new
                {
                    s.SyncDataSource.DbType,
                    s.SyncDataSource.BaseAddress,
                    s.OrderByName,
                    s.UpdateChekerName,
                    s.PKName,
                    s.TableName,
                    s.SyncDataSource,
                    s.SyncDriverID
                }).FirstOrDefault();

            List<ItemData> data = new List<ItemData>();
            //Check DataType of DataSource
            if (syncDriver.DbType == DbType.API)
            {
                var result = await _apiReader.Query(syncDriver.BaseAddress, syncDriver.TableName,
                    query.ItemName, query.KeyWord);
                data = result.MapFindColumns(syncDriver.SyncDriverID, query.ItemName,
                    syncDriver.OrderByName, syncDriver.UpdateChekerName);
            }
            else
            {
                //1- Define Connection
                using (var connection = await DbFactory.CreateConnectionAsync(syncDriver.SyncDataSource.DbType, syncDriver.SyncDataSource.MapConnection()))
                {
                    //2- Define Command
                    using (var command = connection.CreateCommand())
                    {
                        //3- Define View
                        var findView = DbFactory.CreateSchemaView(syncDriver.SyncDataSource.DbType).FindItemByLikeView;
                        command.CommandText = string.Format(findView, syncDriver.PKName, syncDriver.OrderByName, syncDriver.UpdateChekerName, syncDriver.TableName, query.ItemName, query.KeyWord.Trim());
                        //command.CommandText = "select top 20 EMPLOYEE_ID,ENTRY_DATE,UPDATE_DATE from Staff_View where EMPLOYEE_ID  =4340643";

                        //Get Parameter provider                                      
                        //command.Parameters.Add(parm);
                        var reader = await command.ExecuteReaderAsync();
                        while (reader.Read())
                        {
                            // string pkName = reader[syncDriver.PKName].ToString();
                            data.Add(new ItemData
                            {
                                ItemName = syncDriver.PKName,
                                ItemValue = reader[syncDriver.PKName].ToString(),
                                CreatedAt = reader[syncDriver.OrderByName] as DateTime?,
                                UpdatedAt = reader[syncDriver.UpdateChekerName] as DateTime?,
                                SyncDriverID = query.SyncName


                            });
                        }
                    }
                }
            }
            ViewBag.FindResult = query;
            var columnList = await GetDataSourceColumns(query.SyncName);
            ViewBag.ColumnList = new SelectList(columnList, "ColumnName", "ColumnName");
            await SetDriverBagAsync();
            return View(data);
        }
        public async Task<IActionResult> Details(string id, int sync)
        {
            //Load PK from driver
            var syncDriver = await _context.SyncDrivers
                .Include(s => s.SyncDataSource)
               .Where(s => s.SyncDriverID == sync)
                //.Select(s => new { s.OrderByName, s.UpdateChekerName, s.SyncDataSource, s.PKName, s.TableName })
                .FirstOrDefaultAsync();

            //get ad name
            var syncColumns = await _context.ColumnAttributeMappings
                .Where(s => s.SyncDriverID == sync)
                .ToListAsync();
            var noDuplicatColumns = new List<string>();
            //Add main columns
            noDuplicatColumns.AddRange(syncColumns.Select(c => c.ColumnName));
            noDuplicatColumns.Add(syncDriver.OrderByName);
            noDuplicatColumns.Add(syncDriver.PKName);
            noDuplicatColumns.Add(syncDriver.UpdateChekerName);
            var columnlist = string.Join(",", noDuplicatColumns.GroupBy(c => c).Select(c => c.First()).ToList());

            //Declare BasicItem
            BasicData basicData = new BasicData();
            bool itemValid = true;
            if (syncDriver.SyncDataSource.DbType == DbType.API)
            {
                var result = await _apiReader.ItemDetail(syncDriver.SyncDataSource.BaseAddress,
                      syncDriver.TableName, syncDriver.PKName, id);
                result.MapItemColumns(basicData, syncColumns, syncDriver);
            }
            else
            {
                //Open Connection and get employeeID based on pk
                using (var connection = await DbFactory.CreateConnectionAsync(syncDriver.SyncDataSource.DbType, syncDriver.SyncDataSource.MapConnection()))
                {
                    using (var command = connection.CreateCommand())
                    {
                        var findDetailView = DbFactory.CreateSchemaView(syncDriver.SyncDataSource.DbType).FindItemByPkView;
                        command.CommandText = string.Format(findDetailView, columnlist, syncDriver.TableName, syncDriver.PKName);
                        //Get Parameter provider 
                        var dbParameter = DbFactory.CreateDbParameter(syncDriver.SyncDataSource.DbType).Pk;
                        var parm = command.CreateParameter();
                        parm.ParameterName = dbParameter;
                        parm.Value = id;
                        command.Parameters.Add(parm);
                        var reader = await command.ExecuteReaderAsync();



                        while (reader.Read())
                        {
                            //Set default value for item valid
                            itemValid = true;

                            basicData.Items = new List<DbMapperAD>();

                            //Added Entry Date
                            DbMapperAD map = new DbMapperAD();
                            map.ColumnName = syncDriver.OrderByName;
                            map.ColumnValue = reader[syncDriver.OrderByName];

                            basicData.Items.Add(map);
                            //Added update date
                            map = new DbMapperAD();
                            map.ColumnName = syncDriver.UpdateChekerName;
                            map.ColumnValue = reader[syncDriver.UpdateChekerName];
                            basicData.Items.Add(map);

                            foreach (var column in syncColumns)
                            {
                                map = new DbMapperAD();
                                StringBuilder columnBuilder = new StringBuilder();
                                var cols = column.ColumnName.Split(',');
                                map.ColumnName = column.ColumnName;
                                int colIndex = 1;
                                foreach (var ccol in cols)
                                {
                                    //Check if item is valid or Noe
                                    if (column.MinLength.HasValue)
                                    {
                                        var itemValue = reader[ccol] as string; //Get the value
                                                                                //Then check if value null or not
                                        if (!string.IsNullOrEmpty(itemValue) && itemValue.Length < column.MinLength)
                                        {
                                            itemValid = false;
                                            map.IsValid = itemValid;
                                        }
                                    }

                                    if (column.DynamicType == true) //Mean value from db
                                    {
                                        columnBuilder.Append(reader[ccol]);
                                        //Append the values of each col in seprate
                                        if (cols.Count() > 1)
                                            map.AddItem(ccol, reader[ccol]);
                                        if (colIndex < cols.Count())
                                            columnBuilder.Append(" ");
                                        colIndex++;
                                    }
                                    else //static Value
                                    {
                                        columnBuilder.Append(ccol);
                                    }
                                }
                                map.ColumnValue = columnBuilder.ToString();
                                map.AttributeName = column.AttributeName.ToLower();
                                map.ItemName = column.ItemName;
                                map.MinLengthe = column.MinLength;
                                basicData.Items.Add(map);
                            }
                        }
                        //Close the reader
                        reader.Close();

                    }
                }
            }

            //Set ItemID (PK)
            basicData.ItemID = id;
            //Set tableName
            basicData.SyncID = sync;
            //Set View Bag
            ViewBag.ItemValid = itemValid;
            //Get employee ID

            if (syncDriver.DomainSourceType == Core.Models.Synchronize.DomainSourceOption.OfficeGraph)
            {
                var userPrinciplName = "userprincipalname";
                var emailID = basicData.Items.Where(item => item.AttributeName == userPrinciplName).Select(item => item.ColumnValue).FirstOrDefault();
                //Load office data
                var officeApp = _context.OfficeGraphs.Where(app => app.OfficeGraphID == syncDriver.DomainSourceID).FirstOrDefault();
                var graphBuilder = new DaemonGraphBuilder();
                var graph = graphBuilder
                    .SetAppId(officeApp.ClientID)
                    .SetClientSecret(officeApp.ClientSecret)
                    .SetTenantId(officeApp.TenantID)
                    .SetAppScopes(_scopes)
                    .Build();
                var userFilter = await graph.Users.Request()
                    .Filter($"{userPrinciplName} eq '{emailID}'")
                    .GetAsync();
                if (userFilter.Count > 0)
                {
                    var user = userFilter[0];
                    var props = user.GetType()
                                .GetProperties(BindingFlags.Public | BindingFlags.Instance)
                                .Select(prop => new
                                {
                                    prop.Name,
                                    Value = prop.GetValue(user)
                                }).ToList();
                    //loop and get value
                    foreach (var item in basicData.Items)
                    {
                        if (item.AttributeName != null)
                        {
                            var prop = props
                                .Where(p => p.Name.ToLower() == item.AttributeName.ToLower())
                                .FirstOrDefault();
                            item.AttributeValue = prop.Value;
                        }

                    }
                    ViewBag.ExistAD = true;
                    basicData.Items = basicData.Items.Where(item => item.ColumnName != syncDriver.OrderByName && item.ColumnName != syncDriver.UpdateChekerName).ToList();
                }
                else
                    ViewBag.ExistAD = false;
            }
            else
            {
                var employeeID = basicData.Items.Where(i => i.AttributeName == "employeeID")
               .Select(i => i.ColumnValue).FirstOrDefault();
                //Get domain settings
                var domain = await _context.DomainSettings.FirstOrDefaultAsync();
                using (PrincipalContext context = new PrincipalContext(ContextType.Domain, domain.DomainName,
                    domain.DelegationAccountName, domain.DelegationPassword))
                {
                    using (UserPrincipal user = new UserPrincipal(context))
                    {
                        // Create a PrincipalSearcher object to perform the search.
                        using (PrincipalSearcher ps = new PrincipalSearcher())
                        {
                            //// Tell the PrincipalSearcher what to search for.

                            user.EmployeeId = employeeID;
                            ps.QueryFilter = user;
                            //// Run the query. The query locates users 
                            //// that match the supplied user principal object. 
                            ///
                            var adUser = ps.FindOne();
                            if (adUser != null)
                            {
                                ViewBag.ExistAD = true;
                                var userObject = adUser.GetUnderlyingObject() as DirectoryEntry;
                                foreach (var item in basicData.Items)
                                {
                                    if (item.ColumnName == syncDriver.OrderByName)
                                    {
                                        item.AttributeName = "whenCreated";
                                        item.AttributeValue = userObject.Properties[item.AttributeName]?.Value;
                                    }
                                    else if (item.ColumnName == syncDriver.UpdateChekerName)
                                    {
                                        item.AttributeName = "whenChanged";
                                        item.AttributeValue = userObject.Properties[item.AttributeName]?.Value;
                                    }
                                    else
                                        item.AttributeValue = userObject.Properties[item.AttributeName]?.Value;
                                }
                            }
                            else
                            {
                                //Set view bag to indicate the ad user is null or not
                                ViewBag.ExistAD = false;
                            }
                        }
                    }
                }
            }
            //Load All Logs Bags
            ViewBag.Logs = await _context.SyncLogs.Where(s => s.ItemID == id)
                .OrderByDescending(s => s.CreateAt)
                .Take(20).ToListAsync();
            return PartialView("_ItemSearch", basicData);
        }
        private async Task SetDriverBagAsync()
        {
            var drivers = await _context.SyncDrivers.Select(s => new { s.SyncDriverID, s.SyncName }).ToListAsync();
            ViewBag.SyncList = new SelectList(drivers, "SyncDriverID", "SyncName");
        }

        public async Task<IActionResult> MetaData(int id)
        {
            var columnList = await GetDataSourceColumns(id);
            return Json(columnList.Select(c => new { objName = c.ColumnName }));
        }

        private async Task<List<DbColumn>> GetDataSourceColumns(int id)
        {
            var syncDriver = await _context.SyncDrivers.Include(s => s.SyncDataSource)
                 .Where(s => s.SyncDriverID == id).FirstOrDefaultAsync();
            var dataSource = syncDriver.SyncDataSource;
            List<DbColumn> columnList = new List<DbColumn>();
            if (dataSource.DbType == DbType.API)
            {
                var result = await _apiReader.FindItem(dataSource.BaseAddress, syncDriver.TableName);
                columnList = result.Select(s => new DbColumn
                {
                    ColumnName = s,
                    TableName = syncDriver.TableName
                }
                ).ToList();
                return columnList;
            }
            using (var connection = await DbFactory.CreateConnectionAsync(syncDriver.SyncDataSource.DbType, syncDriver.SyncDataSource.MapConnection()))
            {
                using (var command = connection.CreateCommand())
                {
                    command.CommandText = DbFactory.CreateSchemaView(syncDriver.SyncDataSource.DbType).SchemaColumnNoDateView;
                    //Get Parameter provider 
                    var dbParameter = DbFactory.CreateDbParameter(syncDriver.SyncDataSource.DbType);
                    var parm = command.CreateParameter();
                    parm.ParameterName = dbParameter.TableName;
                    parm.Value = syncDriver.TableName;
                    command.Parameters.Add(parm);
                    var reader = await command.ExecuteReaderAsync();

                    while (reader.Read())
                    {
                        columnList.Add(new DbColumn
                        {
                            ColumnName = reader["COLUMN_NAME"].ToString()
                        });
                    }
                    columnList = columnList.OrderBy(c => c.ColumnName).ToList();
                    return columnList;

                }
            }
        }

    }
}