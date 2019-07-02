using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;

namespace CL.ActiveEngine.Web.Controllers
{
    public class DataSourcesController : Controller
    {
        public IActionResult Create()
        {
            //load all data from connection store
            return View();
        }
        public IActionResult Index()
        {
           
            return View();
        }
    }
}