using CL.ActiveEngine.Core.Data;
using CL.ActiveEngine.Core.Models;
using CL.Entity.SyncAD.Events;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Newtonsoft.Json;
using System;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Threading.Tasks;

namespace CL.ActiveEngine.Web.Controllers
{
    public class EventsController : Controller
    {
        private readonly ActiveContext _context;
        public EventsController(ActiveContext context)
        {
            _context = context;
        }
        public IActionResult Add()
        {
            var driverList = _context.SyncDrivers.Select(s => new { s.SyncDriverID, s.SyncName }).ToList();
            ViewBag.DriverList = new SelectList(driverList, "SyncDriverID", "SyncName");
            return View();
        }
        [HttpPost]
        public IActionResult Add(int driverID, IFormFile eventFile)
        {

            //Get the current directory
            var currentDir = Directory.GetCurrentDirectory();
            //string folderName
            string folderName = Guid.NewGuid().ToString();
            //Create the lib if not exist
            string libPath = Path.Combine(currentDir, "libs", "Events", Guid.NewGuid().ToString("N"));
            if (!Directory.Exists(libPath))
            {
                Directory.CreateDirectory(libPath);
            }
            //Unzip the folder
            using (ZipArchive archives = new ZipArchive(eventFile.OpenReadStream()))
            {
                archives.ExtractToDirectory(libPath);
            }
            //Get the file
            //Load app.json
            var app = System.IO.File.ReadAllText(Path.Combine(libPath, "app.json"));
            //Decode json to Application
            var applicationData = JsonConvert.DeserializeObject<ApplicationData>(app);
            //Create new Event
            SyncEvent syncEvent = new SyncEvent
            {
                Activate = true,
                CreatedAt = DateTime.Now,
                EventDiscription = applicationData.EventDiscription,
                EventName = applicationData.EventName,
                EventPath = libPath,
                NameSpace=applicationData.NameSpace,
                SyncDriverID=driverID
                
            };

            _context.SyncEvents.Add(syncEvent);
            _context.SaveChanges();

            return View();
        }
    }
}