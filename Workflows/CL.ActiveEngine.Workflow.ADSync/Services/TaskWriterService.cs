using CL.ActiveEngine.Core.Data;
using CL.ActiveEngine.Core.Models.Pipeline;
using CL.ActiveEngine.Workflow.ADSync.Services;
using CL.Entity.SyncAD;
using CL.Entity.SyncAD.Hooks;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Diagnostics;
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
        private readonly Stopwatch stopwatch;
        public TaskWriterService(HttpClient httpClient)
        {
            _httpClient = httpClient;
            _taskResult = new TaskCallbackResult();
            stopwatch = new Stopwatch();
        }

        #region NewTask
        public async Task<TaskCallbackResult> GetInsertedTasksAsync(PipelineTaskViewModel task, ADItem item)
        {

            return await InvokePostWebHook(task, item);
        }

        public async Task<TaskCallbackResult> GetInsertingTasksAsync(IEnumerable<PipelineTaskViewModel> tasks, BasicData item)
        {
            //Start mapping
            PreDataItem dataItem = new PreDataItem();
            dataItem.ItemID = item.ItemID;
            dataItem.Items = item.Items.Select(t => new Item
            {
                AttributeName = t.AttributeName,
                ItemName = t.ItemName,
                ItemValue = t.ColumnValue,
                Columns = t.GetItems().Select(c => new Column { ColumnName = c.Key, ColumnValue = c.Value })
            }).ToList();
            tasks = tasks.Where(t => t.CallWhen == CallOptions.OnInserting);
            return await InvokeWebHook(tasks, dataItem);
        }
        #endregion



        #region UpdateTask
        public async Task<TaskCallbackResult> GetUpdatedTasksAsync(PipelineTaskViewModel task, ADItem item)
        {

            return await InvokePostWebHook(task, item);
        }

        public async Task<TaskCallbackResult> GetUpdatingTasksAsync(IEnumerable<PipelineTaskViewModel> tasks, BasicData item)
        {
            tasks = tasks.Where(t => t.CallWhen == CallOptions.OnUpdating);
            //Start mapping
            PreDataItem dataItem = new PreDataItem();
            dataItem.ItemID = item.ItemID;
            dataItem.Items = item.Items.Select(t => new Item
            {
                AttributeName = t.AttributeName,
                ItemName = t.ItemName,
                ItemValue = t.ColumnValue,
                Columns = t.GetItems().Select(c => new Column { ColumnName = c.Key, ColumnValue = c.Value })
            }).ToList();
            return await InvokeWebHook(tasks, dataItem);
        }
        #endregion
        #region WebHookCaller
        private async Task<TaskCallbackResult> InvokeWebHook(IEnumerable<PipelineTaskViewModel> tasks, PreDataItem item)
        {
            foreach (var task in tasks)
            {

                //Convert to jsonContent
                var jsoncItem = JsonConvert.SerializeObject(item);
                using (var httpContent = new StringContent(jsoncItem, Encoding.UTF8, "application/json"))
                {
                    stopwatch.Start();
                    var timeSpan = stopwatch.Elapsed;
                    try
                    {
                        using (var response = await _httpClient.PostAsync(task.PayLoad, httpContent))
                        {
                            stopwatch.Stop();
                            
                            _taskResult.Item = JsonConvert.DeserializeObject<PreDataResult>(await response.Content.ReadAsStringAsync());
                            if (response.IsSuccessStatusCode)
                            {
                                _taskResult.TaskInfromation.Add(new TaskInfromation
                                {
                                    StatusCode = (int)response.StatusCode,
                                    Message = _taskResult.Item.Message,
                                    TaskID = task.TaskID,
                                    Duration = string.Format("{0:00}:{1:00}:{2:00}.{3:00}", timeSpan.Hours, timeSpan.Minutes, timeSpan.Seconds, timeSpan.Milliseconds / 10)
                                });

                            }
                            else
                            {
                                //Exist task if there is error
                                _taskResult.TaskInfromation.Add(new TaskInfromation
                                {
                                    StatusCode = (int)response.StatusCode,
                                    Message = _taskResult.Item.Message,
                                    hasError = true,
                                    TaskID = task.TaskID,
                                    Duration = string.Format("{0:00}:{1:00}:{2:00}.{3:00}", timeSpan.Hours, timeSpan.Minutes, timeSpan.Seconds, timeSpan.Milliseconds / 10)
                                });
                                _taskResult.Item = JsonConvert.DeserializeObject<PreDataResult>(await response.Content.ReadAsStringAsync());
                                break;

                            }
                        }
                    }
                    catch(HttpRequestException ex)
                    {
                        _taskResult.TaskInfromation.Add(new TaskInfromation
                        {
                            hasError = true,
                            Message = ex.Message,
                            TaskID = task.TaskID,
                            Duration = string.Format("{0:00}:{1:00}:{2:00}.{3:00}", timeSpan.Hours, timeSpan.Minutes, timeSpan.Seconds, timeSpan.Milliseconds / 10)
                        });
                    }
                }

            }
            return _taskResult;
        }

        private async Task<TaskCallbackResult> InvokePostWebHook(PipelineTaskViewModel task, ADItem item)
        {

            //Convert to jsonContent
            var jsoncItem = JsonConvert.SerializeObject(item);
            using (var httpContent = new StringContent(jsoncItem, Encoding.UTF8, "application/json"))
            {
                stopwatch.Start();
                var timeSpan = stopwatch.Elapsed;
                try
                {
                    using (var response = await _httpClient.PostAsync(task.PayLoad, httpContent))
                    {
                        stopwatch.Stop();


                        var content = await response.Content.ReadAsStringAsync();
                        _taskResult.ADItem = JsonConvert.DeserializeObject<PostDataResult>(content);
                        if (response.IsSuccessStatusCode)
                        {

                            _taskResult.TaskInfromation.Add(new TaskInfromation
                            {
                                StatusCode = (int)response.StatusCode,
                                Message = _taskResult.ADItem.Message,
                                TaskID = task.TaskID,
                                Duration = string.Format("{0:00}:{1:00}:{2:00}.{3:00}", timeSpan.Hours, timeSpan.Minutes, timeSpan.Seconds, timeSpan.Milliseconds / 10)
                            });
                        }
                        else
                        {
                            //Exist task if there is error
                            _taskResult.TaskInfromation.Add(new TaskInfromation
                            {
                                StatusCode = (int)response.StatusCode,
                                Message = _taskResult.ADItem.Message,
                                hasError = true,
                                TaskID = task.TaskID,
                                Duration = string.Format("{0:00}:{1:00}:{2:00}.{3:00}", timeSpan.Hours, timeSpan.Minutes, timeSpan.Seconds, timeSpan.Milliseconds / 10)
                            });
                            _taskResult.ADItem = _taskResult.ADItem;

                        }
                    }
                }
                catch(HttpRequestException ex)
                {
                    _taskResult.TaskInfromation.Add(new TaskInfromation
                    {
                        hasError = true,
                        Message = ex.Message,
                        TaskID = task.TaskID,
                        Duration = string.Format("{0:00}:{1:00}:{2:00}.{3:00}", timeSpan.Hours, timeSpan.Minutes, timeSpan.Seconds, timeSpan.Milliseconds / 10)
                    });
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
