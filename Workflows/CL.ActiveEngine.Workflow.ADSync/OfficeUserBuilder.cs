using CL.ActiveEngine.AD.Jobs.Queues;
using CL.ActiveEngine.Core.Data;
using CL.ActiveEngine.Core.Data.Automation;
using CL.ActiveEngine.Core.Models;
using CL.ActiveEngine.Core.Models.Pipeline;
using CL.ActiveEngine.Core.ViewModel;
using CL.ActiveEngine.Workflow.ADSync.Services;
using CL.Entity.SyncAD;
using CL.Entity.SyncAD.Hooks;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Graph;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using CallOptions = CL.ActiveEngine.Core.Models.Pipeline.CallOptions;

namespace CL.ActiveEngine.Workflow.ADSync
{
    public class OfficeUserBuilder
    {
        TaskManager taskManager;
        User user;
        OrgContact contact;
        string userPrincipalName = "userprincipalname";
        string contactMail = "mail";
        string emailID;
        bool userUpdate = false;
        public async Task CreateUserAsync(Dictionary<string, BasicData> mapperList,
            GraphServiceClient graphClient,
            ActiveContext context,
            SyncTransaction syncTransaction,
           ITaskService taskService,
            IBackgroundTaskQueue taskQueue,
            IServiceProvider services)
        {

            //Load tasks from task manager
            taskManager = new TaskManager(context);
            var taskReader = taskManager.GetTaskReader();

            var taskList = await taskReader.GetPipelingTask(syncTransaction.SyncDriverID);
            //Load task writer service

            try
            {


                foreach (KeyValuePair<string, BasicData> mapKey in mapperList)
                {
                    //Clear task list result to prevent duplication
                    taskService.ClearTask();
                    var basicData = mapKey.Value;
                    basicData.ItemID = mapKey.Key;
                    emailID = basicData.Items.Where(i => i.AttributeName.ToLower() == userPrincipalName)
                        .Select(s => s.ColumnValue).FirstOrDefault();

                    var userFilter = await graphClient.Users.Request()
                         .Filter($"{userPrincipalName} eq '{emailID}'")
                         .GetAsync();

                    if (userFilter.Count() > 0)
                        user = userFilter[0];
                    //Grouping itemlist
                    var itemlist = basicData.Items
                                    .Select(i => new Item
                                    {
                                        AttributeName = i.AttributeName,
                                        AttributeValue = i.AttributeValue,
                                        ItemName = i.ItemName,
                                        ItemValue = i.ColumnValue.ToString(),
                                        Columns = i.GetItems().Select(c => new Column
                                        {
                                            ColumnName = c.Key,
                                            ColumnValue = c.Value
                                        })
                                    }).ToList();
                    if (user == null) //mean we need to create otherwise just update it
                    {

                        try
                        {
                            //run task
                            var startDateTask = DateTime.Now;

                            var taskResult = await taskService.GetInsertingTasksAsync(taskList, mapKey.Key, itemlist);
                            if (taskResult.TaskInfromation.Where(t => t.hasError).Count() > 0)
                            {
                                //Now Log the pre task output
                                LogTask(context, syncTransaction, basicData, taskResult);
                                UpdateLogsAsync(context, syncTransaction.SyncTransactionID, mapKey.Key, ActionTypeOption.Pipeline
                                        , message: "Error occured at pipeline tasks");
                                //Exit iteration
                                continue;
                            }
                            //Log task if successfuly
                            LogTask(context, syncTransaction, basicData, taskResult);

                            if (taskResult.TaskInfromation.Count() > 0)
                            {
                                itemlist = taskResult.Item.DataItem.Items.ToList();
                            }
                            else
                            {
                                itemlist = basicData.Items
                                    .Select(i => new Item
                                    {
                                        AttributeName = i.AttributeName,
                                        ItemName = i.ItemName,
                                        ItemValue = i.ColumnValue.ToString()
                                    }).ToList();

                            }

                            //foreach (var item in itemlist)
                            //{  }
                            //To Do ::: CReate Code
                            var user = BuildOfficeUser(itemlist);
                            //Set extra option of user
                            user.AccountEnabled = true;
                            user.MailNickname = "Synk-User"; //user.DisplayName.Replace(' ').Replace('-'); //Need to verifiy
                            user.PasswordProfile = new PasswordProfile
                            {
                                ForceChangePasswordNextSignIn = false,
                                Password = basicData.Password
                            };
                            //AssignedLicense license = new AssignedLicense();
                            //license.SkuId = new Guid("94763226-9b3c-4e75-a931-5c89701abe66");
                            //license.l
                            //var licenseList = new List<AssignedLicense>();
                            //licenseList.Add(license);
                            //// user.AssignedLicenses = licenseList;
                            //Save user to office 365;
                            var createdUser = await graphClient
                                .Users
                                .Request()
                                .AddAsync(user);
                            //createdUser = await graphClient.Users[createdUser.Id]
                            //         .AssignLicense(licenseList, new List<Guid>())
                            //         .Request()
                            //         .PostAsync();
                            //Added background service after check if there is an exist service
                            if (taskList.Where(t => t.CallWhen == CallOptions.OnInserted).Count() > 0)
                            {   //Log Async Job for pipeline if exist only inserted
                                var insertedTasks = taskList.Where(t => t.CallWhen == CallOptions.OnInserted).ToList();
                                QueueItem(insertedTasks, taskQueue, services, user.UserPrincipalName, syncTransaction.SyncDriverID);



                                UpdateLogsAsync(context, syncTransaction.SyncTransactionID, mapKey.Key, ActionTypeOption.Create);

                            }
                        }
                        catch (Exception ex)
                        {

                            UpdateLogsAsync(context, syncTransaction.SyncTransactionID, mapKey.Key, ActionTypeOption.Error, exception: ex);
                        }
                    }
                    else
                    {
                        //1- Get data reflection
                        var props = user.GetType()
                            .GetProperties(BindingFlags.Public | BindingFlags.Instance)
                            .Select(prop => new
                            {
                                prop.Name,
                                Value = prop.GetValue(user)
                            }).ToList();
                        //2-Get loop through items
                        List<ItemSuccessResultViewModel> itemResult = new List<ItemSuccessResultViewModel>();
                        foreach (var item in itemlist)
                        {
                            var prop = props.Where(p => p.Name.ToLower() == item.AttributeName.ToLower()).FirstOrDefault();
                            if (prop.Value == null && item.ItemValue != null) //Mean update happend
                            {
                                userUpdate = true;
                                itemResult.Add(new ItemSuccessResultViewModel
                                {
                                    AttributeName = item.AttributeName,
                                    OldAttributeValue = null,
                                    NewAttributeValue = item.ItemValue
                                });
                            }
                            if (prop.Value.ToString().ToLower() != item.ItemValue.ToLower())
                            {
                                userUpdate = true;
                                itemResult.Add(new ItemSuccessResultViewModel
                                {
                                    AttributeName = item.AttributeName,
                                    OldAttributeValue = prop.Value.ToString(),
                                    NewAttributeValue = item.ItemValue
                                });
                            }
                        }
                        //Check if userupdated
                        if (!userUpdate)
                            continue; //Exist the current itration
                                      //Resume processing

                        //Call updating 
                        var taskResult = await taskService.GetUpdatingTasksAsync(taskList, mapKey.Key, itemlist);
                        if (taskResult.TaskInfromation.Where(t => t.hasError).Count() > 0)
                        {
                            LogTask(context, syncTransaction, basicData, taskResult);
                            UpdateLogsAsync(context, syncTransaction.SyncTransactionID, mapKey.Key, ActionTypeOption.Pipeline
                                    , message: "Error occured at pipeline tasks");
                            //Exit iteration
                            continue;
                        }
                        //Log pipeline task 
                        LogTask(context, syncTransaction, basicData, taskResult);

                        //Check if there is a hook exist for updating
                        if (taskResult.TaskInfromation.Count() > 0)
                        {
                            itemlist.Clear();//clear the old values
                            itemlist = taskResult.Item.DataItem.Items.ToList();
                        }
                        //Save the values
                        user = BuildOfficeUser(itemlist);
                        //remove user princile name
                        user.UserPrincipalName = null;
                        emailID = itemlist.Where(item => item.AttributeName.ToLower() == userPrincipalName)
                            .Select(item => item.ItemValue).FirstOrDefault();
                        //Update user on office 365
                        await graphClient.Users[emailID]
                            .Request()
                            .UpdateAsync(user);

                        //Run the background process
                        if (taskList.Where(t => t.CallWhen == CallOptions.OnUpdated).Count() > 0)
                        {  //Queue the task only update
                            var updateTasks = taskList.Where(t => t.CallWhen == CallOptions.OnUpdated).ToList();
                            QueueItem(updateTasks, taskQueue, services, user.UserPrincipalName, syncTransaction.SyncDriverID);
                        }
                    }

                }
            }
            catch (Exception ex)
            {

                UpdateLogsAsync(context, syncTransaction.SyncTransactionID, "0", ActionTypeOption.Error, exception: ex);
            }
        }

