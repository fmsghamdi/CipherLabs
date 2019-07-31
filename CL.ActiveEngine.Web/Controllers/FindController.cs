using System;
using System.Collections.Generic;
using System.DirectoryServices;
using System.DirectoryServices.AccountManagement;
using System.DirectoryServices.ActiveDirectory;
using System.Linq;
using System.Threading.Tasks;
using CL.ActiveEngine.Core.Data;
using CL.ActiveEngine.Core.Extensions;
using CL.ActiveEngine.Core.Models;
using CL.ActiveEngine.Core.Models.Find;
using CL.ActiveEngine.Web.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace CL.ActiveEngine.Web.Controllers
{
    public class FindController : Controller
    {
        private readonly ActiveContext _context;
        public FindController(ActiveContext context)
        {
            _context = context;
        }
        public async Task<IActionResult> Index()
        {
            await SetDriverBagAsync();
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Index(int syncList, string dataSource, string keyword)
        {
            //Get Table Name
            var syncDriver = _context.SyncDrivers.Include(s => s.SyncDataSource)
                .Where(s => s.SyncDriverID == syncList)
                .Select(s => new {s.OrderByName,s.UpdateChekerName, s.PKName, s.TableName, s.SyncDataSource })
                .FirstOrDefault();
            List<ItemData> data = new List<ItemData>();
            using (var connection = await DbFactory.CreateConnectionAsync(syncDriver.SyncDataSource.DbType, syncDriver.SyncDataSource.MapConnection()))
            {
                using (var command = connection.CreateCommand())
                {
                    command.CommandText = $"select {syncDriver.PKName},{syncDriver.OrderByName},{syncDriver.UpdateChekerName} from {syncDriver.TableName} where {dataSource} like '%{keyword}%'";
                    //Get Parameter provider                                      
                    //command.Parameters.Add(parm);
                    var reader = await command.ExecuteReaderAsync();
                    List<DbColumn> columnList = new List<DbColumn>();
                  
                    while (reader.Read())
                    {
                       // string pkName = reader[syncDriver.PKName].ToString();
                        data.Add(new ItemData{
                           ItemName =syncDriver.PKName,
                           ItemValue= reader[syncDriver.PKName].ToString(),
                           CreatedAt=reader[syncDriver.OrderByName] as DateTime?,
                           UpdatedAt=reader[syncDriver.UpdateChekerName] as DateTime?,
                           SyncDriverID=syncList

                             
                        });
                    }
                }
            }
            return View(data);
        }
        public async Task<IActionResult> Details(string id, int sync)
        {
            //Load PK from driver
            var syncDriver = _context.SyncDrivers.Include(s => s.SyncDataSource)
               .Where(s => s.SyncDriverID == sync)
                .Select(s => new { s.SyncDataSource, s.PKName, s.TableName })

                .FirstOrDefault();
            //get ad name
            var dbColumn = _context.ColumnAttributeMappings.Where(s => s.SyncDriverID == sync)
                .ToList();
            var dbEmployeeID = dbColumn.Where(c => c.AttributeName == "employeeID").Select(s => s.ColumnName).FirstOrDefault();
            //Open Connection and get employeeID based on pk
            using (var connection = await DbFactory.CreateConnectionAsync(syncDriver.SyncDataSource.DbType, syncDriver.SyncDataSource.MapConnection()))
            {
                using (var command = connection.CreateCommand())
                {
#warning need to change
                    command.CommandText = $"select {dbEmployeeID} from {syncDriver.TableName} where {syncDriver.PKName}=:itemID";
                    //Get Parameter provider 
                    var dbParameter = DbFactory.CreateDbParameter(syncDriver.SyncDataSource.DbType);
                    var parm = command.CreateParameter();
                    parm.ParameterName = ":itemID";
                    parm.Value = id;
                    command.Parameters.Add(parm);
                    var reader = await command.ExecuteReaderAsync();
                    List<DbColumn> columnList = new List<DbColumn>();
                    string employeeID=string.Empty;
                    while (reader.Read())
                    {
                        employeeID = reader[dbEmployeeID].ToString();

                    }
                    Dictionary<string, dynamic> userAdData = new Dictionary<string, dynamic>();

                    using (PrincipalContext context = new PrincipalContext(ContextType.Domain, Domain.GetCurrentDomain().Name, "activeeng", "AC.369"))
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
                                var userObject = adUser.GetUnderlyingObject() as DirectoryEntry;
                                foreach(var column in dbColumn)
                                {
                                    userAdData.Add(column.AttributeName, userObject.Properties[column.AttributeName]?.Value);
                                }
                                return PartialView("_ItemSearch",userAdData); 
                            }
                        }
                    }

                }
            }
           
        }
        private async Task SetDriverBagAsync()
        {
            var drivers = await _context.SyncDrivers.Select(s => new { s.SyncDriverID, s.SyncName }).ToListAsync();
            ViewBag.SyncList = new SelectList(drivers, "SyncDriverID", "SyncName");
        }

        public async Task<IActionResult> MetaData(int id)
        {

            var syncDriver = await _context.SyncDrivers.Include(s => s.SyncDataSource)
                 .Where(s => s.SyncDriverID == id).FirstOrDefaultAsync();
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
                    List<DbColumn> columnList = new List<DbColumn>();
                    while (reader.Read())
                    {
                        columnList.Add(new DbColumn
                        {
                            ColumnName = reader["COLUMN_NAME"].ToString()
                        });
                    }

                    return Json(columnList.Select(c => new { objName = c.ColumnName }));

                }
            }
        }
    }
}