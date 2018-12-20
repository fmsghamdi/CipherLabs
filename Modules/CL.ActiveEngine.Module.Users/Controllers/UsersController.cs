using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CL.ActiveEngine.Module.Users.Controllers
{
    public class UsersController:Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