        public async Task CreateContactAsync(Dictionary<string, BasicData> mapperList,
           GraphServiceClient graphClient,
           ActiveContext context,
           SyncTransaction syncTransaction,
            ITaskService taskService,
           IBackgroundTaskQueue taskQueue,
           IServiceProvider services)
        {

            //Load tasks from task manager
            taskManager = new TaskManager(context);
            var taskReader = taskManager.GetTaskReader();

            var taskList = await taskReader.GetPipelingTask(syncTransaction.SyncDriverID);
            //Load task writer service

            try
            {


                foreach (KeyValuePair<string, BasicData> mapKey in mapperList)
                {
                    //Clear task list result to prevent duplication
                    taskService.ClearTask();
                    var basicData = mapKey.Value;
                    basicData.ItemID = mapKey.Key;
                    emailID = basicData.Items.Where(i => i.AttributeName.ToLower() == contactMail)
                        .Select(s => s.ColumnValue).FirstOrDefault();

                    var userFilter = await graphClient.Contacts.Request()
                         .Filter($"startswith(mail, '{emailID}')")
                         .GetAsync();
                    var contacts = new Contact
                    {
                        GivenName = "Naji",
                        Surname = "Ahmed",
                        EmailAddresses = new List<EmailAddress>()
                    {
                    new EmailAddress
                    {
                        Address = "amd.naji@outlook.com",
                        Name = "Ahmed Naji"
                    }
                        },
                        BusinessPhones = new List<String>()
                        {
                            "966557758745"
                        }
                    };

                  var xx=  await graphClient.Users["ahmed@thecipherlabs.com"].Contacts
                        .Request()
                        .AddAsync(contacts);
                    if (userFilter.Count() > 0)
                        contact = userFilter[0];
                    //Grouping itemlist
                    var itemlist = basicData.Items
                                    .Select(i => new Item
                                    {
                                        AttributeName = i.AttributeName,
                                        AttributeValue = i.AttributeValue,
                                        ItemName = i.ItemName,
                                        ItemValue = i.ColumnValue.ToString(),
                                        Columns = i.GetItems().Select(c => new Column
                                        {
                                            ColumnName = c.Key,
                                            ColumnValue = c.Value
                                        })
                                    }).ToList();
                    if (contact == null) //mean we need to create otherwise just update it
                    {

                        try
                        {
                            //run task
                            var startDateTask = DateTime.Now;

                            var taskResult = await taskService.GetInsertingTasksAsync(taskList, mapKey.Key, itemlist);
                            if (taskResult.TaskInfromation.Where(t => t.hasError).Count() > 0)
                            {
                                //Now Log the pre task output
                                LogTask(context, syncTransaction, basicData, taskResult);
                                UpdateLogsAsync(context, syncTransaction.SyncTransactionID, mapKey.Key, ActionTypeOption.Pipeline
                                        , message: "Error occured at pipeline tasks");
                                //Exit iteration
                                continue;
                            }
                            //Log task if successfuly
                            LogTask(context, syncTransaction, basicData, taskResult);

                            if (taskResult.TaskInfromation.Count() > 0)
                            {
                                itemlist = taskResult.Item.DataItem.Items.ToList();
                            }
                            else
                            {
                                itemlist = basicData.Items
                                    .Select(i => new Item
                                    {
                                        AttributeName = i.AttributeName,
                                        ItemName = i.ItemName,
                                        ItemValue = i.ColumnValue.ToString()
                                    }).ToList();

                            }

                            //foreach (var item in itemlist)
                            //{  }
                            //To Do ::: CReate Code
                            //var user = BuildOfficeUser(itemlist);
                            ////Set extra option of user
                            //user.AccountEnabled = true;
                            //user.MailNickname = "Synk-User"; //user.DisplayName.Replace(' ').Replace('-'); //Need to verifiy
                            //user.PasswordProfile = new PasswordProfile
                            //{
                            //    ForceChangePasswordNextSignIn = false,
                            //    Password = basicData.Password
                            //};
                            //AssignedLicense license = new AssignedLicense();
                            //license.SkuId = new Guid("94763226-9b3c-4e75-a931-5c89701abe66");
                            //license.l
                            //var licenseList = new List<AssignedLicense>();
                            //licenseList.Add(license);
                            //// user.AssignedLicenses = licenseList;
                            //Save user to office 365;                          
                            contact = new OrgContact();
                            contact.Mail = emailID;
                            var createdUser = await graphClient
                               .Contacts
                                .Request()
                                .AddAsync(contact);
                            //createdUser = await graphClient.Users[createdUser.Id]
                            //         .AssignLicense(licenseList, new List<Guid>())
                            //         .Request()
                            //         .PostAsync();
                            //Added background service after check if there is an exist service
                            if (taskList.Where(t => t.CallWhen == CallOptions.OnInserted).Count() > 0)
                            {   //Log Async Job for pipeline if exist only inserted
                                var insertedTasks = taskList.Where(t => t.CallWhen == CallOptions.OnInserted).ToList();
                                QueueItem(insertedTasks, taskQueue, services, user.UserPrincipalName, syncTransaction.SyncDriverID);



                                UpdateLogsAsync(context, syncTransaction.SyncTransactionID, mapKey.Key, ActionTypeOption.Create);

                            }
                        }
                        catch (Exception ex)
                        {

                            UpdateLogsAsync(context, syncTransaction.SyncTransactionID, mapKey.Key, ActionTypeOption.Error, exception: ex);
                        }
                    }
                    else
                    {
                        //1- Get data reflection
                        var props = user.GetType()
                            .GetProperties(BindingFlags.Public | BindingFlags.Instance)
                            .Select(prop => new
                            {
                                prop.Name,
                                Value = prop.GetValue(user)
                            }).ToList();
                        //2-Get loop through items
                        List<ItemSuccessResultViewModel> itemResult = new List<ItemSuccessResultViewModel>();
                        foreach (var item in itemlist)
                        {
                            var prop = props.Where(p => p.Name.ToLower() == item.AttributeName.ToLower()).FirstOrDefault();
                            if (prop.Value == null && item.ItemValue != null) //Mean update happend
                            {
                                userUpdate = true;
                                itemResult.Add(new ItemSuccessResultViewModel
                                {
                                    AttributeName = item.AttributeName,
                                    OldAttributeValue = null,
                                    NewAttributeValue = item.ItemValue
                                });
                            }
                            if (prop.Value.ToString().ToLower() != item.ItemValue.ToLower())
                            {
                                userUpdate = true;
                                itemResult.Add(new ItemSuccessResultViewModel
                                {
                                    AttributeName = item.AttributeName,
                                    OldAttributeValue = prop.Value.ToString(),
                                    NewAttributeValue = item.ItemValue
                                });
                            }
                        }
                        //Check if userupdated
                        if (!userUpdate)
                            continue; //Exist the current itration
                                      //Resume processing

                        //Call updating 
                        var taskResult = await taskService.GetUpdatingTasksAsync(taskList, mapKey.Key, itemlist);
                        if (taskResult.TaskInfromation.Where(t => t.hasError).Count() > 0)
                        {
                            LogTask(context, syncTransaction, basicData, taskResult);
                            UpdateLogsAsync(context, syncTransaction.SyncTransactionID, mapKey.Key, ActionTypeOption.Pipeline
                                    , message: "Error occured at pipeline tasks");
                            //Exit iteration
                            continue;
                        }
                        //Log pipeline task 
                        LogTask(context, syncTransaction, basicData, taskResult);

                        //Check if there is a hook exist for updating
                        if (taskResult.TaskInfromation.Count() > 0)
                        {
                            itemlist.Clear();//clear the old values
                            itemlist = taskResult.Item.DataItem.Items.ToList();
                        }
                        //Save the values
                        user = BuildOfficeUser(itemlist);
                        //remove user princile name
                        user.UserPrincipalName = null;
                        emailID = itemlist.Where(item => item.AttributeName.ToLower() == userPrincipalName)
                            .Select(item => item.ItemValue).FirstOrDefault();
                        //Update user on office 365
                        await graphClient.Users[emailID]
                            .Request()
                            .UpdateAsync(user);

                        //Run the background process
                        if (taskList.Where(t => t.CallWhen == CallOptions.OnUpdated).Count() > 0)
                        {  //Queue the task only update
                            var updateTasks = taskList.Where(t => t.CallWhen == CallOptions.OnUpdated).ToList();
                            QueueItem(updateTasks, taskQueue, services, user.UserPrincipalName, syncTransaction.SyncDriverID);
                        }
                    }

                }
            }
            catch (Exception ex)
            {

                UpdateLogsAsync(context, syncTransaction.SyncTransactionID, "0", ActionTypeOption.Error, exception: ex);
            }
        }

