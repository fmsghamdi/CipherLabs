using CL.ActiveEngine.Core.Data;
using CL.ActiveEngine.Core.Models.Pipeline;
using CL.ActiveEngine.Workflow.ADSync.Services;
using CL.Entity.SyncAD;
using CL.Entity.SyncAD.Hooks;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;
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
        public async Task<TaskCallbackResult> GetInsertedADTasksAsync(PipelineTaskViewModel task, ADItem item)
        {

            return await InvokePostWebHook(task, item);
        }

        public async Task<TaskCallbackResult> GetInsertingTasksAsync(IEnumerable<PipelineTaskViewModel> tasks, string itemID, List<Item> item)
        {
            //Start mapping
            WebHookItem dataItem = new WebHookItem();
            dataItem.ItemID = itemID; /*item.ItemID;*/
            dataItem.Items = item;
            //dataItem.Items = item.Items.Select(t => new Item
            //{
            //    AttributeName = t.AttributeName,
            //    ItemName = t.ItemName,
            //    ItemValue = t.ColumnValue,
            //    Columns = t.GetItems().Select(c => new Column { ColumnName = c.Key, ColumnValue = c.Value })
            //}).ToList();
            tasks = tasks.Where(t => t.CallWhen == CallOptions.OnInserting);
            return await InvokeWebHook(tasks, dataItem);
        }
        #endregion



        #region UpdateTask
        public async Task<TaskCallbackResult> GetUpdatedADTasksAsync(PipelineTaskViewModel task, ADItem item)
        {

            return await InvokePostWebHook(task, item);
        }

        public async Task<TaskCallbackResult> GetUpdatingTasksAsync(IEnumerable<PipelineTaskViewModel> tasks, string itemID, List<Item> item)
        {
            tasks = tasks.Where(t => t.CallWhen == CallOptions.OnUpdating);
            //Start mapping
            WebHookItem dataItem = new WebHookItem();
            dataItem.ItemID = itemID;
            //dataItem.Items = item.Items.Select(t => new Item
            //{
            //    AttributeName = t.AttributeName,
            //    ItemName = t.ItemName,
            //    ItemValue = t.ColumnValue,
            //    Columns = t.GetItems().Select(c => new Column { ColumnName = c.Key, ColumnValue = c.Value })
            //}).ToList();
            dataItem.Items = item;
            return await InvokeWebHook(tasks, dataItem);
        }
        #endregion
        #region WebHookCaller
        private async Task<TaskCallbackResult> InvokeWebHook(IEnumerable<PipelineTaskViewModel> tasks, WebHookItem item)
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


                            if (response.IsSuccessStatusCode)
                            {
                                string message = string.Empty;
                                _taskResult.CallbackItem = JsonConvert.DeserializeObject<WebHookItem>(await response.Content.ReadAsStringAsync(),
                                    new JsonSerializerSettings
                                    {
                                        Error = delegate (object sender, ErrorEventArgs args)
                                         {
                                             message = args.ErrorContext.Error.Message;
                                             args.ErrorContext.Handled = true;
                                         }
                                    });
                                var info = new TaskInfromation();
                                info.StatusCode = (int)response.StatusCode;

                                if (_taskResult.CallbackItem == null)
                                {
                                    info.hasError = true;
                                    if (string.IsNullOrEmpty(message))
                                    {
                                        info.Message = "Data is undefined when accessing the returned data.";
                                    }
                                    else
                                        info.Message = message; //error form Json Seriliezer
                                }
                                else
                                    info.Message = _taskResult.CallbackItem.Message;

                                info.TaskID = task.TaskID;
                                info.Duration = string.Format("{0:00}:{1:00}:{2:00}.{3:00}", timeSpan.Hours, timeSpan.Minutes, timeSpan.Seconds, timeSpan.Milliseconds / 10);
                                _taskResult.TaskInfromation.Add(info);

                            }
                            else
                            {
                                var info = new TaskInfromation();
                                _taskResult.CallbackItem = JsonConvert.DeserializeObject<WebHookItem>(await response.Content.ReadAsStringAsync(), new JsonSerializerSettings
                                {
                                    Error = delegate (object sender, ErrorEventArgs args)
                                    {
                                        info.Message = args.ErrorContext.Error.Message;
                                        args.ErrorContext.Handled = true;
                                    }
                                });
                                //Exist task if there is error


                                info.StatusCode = (int)response.StatusCode;
                                info.Message = _taskResult.CallbackItem != null ? _taskResult.CallbackItem.Message : string.Empty;
                                info.hasError = true;
                                info.TaskID = task.TaskID;
                                info.Duration = string.Format("{0:00}:{1:00}:{2:00}.{3:00}", timeSpan.Hours, timeSpan.Minutes, timeSpan.Seconds, timeSpan.Milliseconds / 10);


                                _taskResult.TaskInfromation.Add(info);
                                break;

                            }
                        }
                    }
                    catch (HttpRequestException ex)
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

        private async Task<TaskCallbackResult> InvokePostWebHook(PipelineTaskViewModel task, ADItem item = null, OfficeItem officeItem = null)
        {

            //Convert to jsonContent
            var jsoncItem=string.Empty;
            if (item != null)
                jsoncItem = JsonConvert.SerializeObject(item);
            else
                jsoncItem = JsonConvert.SerializeObject(officeItem);
            using (var httpContent = new StringContent(jsoncItem, Encoding.UTF8, "application/json"))
            {
                stopwatch.Start();
                var timeSpan = stopwatch.Elapsed;
                try
                {
                    using (var response = await _httpClient.PostAsync(task.PayLoad, httpContent))
                    {
                        stopwatch.Stop();

                        string message = string.Empty;
                        var content = await response.Content.ReadAsStringAsync();
                        _taskResult.CallbackItem = JsonConvert.DeserializeObject<WebHookItem>(content, new JsonSerializerSettings
                        {
                            Error = delegate (object sender, ErrorEventArgs args)
                              {
                                  message = args.ErrorContext.Error.Message;
                                  args.ErrorContext.Handled = true;
                              }
                        });
                        if (response.IsSuccessStatusCode)
                        {

                            var taskInfo = new TaskInfromation();
                            taskInfo.StatusCode = (int)response.StatusCode;
                            taskInfo.TaskID = task.TaskID;
                            taskInfo.Duration = string.Format("{0:00}:{1:00}:{2:00}.{3:00}", timeSpan.Hours, timeSpan.Minutes, timeSpan.Seconds, timeSpan.Milliseconds / 10);
                            if (_taskResult.CallbackItem == null)
                            {
                                if (string.IsNullOrEmpty(message))
                                {
                                    taskInfo.Message = "Data is undefined when accessing the returned data.";
                                }
                                else
                                {
                                    taskInfo.Message = message;
                                }
                                taskInfo.hasError = true;
                            }
                            else
                                taskInfo.Message = _taskResult.CallbackItem.Message;
                            _taskResult.TaskInfromation.Add(taskInfo);

                        }
                        else
                        {
                            //Exist task if there is error
                            var taskInfo = new TaskInfromation();
                            taskInfo.StatusCode = (int)response.StatusCode;
                            if (_taskResult.CallbackItem == null)
                            {
                                if (string.IsNullOrEmpty(message))
                                {
                                    taskInfo.Message = "";
                                }
                                else
                                    taskInfo.Message = message;
                            }
                            else
                                taskInfo.Message = _taskResult.CallbackItem.Message;

                            taskInfo.hasError = true;
                            taskInfo.TaskID = task.TaskID;
                            taskInfo.Duration = string.Format("{0:00}:{1:00}:{2:00}.{3:00}", timeSpan.Hours, timeSpan.Minutes, timeSpan.Seconds, timeSpan.Milliseconds / 10);
                            _taskResult.TaskInfromation.Add(taskInfo);

                        }
                    }
                }
                catch (HttpRequestException ex)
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
            _taskResult.CallbackItem = null;
        }

        public async Task<TaskCallbackResult> GetInsertedOfficeTasksAsync(PipelineTaskViewModel task, OfficeItem item)
        {
            return await InvokePostWebHook(task, officeItem: item);
        }

        public async Task<TaskCallbackResult> GetUpdatedOfficeTasksAsync(PipelineTaskViewModel task, OfficeItem item)
        {
            return await InvokePostWebHook(task,officeItem: item);
        }
    }
}
