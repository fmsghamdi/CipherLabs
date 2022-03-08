using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using CL.ActiveEngine.Core.Data;
using CL.ActiveEngine.Core.Models;
using CL.ActiveEngine.Core.Models.Pipeline;
using CL.Entity.SyncAD;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;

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
                .Select(p => new PipelineSyncViewModel
                {
                    PipelineID = p.PipelineDefinitionID,
                    PipelineName = p.PipelineName,
                    PipelineDescription = p.PipelineDescription,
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
            if (!ModelState.IsValid)
            {
                await SetBagDriverAsync();
                return View(pipeline);
            }
            using var transaction = _context.Database.BeginTransaction();
            _context.PipelineDefinitions.Add(pipeline);
            await _context.SaveChangesAsync();
            ////Loop to save to sync driver table
            foreach (int driverId in pipeline.DriverList)
            {
                _context.PipelineDefinitionDrivers.Add(new PipelineDefinitionDriver
                {
                    CreatedAt = DateTime.Now,
                    PipelineDefinitionID = pipeline.PipelineDefinitionID,
                    SyncDriverID = driverId
                });
            }
            await _context.SaveChangesAsync();
            await transaction.CommitAsync();

            return RedirectToAction("index", "pipelines");
        }
        public async Task<IActionResult> Add()
        {
            await SetBagDriverAsync();
            return View();
        }
        #endregion
        #region Tasks
        public async Task<IActionResult> Tasks(int id)
        {
            //Load all pipeline definition tasks
            var tasks = await _context.PipelineDefinitions
                .Include(p => p.PipeLineTasks)
                .Where(t => t.PipelineDefinitionID == id).FirstOrDefaultAsync();
            return View(tasks);
        }
        public async Task<IActionResult> NewTask(int id)
        {
            //Load Pipeline ID and name
            var pipeline = await _context.PipelineDefinitions.Where(p => p.PipelineDefinitionID == id)
                .Select(p => new PipelineTaskViewModel
                {
                    PipelineID = p.PipelineDefinitionID,
                    PipelineName = p.PipelineName
                }).FirstOrDefaultAsync();
            return View("_CreateTask", pipeline);
        }
        [HttpPost]
        public async Task<IActionResult> NewTask(int id, PipelineTaskViewModel pipeLineTaskViewModel)
        {
            if (!ModelState.IsValid)
                return View("_CreateTask", pipeLineTaskViewModel);
            //Mapping to pipeline taks
            PipelineTask pipeLineTask = new PipelineTask();
            pipeLineTask.DefinitionID = id;
            pipeLineTask.CallWhen = pipeLineTaskViewModel.CallWhen;
            pipeLineTask.ContentType = ContentTypeOptions.Json; // pipeLineTaskViewModel.ContentType;
            pipeLineTask.PayLoad = pipeLineTaskViewModel.PayLoad;
            pipeLineTask.Script = pipeLineTaskViewModel.Script;
            pipeLineTask.Secret = pipeLineTaskViewModel.Secret;
            //pipeLineTask.SyncID = pipeLineTaskViewModel.SyncID;
            pipeLineTask.TaksType = TaskTypeOptions.WebHooks;// pipeLineTaskViewModel.TaskType;
            pipeLineTask.TaskName = pipeLineTaskViewModel.TaskName;
            _context.PipeLineTasks.Add(pipeLineTask);
            await _context.SaveChangesAsync();
            return RedirectToAction("Tasks", new { id });
        }
        public async Task<IActionResult> DeleteTask(int id)
        {
            //Load task
            var task = await _context.PipeLineTasks.Where(t => t.PipelineTaskID == id).FirstOrDefaultAsync();
            int definitionID = task.DefinitionID;
            _context.Entry(task).State = EntityState.Deleted;
            await _context.SaveChangesAsync();
            return RedirectToAction("Tasks", new { id = definitionID });
        }
        public async Task<IActionResult> EditTask(int id, int tid)
        {
            var task = await _context.PipeLineTasks
                .Include(p => p.PipelineDefinition)
                .Where(t => t.PipelineTaskID == tid)
                .Select(t => new PipelineTaskViewModel
                {
                    PipelineID = t.PipelineDefinition.PipelineDefinitionID,
                    PipelineName = t.PipelineDefinition.PipelineName,
                    CallWhen = t.CallWhen,
                    ContentType = t.ContentType,
                    PayLoad = t.PayLoad,
                    Script = t.Script,
                    Secret = t.Secret,
                    TaskType = t.TaksType,
                    TaskName = t.TaskName
                }).FirstOrDefaultAsync();
            return View("_EditTask", task);
        }
        [HttpPost]
        public async Task<IActionResult> EditTask(int id, int tid, PipelineTaskViewModel pipeLineTaskViewModel)
        {
            //Load task
            if (!ModelState.IsValid)
                return View("_EditTask", pipeLineTaskViewModel);
            PipelineTask pipeLineTask = await _context.PipeLineTasks
                .Where(t => t.PipelineTaskID == tid).FirstOrDefaultAsync();
            pipeLineTask.DefinitionID = id;
            pipeLineTask.CallWhen = pipeLineTaskViewModel.CallWhen;
            pipeLineTask.ContentType = pipeLineTaskViewModel.ContentType;
            pipeLineTask.PayLoad = pipeLineTaskViewModel.PayLoad;
            pipeLineTask.Script = pipeLineTaskViewModel.Script;
            pipeLineTask.Secret = pipeLineTaskViewModel.Secret;
            pipeLineTask.TaksType = pipeLineTaskViewModel.TaskType;
            pipeLineTask.TaskName = pipeLineTaskViewModel.TaskName;
            _context.Entry(pipeLineTask).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return RedirectToAction("Tasks", new { id });
        }
        public async Task<IActionResult> Test()
        {
            BasicData data = new BasicData();
            data.ItemID = "1222";
            data.Items = new List<DbMapperAD>();
            data.Items.Add(new DbMapperAD { AttributeName = 1, ColumnName = "1" });
            var xx = JsonConvert.SerializeObject(data);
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
        #region EditPipeline
        public async Task<IActionResult> Edit(int id)
        {
            var data = await _context.PipelineDefinitionDrivers
                //.Include(p => p.SyncDriver)
                //.Include(p=>p.PipelineDefinition)
                .Where(p => p.PipelineDefinitionID == id)
                .Select(p => new
                {
                    p.PipelineDefinition.PipelineDefinitionID,
                    p.PipelineDefinition.PipelineName,
                    p.PipelineDefinition.PipelineDescription,
                    p.SyncDriverID
                }).ToListAsync();
            //get current definition
            var currentDif = data.FirstOrDefault();
            PipelineDefinition definition = new PipelineDefinition();
            definition.PipelineDefinitionID = currentDif.PipelineDefinitionID;
            definition.PipelineName = currentDif.PipelineName;
            definition.PipelineDescription = currentDif.PipelineDescription;
            definition.DriverList = data.Select(s => s.SyncDriverID).ToArray();
            await SetBagDriverAsync();
            return View(definition);
        }
        [HttpPost]
        public async Task<IActionResult> Edit(int id, PipelineDefinition definition)
        {
            if (!ModelState.IsValid)
                return View(definition);
            var pipeDriverList = await _context.PipelineDefinitionDrivers
                .Where(d => d.PipelineDefinitionID == id)
                .ToListAsync();
            //Delete unwanted sync
            foreach (var pipe in pipeDriverList)
            {
                if (!definition.DriverList.Contains(pipe.SyncDriverID))
                    _context.Entry(pipe).State = EntityState.Deleted;
            }
            //insert new sync

            foreach (var sync in definition.DriverList)
            {
                if (pipeDriverList.Where(p => p.SyncDriverID == sync).Count() == 0) //new 
                {
                    _context.PipelineDefinitionDrivers.Add(new PipelineDefinitionDriver
                    {
                        CreatedAt = DateTime.Now,
                        PipelineDefinitionID = id,
                        SyncDriverID = sync
                    });
                }
            }
            //Update definition
            var defDb = await _context.PipelineDefinitions.Where(p => p.PipelineDefinitionID == 3).FirstOrDefaultAsync();
            defDb.PipelineDescription = definition.PipelineDescription;
            defDb.PipelineName = definition.PipelineName;
            _context.Entry(defDb).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return RedirectToAction("index", "Pipelines");
        }
        #endregion
        #region DeletePipeline
        public async Task<IActionResult> Delete(int id)
        {
            //Get Pipeline
            var pipeline = await _context.PipelineDefinitions
                .Where(p => p.PipelineDefinitionID == id).FirstOrDefaultAsync();
            _context.Entry(pipeline).State = EntityState.Deleted;
            _context.SaveChanges();
            return RedirectToAction("index", "pipelines");
        }
        #endregion
    }
}