        private User BuildOfficeUser(List<Item> itemlist)
        {
            int seq = 0;
            StringBuilder jsonBuilder = new StringBuilder();
            jsonBuilder.Append("{");
            bool otherMails = false;//wrong
            var otherMailsData = new List<string>(); //wrong
            for (int i = 0; i < itemlist.Count(); i++)
            {
                if (itemlist[i].AttributeName.ToLower() == "othermails")

                {
                    otherMails = true;
                    otherMailsData.Add(itemlist[i].ItemValue);
                }
                else
                    jsonBuilder.Append($"'{itemlist[i].AttributeName}':'{itemlist[i].ItemValue}'");
                if (seq < itemlist.Count() - 1) //Check if reach to last item or not
                    jsonBuilder.Append(",");
                seq++;
            }
            jsonBuilder.Append("}");
            var user = JsonConvert.DeserializeObject<User>(jsonBuilder.ToString());
            if (otherMails)
                user.OtherMails = otherMailsData;
            return user;
        }
        private void QueueItem(IEnumerable<PipelineTaskViewModel> tasks, IBackgroundTaskQueue taskQueue, IServiceProvider services, string upn, int driverID)
        {
            taskQueue.QueueBackgroundWorkItem(async token =>
            {

                using (var scope = services.CreateScope())
                {
                    var scopedServices = scope.ServiceProvider;
                    var db = scopedServices.GetRequiredService<ActiveContext>();
                    foreach (var task in tasks)
                    {
                        db.PipelineTaskQueues.Add(new PipelineTaskQueue
                        {

                            ItemID = upn,
                            PipelineTaskID = task.TaskID,
                            CreatedAt = DateTime.Now,
                            QueueStatus = 0,
                            SyncDriverID = driverID
                        });
                    }
                    await db.SaveChangesAsync();
                }

            });
        }

