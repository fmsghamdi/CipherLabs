using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.DirectoryServices.AccountManagement;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CL.ActiveEngine.Module.Users.Controllers
{
    public class UsersController:Controller
    {
        public IActionResult ChangePassword()
        {
            //var context = new PrincipalContext(ContextType.Domain);
            //var user = UserPrincipal.FindByIdentity(context, IdentityType.SamAccountName, "user1");
            //user.SetPassword("#bluecipher13");
            //user.Save();
            return View();
        }
    }
}
