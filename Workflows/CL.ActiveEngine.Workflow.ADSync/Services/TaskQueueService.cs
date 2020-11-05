using CL.ActiveEngine.Core.Data;
using CL.ActiveEngine.Core.Models.Pipeline;
using CL.ActiveEngine.Core.Models.Synchronize;
using CL.Entity.SyncAD;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.DirectoryServices;
using System.DirectoryServices.AccountManagement;
using System.DirectoryServices.ActiveDirectory;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace CL.ActiveEngine.Workflow.ADSync.Services
{
    public class TaskQueueService : IQueueService
    {
        private readonly ITaskService _taskService;
        private readonly ActiveContext _context;
        public TaskQueueService(ITaskService taskService, ActiveContext context)
        {
            _taskService = taskService;
            _context = context;
        }
        public async Task DeQueueItemAsync()
        {

            int pageSize = 100;
            int total = await _context.PipelineTaskQueues
                .Where(t => (t.QueueStatus == TaskStatusOption.New || t.QueueStatus == TaskStatusOption.Error)
                && (t.NoOfRetry == null || t.NoOfRetry <= 5) && (t.Resolve == null || !t.Resolve.Value))
                .CountAsync();
            int totalPages = (int)Math.Ceiling(total / (double)pageSize);
            List<ActiveDirectoryData> activeDirectoryDatas = new List<ActiveDirectoryData>();
            List<ADItem> userData = new List<ADItem>();
            for (int i = 0; i < totalPages; i++)
            {
                var queueItems = await _context.PipelineTaskQueues
                    .OrderBy(t => t.CreatedAt)
                    .Skip(i * pageSize)
                    .Where(t => t.QueueStatus == TaskStatusOption.New || t.QueueStatus == TaskStatusOption.Error)
                    .Select(t => new PipelineTaskViewModel
                    {
                        ItemID = t.ItemID,
                        TaskQueueID = t.TaskQueueID,
                        CallWhen = t.PipelineTask.CallWhen,
                        ContentType = t.PipelineTask.ContentType,
                        PayLoad = t.PipelineTask.PayLoad,
                        TaskID = t.PipelineTask.PipelineTaskID,
                        PipelineID = t.PipelineTask.DefinitionID,
                        AttributeName = t.SyncDriver.ColumnAttributeMappings.Select(c => c.AttributeName),
                        SyncID = t.SyncDriverID,
                        DomainSourceOption = t.SyncDriver.DomainSourceType.Value,
                        DomainSourceID = t.SyncDriver.DomainSourceID.Value
                    })
                    .ToListAsync();
                //Start calling and get result
                //_taskService.GetInsertedTasksAsync()
                //Now we need to loop 
                //load Attribute Name 



                //// Tell the PrincipalSearcher what to search for.
                //user.EmployeeId==
                foreach (var item in queueItems)
                {
                    if (item.DomainSourceOption == DomainSourceOption.ActiveDirectory)
                    {
                        var domainSettings =await _context.DomainSettings.Where(d => d.DomainSettingID == item.DomainSourceID).FirstOrDefaultAsync();
                        PrincipalContext context = new PrincipalContext(ContextType.Domain, domainSettings.DomainName, domainSettings.DelegationAccountName, domainSettings.DelegationPassword);

                        UserPrincipal user = new UserPrincipal(context);
                        // Create a PrincipalSearcher object to perform the search.
                        PrincipalSearcher ps = new PrincipalSearcher();
                        //Clear Active Directory dictionary
                        ADItem itemData = new ADItem();
                        user.EmployeeId = item.ItemID;
                        ps.QueryFilter = user;
                        var adUser = ps.FindOne();
                        if (adUser != null)
                        {
                            var userEntry = adUser.GetUnderlyingObject() as DirectoryEntry;
                            foreach (var col in item.AttributeName)
                            {
                                ActiveDirectoryData data = new ActiveDirectoryData();
                                data.AttributeName = col;
                                data.AttributeValue = userEntry.Properties[col]?.Value;
                                activeDirectoryDatas.Add(data);
                            }
                            itemData.PrimaryKey = item.ItemID;
                            itemData.Properties = activeDirectoryDatas;

                            //Now call inserted task
                            if (item.CallWhen == CallOptions.OnInserted)
                            {
                                var result = await _taskService.GetInsertedADTasksAsync(item, itemData);
                                await LogTaskAsync(item.TaskQueueID, itemData, result);
                            }
                            else
                            {
                                var result = await _taskService.GetUpdatedADTasksAsync(item, itemData);
                                await LogTaskAsync(item.TaskQueueID, itemData, result);
                            }

                        }
                        activeDirectoryDatas.Clear();
                    }
                    else
                    {
                        var result =await _taskService.GetInsertedOfficeTasksAsync(item, new OfficeItem { UPN = item.ItemID });
                        //await LogTaskAsync(item.TaskQueueID, itemData, result);
                    }
                    //Make sure to clear the task service
                    _taskService.ClearTask();

                }
                //Now Save the logs

            }
            await _context.SaveChangesAsync();
        }
        private async Task LogTaskAsync(int taskQueueID, ADItem basicData, TaskCallbackResult taskResult)
        {

            foreach (var task in taskResult.TaskInfromation)
            {
                _context.PipelineTaskOutputs.Add(new PipelineTaskOutput
                {
                    Duration = task.Duration,
                    ItemID = basicData.PrimaryKey,
                    PipelineTaskID = task.TaskID,
                    Message = task.Message,
                    Body = JsonConvert.SerializeObject(basicData),
                    TaskStatus = task.hasError ? TaskStatusOption.Error : TaskStatusOption.Success
                }); ;
                //save the queue update
                //var taskQueueParm = new SqlParameter("@TaskQueueID", taskQueueID);
                ////
                //_context.Database.ExecuteSqlCommand("update PipelineTaskQueue set QueueStatus=1 where TaskQueueID=@TaskQueueID",taskQueueParm);
                //load task queue
                var taskQueue = await _context.PipelineTaskQueues
                    .Where(t => t.TaskQueueID == taskQueueID)
                    .FirstOrDefaultAsync();
                if (task.hasError)
                {
                    var noOfTry = taskQueue.NoOfRetry ?? 1;
                    if (noOfTry == 5)
                    {
                        taskQueue.Message = "Unable to execute task ,reached to the max number of try";
                    }
                    else
                        taskQueue.NoOfRetry = noOfTry + 1;

                    taskQueue.QueueStatus = TaskStatusOption.Error;
                    _context.Entry(taskQueue).State = EntityState.Modified;
                }
                else
                {
                    taskQueue.QueueStatus = task.hasError ? TaskStatusOption.Error : TaskStatusOption.Success;
                    _context.Entry(taskQueue).State = EntityState.Modified;
                }

            }
        }
    }

}
