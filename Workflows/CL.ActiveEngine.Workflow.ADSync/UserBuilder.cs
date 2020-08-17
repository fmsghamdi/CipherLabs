
using CL.ActiveEngine.AD.Jobs.Queues;
using CL.ActiveEngine.Core.Data;
using CL.ActiveEngine.Core.Data.Automation;
using CL.ActiveEngine.Core.DBUtility;
using CL.ActiveEngine.Core.Extensions;
using CL.ActiveEngine.Core.Models;
using CL.ActiveEngine.Core.Models.Pipeline;
using CL.ActiveEngine.Utility;
using CL.ActiveEngine.Workflow.ADSync.Services;
using CL.Entity.SyncAD;
using CL.Entity.SyncAD.Hooks;
using Microsoft.Extensions.DependencyInjection;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.DirectoryServices;
using System.DirectoryServices.AccountManagement;
using System.DirectoryServices.ActiveDirectory;
using System.Linq;
using System.Threading.Tasks;

namespace CL.ActiveEngine.Workflow.ADSync
{
    public class UserBuilder
    {
        UserPrincipal user;
        string samAccountName = string.Empty;
        string employeeID = string.Empty;
        //bool isBuilderNotNull = false;
        Dictionary<string, object> userData;
        UserValidator userValidator;
        TaskManager taskManager;

