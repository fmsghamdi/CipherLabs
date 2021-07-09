using System;
using System.Collections.Generic;
using System.DirectoryServices.AccountManagement;
using System.Linq;
using System.Threading.Tasks;
using CL.ActiveEngine.Core.Data;
using CL.ActiveEngine.Core.Models.Domain;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CL.ActiveEngine.Web.Controllers
{
    public class ActiveDirectoryController : Controller
    {
        #region Variables
        private readonly ActiveContext _context;
        public ActiveDirectoryController(ActiveContext context)
        {
            _context = context;
        }
        #endregion
        public async Task<IActionResult> Index()
        {
            //Load all domains
            var domainList =await _context.DomainSettings.OrderBy(d=>d.JoinDate).ToListAsync();
            return View(domainList);
        }
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(DomainSetting domainSetting)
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
            var domain = await _context.DomainSettings.Where(d=>d.DomainName==domainSetting.DomainName.ToLower())
                .FirstOrDefaultAsync();
            if (domain == null)
            {
                domainSetting.JoinDate = DateTime.Now;
                _context.DomainSettings.Add(domainSetting);
            }
            else
            {
                ModelState.AddModelError("", "Domain already exist!.");
                return View(domainSetting);
            }
            await _context.SaveChangesAsync();
            return RedirectToAction("index", "activedirectory");
        }
        public async Task<IActionResult> Edit(int id)
        {
            
            //Load domain from domain settings table
            var domain =await _context.DomainSettings
                .Where(d => d.DomainSettingID == id)
                .FirstOrDefaultAsync();
            return View(domain);
        }
        [HttpPost]
        public async Task<IActionResult> Edit(int id, DomainSetting domainSetting)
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
            var domain = await _context.DomainSettings.Where(d => d.DomainSettingID==id)
                .FirstOrDefaultAsync();
            if (domain == null)
            {
                ModelState.AddModelError("", "Domain not exist!.");
                return View(domainSetting);
            }
            else
            {
                domain.DomainName = domainSetting.DomainName;
                domain.DelegationAccountName = domainSetting.DelegationAccountName;
                domain.DelegationPassword = domainSetting.DelegationPassword;
                _context.Entry(domain).State = EntityState.Modified;
                await _context.SaveChangesAsync();
                return RedirectToAction("index", "activedirectory");
            }
        
        }

        public async Task<IActionResult> Delete(int id)
        {
            //Load domain
            var domain =await _context.DomainSettings
                .Where(d => d.DomainSettingID == id)
                .FirstOrDefaultAsync();
            if (domain == null)
                return View("_DomainError");
            _context.Entry(domain).State = EntityState.Deleted;
            await _context.SaveChangesAsync();
            return RedirectToAction("index", "activedirectory");
        }
        public async Task<bool> IsJobRunningAsync()
        {
            //Must check if there are runing jobs
            var runningJob = await _context.SyncDrivers.Where(s => s.SyncStatus == Core.Models.SyncStatus.Running).AnyAsync();
            return runningJob;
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
        #region Api
        [HttpPost]
        public IActionResult Validate(DomainSetting domain)
        {
            if (!ModelState.IsValid)
                return BadRequest("Unable to connect to Active Directory !");
            try
            {


                //Check if domain exist
                var isDomainValid = ValidateDomain(domain);
                if (isDomainValid)
                    return Ok();
                return BadRequest("Unable to connect to Active Directory !");

            }
            catch 
            {
                return BadRequest("Unable to connect to Active Directory !");
            }
        }
        #endregion
    }

}
