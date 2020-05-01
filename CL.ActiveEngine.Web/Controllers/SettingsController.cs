using System;
using System.Collections.Generic;
using System.DirectoryServices;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;

namespace CL.ActiveEngine.Web.Controllers
{
    public class SettingsController : Controller
    {
        public IActionResult Domain()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Validate(string domain)
        {
            try
            {
                //split domain
                var dcList = domain.Split('.');
                StringBuilder builder = new StringBuilder();
                for (int i = 0; i < dcList.Count(); i++)
                {
                    builder.Append("DC=");
                    builder.Append(dcList[i]);
                    if (i < dcList.Count() - 1)
                        builder.Append(",");
                }
                //Check if domain exist
                var isExist = DirectoryEntry.Exists($"LDAP://{builder.ToString()}");
                if (isExist)
                    return PartialView("_DelegationAccount");
                return BadRequest("Unable to connect to Active Directory !" );
            }
            catch
            {
                return BadRequest("Unable to connect to Active Directory !" );
            }
        }
    }
}