        public async Task CreateUserAsync(string OUName, Dictionary<string, BasicData> mapperList,
            ActiveContext context,
            SyncTransaction syncTransaction,
            ConstraintOption constraint, ITaskService taskService,
            IBackgroundTaskQueue taskQueue,
            IServiceProvider services,
            string serverName,
            string userName,
            string password)
        {

            //Load tasks from task manager
            taskManager = new TaskManager(context);
            var taskReader = taskManager.GetTaskReader();

            var taskList = await taskReader.GetPipelingTask(syncTransaction.SyncDriverID);
            //Load task writer service


            //if (eventBuilder != null)
            //    isBuilderNotNull = true;
            if (userValidator is null)
            {
                ActiveDirectorySchemaMapper schemaMapper = new ActiveDirectorySchemaMapper(serverName,userName,password);
                userValidator = new UserValidator(schemaMapper);
            }
            try
            {

                string container = OUName.Split('/').Last(); //OUName.Replace("LDAP://", "");//Remove the LDAP from path of container
                using (PrincipalContext principalContext = PrincipalFactory.CreatePrincipalContext(domainName: serverName, container: container, userName, password))
                {
                    //Declare EventTrigger
                    //EventTrigger trigger = default(EventTrigger);
                    var isAttributeValid = true;
                    foreach (KeyValuePair<string, BasicData> mapKey in mapperList)
                    {
                        //Clear task list result to prevent duplication
                        taskService.ClearTask();
                        var basicData = mapKey.Value;
                        basicData.ItemID = mapKey.Key;
                        //if (isBuilderNotNull) //Check if have null  value
                        //{
                        //    trigger = eventBuilder
                        //                   .SetDbMapperAd(basicData.Items)
                        //                   .SetPassword(basicData.Password)
                        //                   .Build();
                        //}
                        var employee = basicData.Items.Where(m => m.AttributeName == "employeeID").Select(m => new { m.ColumnValue }).FirstOrDefault();
                        if (employee != null)
                        {
                            user = UserManagement.FindUser(employee.ColumnValue, serverName,userName,password,true);
                            employeeID = employee.ColumnValue;
                        }
                        else
                        {
                            var commonName = basicData.Items.Where(member => member.AttributeName == "cn").Select(m => new { m.ColumnValue }).FirstOrDefault();

                            user = UserManagement.FindUser(commonName.ColumnValue,serverName,userName,password);
                            samAccountName = commonName.ColumnValue;
                        }

                        if (user == null) //mean we need to create otherwise just update it
                        {
                            userData = new Dictionary<string, object>();
                            try
                            {
                                //run task
                                var startDateTask = DateTime.Now;
                                var itemlist = basicData.Items

                                          .Select(i => new Item
                                          {
                                              AttributeName = i.AttributeName,
                                              AttributeValue = i.AttributeValue,
                                              ItemName = i.ItemName,
                                              ItemValue = i.ColumnValue.ToString(),
                                              Columns = i.GetItems().Select(c => new Column { ColumnName = c.Key, ColumnValue = c.Value })
                                          }).ToList();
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

                                //Fire Event Here before adding
                                //if (isBuilderNotNull)
                                //{

                                //    //Run OnAdding
                                //    trigger.OnAdding();
                                //    if (!trigger.EventValidate().IsEventValide)
                                //    {

                                //        UpdateLogsAsync(context, syncTransaction.SyncTransactionID, mapKey.Key, ActionTypeOption.Policy
                                //            , message: trigger.EventValidate().EventMessage);
                                //        //Exit iteration
                                //        continue;
                                //    }
                                //}
                                //Run the attribute length validation

                                //Check for mapping
                                //List<Item> itemlist;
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

                                foreach (var item in itemlist)
                                {
                                    //Now Validate the value

                                    if (item.AttributeName == "initials") //alway return 1 char
                                    {
                                        string initial = item.ItemValue;
                                        item.ItemValue = initial.TakeChar(1);
                                    }
                                    var validationResult = userValidator.ValidatAttributeLength(item.AttributeName, item.ItemValue.ToString());
                                    if (!validationResult.isValidLength)
                                    {
                                        if (constraint == ConstraintOption.PreventCreation)
                                        {

                                            isAttributeValid = false;
                                            //Log the exception

                                            UpdateLogsAsync(context, syncTransaction.SyncTransactionID, mapKey.Key, ActionTypeOption.Constraint
                                               , message: validationResult.errorMessage);
                                            //Exit the loop
                                            break;
                                        }
                                        else
                                        {
                                            item.ItemValue = userValidator.TrimAttributeValue(item.AttributeName, item.ItemValue);

                                        }
                                    }
                                }
                                if (!isAttributeValid)
                                    continue; //exist the loop

                                user = new UserPrincipal(principalContext);
                                //samAccountName must exist
                                //Set here after sure the cn is finished with proccessing
                                samAccountName = itemlist.Where(m => m.AttributeName == "cn").Select(m => new { m.ItemValue }).FirstOrDefault().ItemValue;
                                //Create user cn
                                user.SamAccountName = samAccountName;
                                user.SetPassword(basicData.Password);
                                user.PasswordNeverExpires = true;
                                user.PasswordNotRequired = false;
                                user.EmployeeId = employeeID;
                                user.Enabled = true;
                                //Save the user to AD
                                user.Save();

                                //Now get the user entry
                                var userEntry = user.GetUnderlyingObject() as DirectoryEntry;

                                //Check the mapping attrubute value
                                foreach (var item in itemlist)
                                {
                                    //Prevent duplication of CN
                                    if (!string.IsNullOrWhiteSpace(item.ItemValue))
                                        if (item.AttributeName.ToLower() != "cn")
                                        {
                                            if (userValidator.IsSingleValue(item.AttributeName))
                                            {
                                                userEntry.Properties[item.AttributeName].Value = item.ItemValue;
                                                userData.Add(item.AttributeName, item.ItemValue);
                                            }
                                            else
                                            {
                                                userEntry.Properties[item.AttributeName].Add(item.ItemValue);
                                                if (!userData.ContainsKey(item.AttributeName))
                                                    userData.Add(item.AttributeName, item.ItemValue);
                                            }
                                        }
                                }

                                //Save the extra value
                                user.Save();
                                //load items of entry and edit

                                basicData.Items.Add(new DbMapperAD
                                {
                                    AttributeName = "whenCreated",
                                    AttributeValue = userEntry.Properties["whenCreated"]?.Value,
                                });

                                basicData.Items.Add(new DbMapperAD
                                {
                                    AttributeName = "whenChanged",
                                    AttributeValue = userEntry.Properties["whenChanged"]?.Value
                                });

                                //Release the resources
                                user.Dispose();
                                //Added background service after check if there is an exist service
                                if (taskList.Where(t => t.CallWhen == CallOptions.OnInserted).Count() > 0)
                                {   //Log Async Job for pipeline if exist only inserted
                                    var insertedTasks = taskList.Where(t => t.CallWhen == CallOptions.OnInserted).ToList();
                                    QueueItem(insertedTasks, taskQueue, services, basicData, syncTransaction.SyncDriverID);
                                }
                                //Now Execute Task

                                ////Added element
                                //if (isBuilderNotNull)
                                //{
                                //    trigger = eventBuilder
                                //        .SetDbMapperAd(basicData.Items)
                                //        .Build();
                                //    trigger.OnAdded();
                                //    if (!trigger.EventValidate().IsEventValide)
                                //    {

                                //        UpdateLogsAsync(context, syncTransaction.SyncTransactionID, mapKey.Key, ActionTypeOption.Error
                                //            , message: trigger.EventValidate().EventMessage);
                                //    }
                                //}

                                UpdateLogsAsync(context, syncTransaction.SyncTransactionID, mapKey.Key, ActionTypeOption.Create, userData: userData);

                            }
                            catch (Exception ex)
                            {



                                UpdateLogsAsync(context, syncTransaction.SyncTransactionID, mapKey.Key, ActionTypeOption.Error, exception: ex);
                                //Remove User
                                if (user != null)
                                    user.Delete();
                                user.Dispose();
                            }
                        }
                        else //Update only the new values
                        {
                            //Fisrt run on updating
                            //if (isBuilderNotNull)
                            //{
                            //    trigger.OnUpdating();
                            //}
                            //Second Validate the attribute constraint
                            //Log Task fro update
                            //Declare user Data
                            userData = new Dictionary<string, object>();
                            //1- Get the underlying data
                            var userEntry = user.GetUnderlyingObject() as DirectoryEntry;
                            bool userUpdated = false;
                            List<Item> itemlist;

                            itemlist = basicData.Items
                                        //.Where(i => i.AttributeName.ToLower() != "cn"
                                        //&& i.AttributeName.ToLower() != "employeeid"
                                        //&& i.AttributeName.ToLower() != "userprincipalname"
                                        //&& i.AttributeName.ToLower() != "mail"
                                        //)
                                        .Select(i => new Item
                                        {
                                            AttributeName = i.AttributeName,
                                            ItemName = i.ItemName,
                                            ItemValue = i.ColumnValue.ToString(),
                                            Columns = i.GetItems().Select(c => new Column { ColumnName = c.Key, ColumnValue = c.Value })
                                        }).ToList();
                            userUpdated = DataUpdated(userEntry, itemlist);
                            //2- Exist the iteartion
                            if (!userUpdated)
                            {
                                basicData.Items.Add(new DbMapperAD
                                {
                                    AttributeName = "whenCreated",
                                    AttributeValue = userEntry.Properties["whenCreated"]?.Value
                                });
                                basicData.Items.Add(new DbMapperAD
                                {
                                    AttributeName = "whenChanged",
                                    AttributeValue = userEntry.Properties["whenChanged"]?.Value
                                });
                                continue;
                            }
                            //Run the attribute length validation
                            foreach (var item in itemlist)
                            {
                                if (item.AttributeName == "initials") //alway return 1 char
                                {
                                    string initial = item.ItemValue.ToString();
                                    item.ItemValue = initial.TakeChar(1).ToUpper();
                                }
                                if (item.ItemValue == null) //Exit current iteration
                                    continue;
                                if (item.ItemValue.IncludeAttribute())
                                {
                                    var validationResult = userValidator.ValidatAttributeLength(item.AttributeName, item.ItemValue);
                                    if (!validationResult.isValidLength)
                                    {
                                        if (constraint == ConstraintOption.PreventCreation)
                                        {

                                            isAttributeValid = false;

                                            //Log the exception
                                            UpdateLogsAsync(context, syncTransaction.SyncTransactionID, mapKey.Key, ActionTypeOption.Constraint
                                               , message: validationResult.errorMessage);
                                            //Exit the loop
                                            break;
                                        }
                                        else
                                        {
                                            item.ItemValue = userValidator.TrimAttributeValue(item.AttributeName, item.ItemValue);

                                        }
                                    }
                                }
                            }
                            //Exist the current itteration if 
                            if (!isAttributeValid)
                                continue;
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
                            //Log task 
                            LogTask(context, syncTransaction, basicData, taskResult);
                            //Updated
                            userData = new Dictionary<string, object>();
                            try
                            {


                                //Check if there is a hook exist for updating
                                if (taskResult.TaskInfromation.Count() > 0)
                                {
                                    itemlist.Clear();//clear the old values
                                    itemlist = taskResult.Item.DataItem.Items
                                        .Where(i => i.AttributeName.ToLower() != "cn"
                                        && i.AttributeName.ToLower() != "employeeid"
                                        && i.AttributeName.ToLower() != "userprincipalname"
                                          && i.AttributeName.ToLower() != "mail"
                                        ).ToList();
                                }
                                //reset user update
                                userUpdated = false;
                                foreach (var item in itemlist)
                                {
                                    //Prevent duplication of CN or employeeID
                                    if (!string.IsNullOrWhiteSpace(item.ItemValue))
                                        if (item.AttributeName.ToLower() != "cn"
                                            && item.AttributeName.ToLower() != "employeeid"
                                            && item.AttributeName.ToLower() != "userprincipalname"
                                            && item.AttributeName.ToLower() != "mail"
                                            )
                                        {

                                            if (userEntry.Properties[item.AttributeName].Value == null) //mean we need to update the value
                                            {

                                                userEntry.Properties[item.AttributeName].Value = item.ItemValue;
                                                userUpdated = true;
                                                userData.Add(item.AttributeName, item.ItemValue);
                                            }
                                            else if (!userValidator.IsSingleValue(item.AttributeName)) //MultiValue
                                            {
                                                if (!userEntry.Properties[item.AttributeName].Contains(item.ItemValue))
                                                {
                                                    userEntry.Properties[item.AttributeName].Add(item.ItemValue);
                                                    userUpdated = true;
                                                    if (!userData.ContainsKey("Append New Value " + item.AttributeName))
                                                        userData.Add("Append New Value " + item.AttributeName, item.ItemValue);
                                                }
                                            }
                                            else if (userEntry.Properties[item.AttributeName].Value.ToString() != item.ItemValue) //Mean value changed and we need to update it
                                            {
                                                userData.Add($"Old {item.AttributeName}", userEntry.Properties[item.AttributeName].Value.ToString());
                                                userEntry.Properties[item.AttributeName].Value = item.ItemValue;
                                                userUpdated = true;

                                                userData.Add("New " + item.AttributeName, item.ItemValue);
                                            }
                                        }
                                }
                                //else
                                //{
                                //    itemlist = basicData.Items
                                //        .Where(i => i.AttributeName.ToLower() != "cn"
                                //        && i.AttributeName.ToLower() != "employeeid"
                                //        && i.AttributeName.ToLower() != "userprincipalname"
                                //        && i.AttributeName.ToLower() != "mail"
                                //        )
                                //        .Select(i => new Item
                                //        {
                                //            AttributeName = i.AttributeName,
                                //            ItemName = i.ItemName,
                                //            ItemValue = i.ColumnValue.ToString()
                                //        }).ToList();

                                //}
                                //userUpdated = DataUpdated(userEntry, userUpdated, itemlist);
                                //if (syncTransaction != null && syncTransaction.SyncStarted.HasValue)
                                //{
                                //    var userCreation = DateTime.Parse(userEntry.Properties["whenCreated"].Value.ToString());
                                //    if (DateTime.Compare(userCreation, syncTransaction.SyncStarted.Value) > 0)//mean user created while sync stopped
                                //    {
                                //        //Check if item id exist
                                //        var itemExist = context.SyncLogs.Where(s => s.ItemID == mapKey.Key).Any();
                                //        if (!itemExist)
                                //        {
                                //            foreach (var item in basicData.Items)
                                //            {
                                //                if (userEntry.Properties[item.AttributeName].Value != null) //mean we need to update the value
                                //                {
                                //                    userData.Add(item.AttributeName, userEntry.Properties[item.AttributeName].Value);
                                //                }
                                //            }
                                //            UpdateLogsAsync(context, syncTransaction.SyncTransactionID, mapKey.Key, ActionTypeOption.Create, userData: userData); //Always
                                //        }

                                //    }
                                //}
                                if (userUpdated)
                                {
                                    //Run updating trigger

                                    //Enable User Account
                                    user.Save();
                                    //if (isBuilderNotNull)
                                    //{
                                    //    trigger = eventBuilder.SetDbMapperAd(basicData.Items).Build();
                                    //    trigger.OnUpdated();
                                    //}
                                    if (taskList.Where(t => t.CallWhen == CallOptions.OnUpdated).Count() > 0)
                                    {  //Queue the task only update
                                        var updateTasks = taskList.Where(t => t.CallWhen == CallOptions.OnUpdated).ToList();
                                        QueueItem(updateTasks, taskQueue, services, basicData, syncTransaction.SyncDriverID);
                                    }
                                    UpdateLogsAsync(context, syncTransaction.SyncTransactionID, mapKey.Key, ActionTypeOption.Update, userData: userData);
                                }
                                basicData.Items.Add(new DbMapperAD
                                {
                                    AttributeName = "whenCreated",
                                    AttributeValue = userEntry.Properties["whenCreated"]?.Value
                                });
                                basicData.Items.Add(new DbMapperAD
                                {
                                    AttributeName = "whenChanged",
                                    AttributeValue = userEntry.Properties["whenChanged"]?.Value
                                });
                                //Dispose user
                                user.Dispose();
                            }
                            catch (Exception ex)
                            {
                                user.Dispose();


                                UpdateLogsAsync(context, syncTransaction.SyncTransactionID, mapKey.Key, ActionTypeOption.Error, exception: ex, userData: userData);

                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {

                UpdateLogsAsync(context, syncTransaction.SyncTransactionID, "0", ActionTypeOption.Error, exception: ex);
            }
        }

        private bool DataUpdated(DirectoryEntry userEntry, List<Item> itemlist)
        {
            var userUpdated = false;
            foreach (var item in itemlist)
            {

                //Prevent duplication of CN or employeeID
                if (!string.IsNullOrWhiteSpace(item.ItemValue))
                    if (item.AttributeName.ToLower() != "cn"
                        && item.AttributeName.ToLower() != "employeeid"
                        && item.AttributeName.ToLower() != "userPrincipalName"
                        && item.AttributeName.ToLower() != "mail")
                    {

                        if (userEntry.Properties[item.AttributeName].Value == null) //mean we need to update the value
                        {
                            userUpdated = true;
                        }
                        else if (userEntry.Properties[item.AttributeName].Value.ToString() != item.ItemValue) //Mean value changed and we need to update it
                        {
                            item.AttributeValue = userEntry.Properties[item.AttributeName].Value;
                            userUpdated = true;
                        }
                    }
                    else
                        item.AttributeValue = userEntry.Properties[item.AttributeName].Value; //Save the value of fixed cn,employeeID
            }
            //Check if user create while sync out of service
            return userUpdated;
        }

        private static void QueueItem(IEnumerable<PipelineTaskViewModel> tasks, IBackgroundTaskQueue taskQueue, IServiceProvider services, BasicData basicData, int driverID)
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

                            ItemID = basicData.ItemID,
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
