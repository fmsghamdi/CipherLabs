using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using CL.ActiveEngine.Web.Models;
using CL.ActiveEngine.Core.Data;
using System.IO;
using Microsoft.EntityFrameworkCore;
using CL.ActiveEngine.Core.Data.Automation;

namespace CL.ActiveEngine.Web.Controllers
{
    public class HomeController : Controller
    {
        private readonly ActiveContext _context;
        public HomeController(ActiveContext context)
        {
            var path=Directory.GetCurrentDirectory();
            _context = context;
        }
        public async Task<IActionResult> Index()
        {
            
            var data = _context.SyncDrivers.ToList();
            await SetDashboardBag();
            return View();
        }

        private async Task SetDashboardBag()
        {
            var totalUsers = await _context.SyncLogs.CountAsync();
            ViewBag.TotalUser = totalUsers;
            //success
            var successUser = await _context.SyncLogs.Where(s => s.ActionType == ActionTypeOption.Create || s.ActionType==ActionTypeOption.Update).CountAsync();
            ViewBag.Success = successUser;
            //faileds
            var failedUsers = await _context.SyncLogs.Where(s => s.ActionType >= ActionTypeOption.Error && s.ActionType <= ActionTypeOption.Constraint).CountAsync();
            ViewBag.Failed = failedUsers;

            //Total Create
            ViewBag.Create = await _context.SyncLogs.Where(s => s.ActionType == ActionTypeOption.Create).CountAsync();
            //Total Update
            ViewBag.Update = await _context.SyncLogs.Where(s => s.ActionType == ActionTypeOption.Update).CountAsync();
            //Total Error
            ViewBag.Error = await _context.SyncLogs.Where(s => s.ActionType == ActionTypeOption.Error).CountAsync();
            //Total constraint violation
            ViewBag.Constraint = await _context.SyncLogs.Where(s => s.ActionType == ActionTypeOption.Constraint).CountAsync();
            //Total Policy violation
            ViewBag.Policy = await _context.SyncLogs.Where(s => s.ActionType == ActionTypeOption.Policy).CountAsync();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
