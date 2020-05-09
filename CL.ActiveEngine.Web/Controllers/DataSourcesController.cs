using CL.ActiveEngine.Core.Connectors;
using CL.ActiveEngine.Core.Data;
using CL.ActiveEngine.Core.Models;
using CL.ActiveEngine.Core.Models.Synchronize;
using CL.ActiveEngine.Core.ViewModel;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using System.Linq;
using System.Threading.Tasks;

namespace CL.ActiveEngine.Web.Controllers
{
    public class DataSourcesController : Controller
    {
        private readonly ActiveContext _context;
        private readonly IApiReaderService _apiReader;
        public DataSourcesController(ActiveContext context,IApiReaderService apiReader)
        {
            _context = context;
            _apiReader = apiReader;
        }
        public IActionResult Index()
        {
            //load all data from connection store
            var dataSourceList = _context.SyncDataSources.Select(ds => new SyncDriverViewModel
            {
                SyncID = ds.SyncDataSourceID,
                DbType = ds.DbType,
                SyncName = ds.DataSourceName,
                SyncDescription = ds.Description

            }).ToList();
            return View(dataSourceList);
        }
        public async Task<IActionResult> Details(int id)
        {
            //Load datasource
            var dataSource = await _context.SyncDataSources.FindAsync(id);
            return View(dataSource);
        }
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Create(SyncDriverViewModel syncDriver)
        {
            //Remove Key based on driver
            RemoveModelKey(ModelState, syncDriver.IntegratedSecurity, syncDriver.DbType);
            if (!ModelState.IsValid)
                return View(syncDriver);
            //Save Data
            SyncDataSource dataSource;
            if (syncDriver.DbType == DbType.SQLServer)
            {

                dataSource = new SyncDataSource();
                dataSource.DbType = syncDriver.DbType;
                dataSource.UserName = syncDriver.SQLUserName;
                dataSource.Password = syncDriver.SQLPassword;
                dataSource.IntegratedSecurity = syncDriver.IntegratedSecurity;
                dataSource.ServerName = syncDriver.ServerName;
                dataSource.DatabaseName = syncDriver.DatabaseName;
                dataSource.DataSourceName = syncDriver.SyncName;
                dataSource.Description = syncDriver.SyncDescription;
                _context.SyncDataSources.Add(dataSource);
            }
            else if(syncDriver.DbType==DbType.Oracle)
            {

                dataSource = new SyncDataSource();
                dataSource.DataSourceName = syncDriver.SyncName;
                dataSource.TnsConnection = syncDriver.TnsConnection;
                dataSource.UserName = syncDriver.OracleUserName;
                dataSource.Password = syncDriver.OraclePassword;
                _context.SyncDataSources.Add(dataSource);
            }
            else
            {
                dataSource = new SyncDataSource();
                dataSource.DataSourceName = syncDriver.SyncName;
                dataSource.BaseAddress = syncDriver.BaseAddress;
                dataSource.SecureToken = syncDriver.AuthToken;
                dataSource.DbType = DbType.API;
                _context.SyncDataSources.Add(dataSource);
            }
            await _context.SaveChangesAsync();
            return RedirectToAction("index");
        }

        private void RemoveModelKey(ModelStateDictionary modelState, short? isIntegrated, DbType dbType)
        {
            if (dbType == DbType.SQLServer) //remove oracle key
            {
                ModelState.Remove("TnsConnection");
                ModelState.Remove("OracleUserName");
                ModelState.Remove("OraclePassword");
                if (isIntegrated.HasValue)
                    if (isIntegrated == 1)
                    {
                        //Remove SQL Server cred
                        ModelState.Remove("SQLPassword");
                        ModelState.Remove("SQLUserName");


                    }
            }
            else if(dbType==DbType.Oracle)
            {
                ModelState.Remove("SQLPassword");
                ModelState.Remove("SQLUserName");
                ModelState.Remove("ServerName");
                ModelState.Remove("DatabaseName");
            }
            else
            {
                ModelState.Remove("TnsConnection");
                ModelState.Remove("OracleUserName");
                ModelState.Remove("OraclePassword");
                ModelState.Remove("SQLPassword");
                ModelState.Remove("SQLUserName");
                ModelState.Remove("ServerName");
                ModelState.Remove("DatabaseName");
            }
        }

        public async Task<IActionResult> Test()
        {
            //await _apiReader.ReadColumns("http://localhost:5000/metadata/Columns");
            return View();
        }
    }
}