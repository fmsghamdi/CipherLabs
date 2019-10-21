using CL.ActiveEngine.Core.Data;
using CL.ActiveEngine.Core.Models.Pipeline;
using CL.ActiveEngine.Workflow.ADSync.Services;
using CL.Entity.SyncAD;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace CL.ActiveEngine.Workflow.ADSync.Services
{
    public class TaskWriterService : ITaskService
    {
        private readonly ActiveContext _context;
        private readonly HttpClient _httpClient;
        private readonly List<TaskCallbackResult> _taskResult;
        public TaskWriterService(ActiveContext context, HttpClient httpClient)
        {
            _context = context;
            _httpClient = httpClient;
            _taskResult = new List<TaskCallbackResult>();
        }

        public Task<IEnumerable<TaskCallbackResult>> GetPostTasksAsync(IEnumerable<PipelineTaskViewModel> taskList, IEnumerable<DbMapperAD> Items)
        {
            throw new NotImplementedException();
        }

        public async Task<IEnumerable<TaskCallbackResult>> GetPreTasksAsync(IEnumerable<PipelineTaskViewModel> tasks, IEnumerable<DbMapperAD> Items)
        {   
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
                    _taskResult.Add(new TaskCallbackResult
                    {
                        StatusCode = (int)res.StatusCode,
                        Message =await res.Content.ReadAsStringAsync()
                    }); ;
                }
            }
            return _taskResult;
        }

       
    }
}
