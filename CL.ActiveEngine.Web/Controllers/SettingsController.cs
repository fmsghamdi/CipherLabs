using System;
using System.Collections.Generic;
using System.DirectoryServices;
using System.DirectoryServices.AccountManagement;
using System.DirectoryServices.ActiveDirectory;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CL.ActiveEngine.Core.Data;
using CL.ActiveEngine.Core.Models.Domain;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Query.ExpressionVisitors.Internal;

namespace CL.ActiveEngine.Web.Controllers
{
    public class SettingsController : Controller
    {
        private readonly ActiveContext _context;
        public SettingsController(ActiveContext context)
        {
            _context = context;
        }
        #region DomainSetting
        public async Task<IActionResult> Domain()
        {
            //Check if domain configured or not
            var domain = await _context.DomainSettings.FirstOrDefaultAsync();
            if (domain == null)
                return View();
            return View("_DomainIndex", domain);
        }
        [HttpPost]
        public async Task<IActionResult> Domain(DomainSetting domainSetting)
        {
            if (!ModelState.IsValid)
                return View(domainSetting);           

            //first validate domain
            var isDomainValid = ValidateDomain(domainSetting);
            if (!isDomainValid)
            {
                ModelState.AddModelError("", "Unable to connect to active directory !");
                return View(domainSetting);
            }
            if (await IsJobRunningAsync())
                return View("_DomainError");
            //Load Domian if exist
            var domain = await _context.DomainSettings.FirstOrDefaultAsync();
            if (domain == null)
            {
                domainSetting.JoinDate = DateTime.Now;
                _context.DomainSettings.Add(domainSetting);
            }
            else
            {

                domain.DomainName = domainSetting.DomainName;
                domain.DelegationAccountName = domainSetting.DelegationAccountName;
                domain.DelegationPassword = domainSetting.DelegationPassword;
                domain.JoinDate = DateTime.Now;
                _context.Entry(domain).State = EntityState.Modified;
            }
            await _context.SaveChangesAsync();
            return RedirectToAction("Domain", "Settings");
        }
        public async Task<IActionResult> EditDomain()
        {
            //Must check if there are runing jobs
            if (await IsJobRunningAsync())
                return View("_DomainError");

            var domain = await _context.DomainSettings.FirstOrDefaultAsync();
            return View("Domain", domain);
        }
        [HttpPost]
        public IActionResult Validate(DomainSetting domain)
        {
            if (!ModelState.IsValid)
                return BadRequest("Unable to connect to Active Directory !");
            try
            {
                //split domain
                //var dcList = domain.DomainName.Split('.');
                //StringBuilder builder = new StringBuilder();
                //for (int i = 0; i < dcList.Count(); i++)
                //{
                //    builder.Append("DC=");
                //    builder.Append(dcList[i]);
                //    if (i < dcList.Count() - 1)
                //        builder.Append(",");
                //}

                //Check if domain exist
                var isDomainValid = ValidateDomain(domain);
                if (isDomainValid)
                    return Ok();
                return BadRequest("Unable to connect to Active Directory !");

            }
            catch (Exception ex)
            {
                return BadRequest("Unable to connect to Active Directory !");
            }
        }

        private bool ValidateDomain(DomainSetting domain)
        {
            bool domainValid = false;
            using (var pc = new PrincipalContext(ContextType.Domain, domain.DomainName))
            {
                domainValid = pc.ValidateCredentials(domain.DelegationAccountName, domain.DelegationPassword);
            }
            return domainValid;
        }
        public async Task<bool> IsJobRunningAsync()
        {
            //Must check if there are runing jobs
            var runningJob = await _context.SyncDrivers.Where(s => s.SyncStatus == Core.Models.SyncStatus.Running).AnyAsync();
            return runningJob;
        }
        #endregion
    }
}