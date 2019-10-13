using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using CL.ActiveEngine.Core.Data;
using CL.ActiveEngine.Core.Models;
using CL.ActiveEngine.Core.Models.Pipeline;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace CL.ActiveEngine.Web.Controllers
{
    public class PipelinesController : Controller
    {
        private readonly ActiveContext _context;
        private readonly IHttpClientFactory _httpClientFactory;
        public PipelinesController(ActiveContext context, IHttpClientFactory httpClientFactory)
        {
            _context = context;
            _httpClientFactory = httpClientFactory;
        }
        public async Task<IActionResult> Index()
        {
            //Load All events
            var pipeLineList = await _context.PipelineDefinitions
                //.Include(s => s.SyncDriver)
                //.Include(s=>s.PipeLineTasks)
                .Select(p => new PipelineSyncViewModel
                {
                    PipelineID = p.PipelineDefinitionID,
                    PipelineName = p.PipelineName,
                    PipelineDescription = p.PipeLineDescription,
                    SyncID = p.SyncID,
                    SyncName = p.SyncDriver.SyncName,
                    NoOfTask = p.PipeLineTasks.Count()
                }).ToListAsync();


            return View(pipeLineList);
        }
        public async Task<IActionResult> Create()
        {
            await SetBagDriverAsync();
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(SyncEvent syncEvent, IFormFile package)
        {
            await SetBagDriverAsync();
            return View();
        }

        private async Task SetBagDriverAsync()
        {
            var driverList = await _context.SyncDrivers.Select(s => new { s.SyncDriverID, s.SyncName }).ToListAsync();
            ViewBag.DriverList = new SelectList(driverList, "SyncDriverID", "SyncName");
        }
        #region AddPipeline
        public async Task<IActionResult> New(int id)
        {
            await SetBagDriverAsync();
            //Set Sync Name
            //var pipeline = await _context.PipelineDefinitions
            //    .Where(s => s.PipelineDefinitionID == id)
            //    .Select(s => new { s.PipelineDefinitionID, s.SyncDriver.SyncName }).FirstOrDefaultAsync();
            ////Set ViewBag
            //ViewBag.SyncName = pipeline.SyncName;
            //ViewBag.PipelineName = pipeline.PipelineDefinitionID;
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> New(PipelineDefinition pipeline)
        {
            //Check if model valid
            if (!ModelState.IsValid)
                return View(pipeline);

            _context.PipelineDefinitions.Add(pipeline);
            await _context.SaveChangesAsync();
            return View();
        }
        public async Task<IActionResult> Add()
        {
            await SetBagDriverAsync();
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Add(int id, PipelineTaskViewModel pipeLineTaskViewModel)
        {
            //Mapping to pipeline taks
            PipelineTask pipeLineTask = new PipelineTask();
            pipeLineTask.DefinitionID = id;
            pipeLineTask.CallWhen = pipeLineTaskViewModel.CallWhen;
            pipeLineTask.ContentType = pipeLineTaskViewModel.ContentType;
            pipeLineTask.PayLoad = pipeLineTask.PayLoad;
            pipeLineTask.Script = pipeLineTaskViewModel.Script;
            pipeLineTask.Secret = pipeLineTaskViewModel.Secret;
            //pipeLineTask.SyncID = pipeLineTaskViewModel.SyncID;
            pipeLineTask.TaksType = pipeLineTaskViewModel.TaskType;
            pipeLineTask.TaskName = pipeLineTaskViewModel.TaskName;
            _context.PipeLineTasks.Add(pipeLineTask);
            await _context.SaveChangesAsync();
            return View();
        }
        public async Task<IActionResult> Tasks(int id)
        {
            //Load all pipeline definition tasks
            var tasks = await _context.PipeLineTasks.Where(t => t.DefinitionID == id).ToListAsync();
            return View(tasks);
        }
        public async Task<IActionResult> Test()
        {
            var client = _httpClientFactory.CreateClient();
            var dict = new Dictionary<string, string>();
            dict.Add("value", "Welcome");

            var req = new HttpRequestMessage(HttpMethod.Post, " http://localhost:5000/api/values") { Content = new FormUrlEncodedContent(dict) };
            var res = await client.SendAsync(req);
            if (res.IsSuccessStatusCode)
            {
                var payLoad = await res.Content.ReadAsStringAsync();
            }
            return View();
        }
        #endregion
    }
}