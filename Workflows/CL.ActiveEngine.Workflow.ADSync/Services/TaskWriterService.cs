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

        private readonly HttpClient _httpClient;
        private readonly TaskCallbackResult _taskResult;
        public TaskWriterService(HttpClient httpClient)
        {
            _httpClient = httpClient;
            _taskResult = new TaskCallbackResult();
        }

        #region NewTask
        public async Task<TaskCallbackResult> GetInsertedTasksAsync(IEnumerable<PipelineTaskViewModel> tasks, BasicData item)
        {
            tasks = tasks.Where(t => t.CallWhen == CallOptions.OnInserted);
            return await InvokeWebHook(tasks, item);
        }

        public async Task<TaskCallbackResult> GetInsertingTasksAsync(IEnumerable<PipelineTaskViewModel> tasks, BasicData item)
        {
            //Loop throught tasks
            tasks = tasks.Where(t => t.CallWhen == CallOptions.OnInserting);
            return await InvokeWebHook(tasks, item);
        }
        #endregion



        #region UpdateTask
        public async Task<TaskCallbackResult> GetUpdatedTasksAsync(IEnumerable<PipelineTaskViewModel> tasks, BasicData item)
        {
            tasks = tasks.Where(t => t.CallWhen == CallOptions.OnUpdated);
            return await InvokeWebHook(tasks, item);
        }

        public async Task<TaskCallbackResult> GetUpdatingTasksAsync(IEnumerable<PipelineTaskViewModel> tasks, BasicData item)
        {
            tasks = tasks.Where(t => t.CallWhen == CallOptions.OnUpdating);
            return await InvokeWebHook(tasks, item);
        } 
        #endregion
        #region WebHookCaller
        private async Task<TaskCallbackResult> InvokeWebHook(IEnumerable<PipelineTaskViewModel> tasks, BasicData item)
        {
            foreach (var task in tasks)
            {

                //Convert to jsonContent
                var jsoncItem = JsonConvert.SerializeObject(item);
                using (var httpContent = new StringContent(jsoncItem, Encoding.UTF8, "application/json"))
                {
                    using (var response = await _httpClient.PostAsync(task.PayLoad, httpContent))
                    {
                        //Cleare task information
                        if (response.IsSuccessStatusCode)
                        {

                            _taskResult.TaskInfromation.Add(new TaskInfromation
                            {
                                StatusCode = (int)response.StatusCode,
                                Message = "Succeeded",
                                TaskID = task.TaskID
                            });
                            _taskResult.Item = JsonConvert.DeserializeObject<BasicData>(await response.Content.ReadAsStringAsync());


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
        #endregion
        

        public void ClearTask()
        {
            _taskResult.TaskInfromation.Clear();
            _taskResult.Item = null;
        }
    }
}
