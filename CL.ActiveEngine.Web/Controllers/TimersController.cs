using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Threading.Tasks;
using CL.ActiveEngine.Core.Data;
using CL.ActiveEngine.Core.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace CL.ActiveEngine.Web.Controllers
{
    public class TimersController : Controller
    {
        private readonly ActiveContext _context;
        public TimersController(ActiveContext context)
        {
            _context = context;
        }
        public IActionResult Add()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Add(SyncTimer timer,IFormFile timerFile)
        {
            //Get the current directory
            var currentDir = Directory.GetCurrentDirectory();
            //string folderName
            string folderName = Guid.NewGuid().ToString();
            //Create the lib if not exist
            string libPath = Path.Combine(currentDir, "libs", "Timers", Guid.NewGuid().ToString("N"));
            if (!Directory.Exists(libPath))
            {
                Directory.CreateDirectory(libPath);
            }
            
            //Unzip the folder
            using (ZipArchive archives = new ZipArchive(timerFile.OpenReadStream()))
            {
                archives.ExtractToDirectory(libPath);
            }
            //Get the file
            //Load app.json
            var app = System.IO.File.ReadAllText(Path.Combine(libPath, "app.json"));
            ////Decode json to Application
            var applicationData = JsonConvert.DeserializeObject<ApplicationData>(app);
            ////Create new Event
            timer.AssemblyName = applicationData.NameSpace; //We will rename to assemblyName
            timer.TimerPath = libPath;
            timer.TimerName = applicationData.Name;
            timer.TimerDescription = applicationData.Discription;
            _context.SyncTimers.Add(timer);
            _context.SaveChanges();
            return View();
        }
    }
}