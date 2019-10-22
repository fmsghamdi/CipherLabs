using CL.ActiveEngine.Core.Data;
using CL.ActiveEngine.Core.Models.Pipeline;
using CL.ActiveEngine.Workflow.ADSync.Services;
using CL.Entity.SyncAD;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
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
        private readonly TaskCallbackResult _taskResult;
        public TaskWriterService(ActiveContext context, HttpClient httpClient)
        {
            _context = context;
            _httpClient = httpClient;
            _taskResult = new TaskCallbackResult();
        }

        public Task<IEnumerable<TaskCallbackResult>> GetPostTasksAsync(IEnumerable<PipelineTaskViewModel> taskList, BasicData item)
        {
            throw new NotImplementedException();
        }

        public async Task<IEnumerable<TaskCallbackResult>> GetPreTasksAsync(IEnumerable<PipelineTaskViewModel> tasks, BasicData item)
        {
            //Loop throught tasks
            foreach (var task in tasks)
            {

                //Convert to jsonContent
                var jsoncItem = JsonConvert.SerializeObject(item);
                using (var httpContent = new StringContent(jsoncItem, Encoding.UTF8, "application/json"))
                {
                    using (var response = await _httpClient.PostAsync(task.PayLoad, httpContent))
                    {
                        if (response.IsSuccessStatusCode)
                        {

                            _taskResult.TaskInfromation.Add(new TaskInfromation
                            {
                                StatusCode = (int)response.StatusCode,
                                Message = "Succeeded"
                            });
                            _taskResult.Item =  JsonConvert.DeserializeObject<BasicData>(await response.Content.ReadAsStringAsync());


                        }
                        else
                        {
                            //Exist task if there is error
                            _taskResult.TaskInfromation.Add(new TaskInfromation
                            {
                                StatusCode = (int)response.StatusCode,
                                Message = await response.Content.ReadAsStringAsync(),
                                hasError = true
                            });
                            _taskResult.Item = item;
                            break;

                        }
                    }
                }

            }
            return _taskResult;
        }


    }
}
