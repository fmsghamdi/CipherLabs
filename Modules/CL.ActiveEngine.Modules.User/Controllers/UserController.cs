using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;

// For more information on enabling MVC for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace CL.ActiveEngine.Modules.User.Controllers
{
    public class UserController : Controller
    {
        // GET: /<controller>/
        public IActionResult Index()
        {
            return View();
        }
       /// <summary>
       /// Change User Name Password
       /// </summary>
       /// <returns></returns>
        public IActionResult ChangePassword()
        {
            return View();
        }
    }
}
