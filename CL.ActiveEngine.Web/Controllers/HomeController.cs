using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using CL.ActiveEngine.Web.Models;
using CL.ActiveEngine.Web.Data;
using CL.ActiveEngine.Core.Data;

namespace CL.ActiveEngine.Web.Controllers
{
    public class HomeController : Controller
    {
        private readonly ActiveContext activeContext;
        public HomeController(ActiveContext activeContext)
        {
            this.activeContext = activeContext;
        }
        public IActionResult Index()
        {
            
            var data = activeContext.SyncDrivers.ToList();
            return View();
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
