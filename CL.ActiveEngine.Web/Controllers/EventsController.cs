using CL.ActiveEngine.Core.Data;
using CL.ActiveEngine.Core.Models;
using CL.Entity.SyncAD.Events;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System;
using System.IO;
using System.IO.Compression;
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
            return View();
        }
        [HttpPost]
        public IActionResult Add(IFormFile eventFile)
        {

            //Get the current directory
            var currentDir = Directory.GetCurrentDirectory();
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
            SyncEvent syncEvent = new SyncEvent();
            syncEvent.Activate = true;
            syncEvent.CreatedAt = DateTime.Now;
            syncEvent.EventDiscription = applicationData.EventDiscription;
            syncEvent.EventName = applicationData.EventName;
            syncEvent.EventPath = libPath;

            _context.SyncEvents.Add(syncEvent);
            _context.SaveChanges();

            return View();
        }
    }
}