using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CL.ActiveEngine.Core.Data;
using CL.ActiveEngine.Core.Data.Automation;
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
        public async Task<IActionResult> GetItem(int id,ActionTypeOption type)
        {
            if (type == ActionTypeOption.Create || type == ActionTypeOption.Create)
            {
                var item = await _context.SyncLogs.Where(s => s.SyncLogID == id).FirstOrDefaultAsync();
                var data = JsonConvert.DeserializeObject<Dictionary<string, string>>(item.Data);
                return PartialView("_ItemCreated", data);
            }
            //Error
            return View();
        }
        #endregion
    }
}