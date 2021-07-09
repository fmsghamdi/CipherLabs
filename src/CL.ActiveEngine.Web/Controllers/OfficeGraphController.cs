using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Remoting;
using System.Threading.Tasks;
using CL.ActiveEngine.Core.Data;
using CL.ActiveEngine.Core.Models.Domain;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CL.ActiveEngine.Web.Controllers
{
    public class OfficeGraphController : Controller
    {
        #region Variables
        private readonly ActiveContext _context;
        #endregion
        public OfficeGraphController(ActiveContext context)
        {
            _context = context;
        }
        public async Task<IActionResult> Index()
        {
            var graphList = await _context.OfficeGraphs.ToListAsync();
            return View(graphList);
        }
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Create(OfficeGraph officeGraph)
        {
            if (!ModelState.IsValid)
                return View(officeGraph);

            if (!ContainCertificatOrKey(officeGraph))
                return View(officeGraph);
            _context.OfficeGraphs.Add(officeGraph);
            await _context.SaveChangesAsync();
            return RedirectToAction("index", "officegraph");
        }

       

        public async Task<IActionResult> Edit(int id)
        {
            //get officeApp
            var officeApp = await _context.OfficeGraphs
                .Where(app => app.OfficeGraphID == id)
                .FirstOrDefaultAsync();
            return View(officeApp);
        }
        [HttpPost]
        public async Task<IActionResult> Edit(int id, OfficeGraph newOfficeApp)
        {
            if (!ModelState.IsValid)
                return View(newOfficeApp);
            if (!ContainCertificatOrKey(newOfficeApp))
                return View(newOfficeApp);
            var officeApp = await _context.OfficeGraphs
                .Where(app => app.OfficeGraphID == id)
                .FirstOrDefaultAsync();
            if (officeApp == null)
                return View("_AppError");
            officeApp.AppName = newOfficeApp.AppName;
            officeApp.AppDescription = newOfficeApp.AppDescription;
            officeApp.ClientID = newOfficeApp.ClientID;
            officeApp.ClientSecret = newOfficeApp.ClientSecret;
            officeApp.TenantID = newOfficeApp.TenantID;
            officeApp.OrgnizationName = newOfficeApp.OrgnizationName;
            officeApp.CertificateThumbprint = newOfficeApp.CertificateThumbprint;
            _context.Entry(officeApp).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return RedirectToAction("index", "officegraph");
        }
        private bool ContainCertificatOrKey(OfficeGraph officeGraph)
        {
           if(string.IsNullOrEmpty(officeGraph.ClientSecret) && string.IsNullOrEmpty(officeGraph.CertificateThumbprint))
            {
                ModelState.AddModelError("", "Set at least secret key or certificate thumbprint!");
                return false;
            }
            return true;
        }
        public async Task<IActionResult> Delete(int id)
        {
            var officeApp = await _context.OfficeGraphs
                .Where(app => app.OfficeGraphID == id)
                .FirstOrDefaultAsync();
            if (officeApp == null)
                return View("_AppError");
            _context.Entry(officeApp).State = EntityState.Deleted;
            await _context.SaveChangesAsync();
            return RedirectToAction("index", "officegraph");
        }
    }
}