        private static void LogTask(ActiveContext context, SyncTransaction syncTransaction, BasicData basicData, TaskCallbackResult taskResult)
        {

            foreach (var task in taskResult.TaskInfromation)
            {
                context.PipelineTaskOutputs.Add(new PipelineTaskOutput
                {
                    CreateAt = DateTime.Now,
                    Duration = task.Duration,
                    ItemID = basicData.ItemID,
                    PipelineTaskID = task.TaskID,
                    Body = JsonConvert.SerializeObject(basicData),
                    TaskStatus = task.hasError ? TaskStatusOption.Error : TaskStatusOption.Success,
                    Message = task.Message,

                }); ;
            }
        }

        private void UpdateLogsAsync(ActiveContext context, int transactionID, string key, ActionTypeOption actionType, DateTime? cratedAt = null, Exception exception = null, string message = null, Dictionary<string, object> userData = null)
        {

            if (exception != null)
                context.SyncLogs.Add(new SyncLog
                {
                    Exception = exception.Message,
                    CreateAt = DateTime.Now,
                    ActionType = ActionTypeOption.Error,
                    SyncTransactionID = transactionID,
                    ItemID = key
                });
            //.Error(exception, "Error Occured at {Time} while sync item with this information {ItemID} {ActionType} {ParentID}",
            //cratedAt ?? DateTime.Now, key, actionType, transactionID);
            else
            {
                context.SyncLogs.Add(new SyncLog
                {
                    CreateAt = DateTime.Now,
                    Message = message ?? "Item Successfully Synced ",
                    ActionType = actionType,
                    ItemID = key,
                    SyncTransactionID = transactionID,
                    Data = userData != null ? JsonConvert.SerializeObject(userData) : null
                });

            }
        }
    }
}
