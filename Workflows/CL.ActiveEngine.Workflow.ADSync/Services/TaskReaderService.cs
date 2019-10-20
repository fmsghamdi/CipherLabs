using CL.ActiveEngine.Core.Data;
using CL.ActiveEngine.Core.Models.Pipeline;
using CL.ActiveEngine.Workflow.ADSync.Services;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace CL.ActiveEngine.Workflow.ADSync.Services
{
    public class TaskReaderService : ITaskService
    {
        private readonly ActiveContext _context;
        private readonly HttpClient _httpClient;
        public TaskReaderService(ActiveContext context, HttpClient httpClient)
        {
            _context = context;
            _httpClient = httpClient;
        }

        public Task<IEnumerable<PipelineTaskViewModel>> GetPostTasksAsync(int syncID)
        {
            throw new NotImplementedException();
        }

        public async Task<IEnumerable<PipelineTaskViewModel>> GetPreTasksAsync(int syncID)
        {
            var tasks = await _context.PipeLineTasks
               
                .Where(t => t.PipelineDefinition.SyncID == syncID && (t.CallWhen == CallOptions.OnInserting || t.CallWhen == CallOptions.OnUpdating))
                .Select(t => new PipelineTaskViewModel
                {
                    ContentType = t.ContentType,
                    CallWhen = t.CallWhen,
                    PayLoad = t.PayLoad,
                    Script = t.Script,
                    TaskName = t.TaskName,
                    TaskType = t.TaksType
                }).ToListAsync();
            //Loop throught tasks
            foreach(var task in tasks)
            {
                var dict = new Dictionary<string, string>();
                dict.Add("value", "Welcome");

                var req = new HttpRequestMessage(HttpMethod.Post, task.PayLoad) { Content = new FormUrlEncodedContent(dict) };               
                var res = await _httpClient.SendAsync(req);
                if (res.IsSuccessStatusCode)
                {
                    var payLoad = await res.Content.ReadAsStringAsync();
                }
            }
            return tasks;
        }
    }
}
