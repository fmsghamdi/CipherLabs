using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CL.ActiveEngine.Core.Data;
using CL.ActiveEngine.Core.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace CL.ActiveEngine.Web.Controllers
{
    public class PipelinesController : Controller
    {
        private readonly ActiveContext _context;
        public PipelinesController(ActiveContext context)
        {
            _context = context;
        }
        public async Task<IActionResult> Index()
        {
            //Load All events
            var pipeLineList = await _context.SyncEvents.ToListAsync();

            return View(pipeLineList);
        }
        public async Task<IActionResult> Create()
        {
            await SetBagDriverAsync();
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(SyncEvent syncEvent,IFormFile package)
        {
            await SetBagDriverAsync();
            return View();
        }

        private async Task SetBagDriverAsync()
        {
            var driverList =await _context.SyncDrivers.Select(s => new { s.SyncDriverID, s.SyncName }).ToListAsync();
            ViewBag.DriverList = new SelectList(driverList, "SyncDriverID", "SyncName");
        }
        #region AddPipeline
        public async Task<IActionResult> Add()
        {
            await SetBagDriverAsync();
            return View();
        }
        #endregion
    }
}