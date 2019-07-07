using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CL.ActiveEngine.Core.Data;
using CL.ActiveEngine.Core.Models;
using CL.ActiveEngine.Core.ViewModel;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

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
        public IActionResult Mapping()
        {
            return View();
        }
        #endregion
        private async Task SetDataSourceBagAsync()
        {
            var dataSources =await _context.SyncDataSources.Select(s => new { s.DataSourceName, s.SyncDataSourceID }).ToListAsync(); ;
            ViewBag.DataSource = new SelectList(dataSources, "SyncDataSourceID", "DataSourceName");
        }
    }
}