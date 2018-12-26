using CL.ActiveEngine.Web.Models;
using Microsoft.AspNetCore.Mvc;
using System.DirectoryServices.AccountManagement;

// For more information on enabling MVC for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace CL.ActiveEngine.Web.Controllers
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
        public IActionResult ChangePassword(string userName)
        {
            if (!string.IsNullOrEmpty(userName))
            {
                var user = SetUserInfo(userName);
                if (user is null) //Returrn error view if user not found
                    return RedirectToAction("notfound");
                return View("ADUserInformation", user);
            }
            else
                return View();
        }
        [HttpPost]
        public IActionResult ChangePassword(ADUser user, string userName)
        {
            try
            {
                var context = new PrincipalContext(ContextType.Domain);
                var adUser = UserPrincipal.FindByIdentity(context, IdentityType.SamAccountName, userName);
                adUser.SetPassword(user.NewPassword);
               
                adUser.Save();
            }
            catch (System.Exception)
            {

                return RedirectToAction("Error");
            }

            return RedirectToAction("Success");
        }
        public IActionResult UserLock()
        {
            return View();
        }
        public new IActionResult NotFound()
        {
            return View();
        }
        public IActionResult Success()
        {
            return View();
        }
        public IActionResult Error()
        {
            return View();
        }
        #region Methods
        private ADUser SetUserInfo(string userName)
        {
            var context = new PrincipalContext(ContextType.Domain);
            var user = UserPrincipal.FindByIdentity(context, IdentityType.SamAccountName, userName);
            if (user is null)
                return null;

            return new ADUser
            {
                FullName = user.DisplayName,
                DistinguishedName = user.DistinguishedName,
                LastLogon = user.LastLogon,
                LastBadPasswordAttempt = user.LastBadPasswordAttempt,
                EmailAddress = user.EmailAddress,
            };
        }
        #endregion
    }
}
