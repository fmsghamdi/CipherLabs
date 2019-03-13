using CL.ActiveEngine.AD.Jobs.Workflows;
using CL.ActiveEngine.Core.Data;
using CL.ActiveEngine.Core.Data.Automation;
using CL.ActiveEngine.Core.Models;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.DirectoryServices;
using System.Linq;

namespace CL.ActiveEngine.AD.Jobs.ActiveDirectoryBuilder
{
    public class UserBuilder
    {
        private readonly ILogger logger;
        public UserBuilder(ILoggerFactory loggerFactory)
        {
            logger = loggerFactory.CreateLogger("CL.ActiveEngine.AD.Jobs.ActiveDirectoryBuilder.UserBuilder");
        }
        public void CreateUserAsync(string OUName, DateTime? LastRun, Dictionary<string, List<Mapper>> mapperList, ActiveContext context, SyncTransaction syncTransaction)
        {
            logger.LogInformation("Enter The sync");
            try
            {
                DirectoryEntry dirEntry = new DirectoryEntry(OUName);

                foreach (KeyValuePair<string, List<Mapper>> mapKey in mapperList)
                {

                    var basicInformation = mapKey.Value.Where(member => member.AttributeName == "cn").Select(m => new { m.Prefix, m.ColumnValue, m.Password }).FirstOrDefault();
                    DirectoryEntry newUser;
                    newUser = SearchBuilder.FindUser(OUName, basicInformation.ColumnValue);
                    if (newUser == null) //mean we need to create otherwise just update it
                    {
                        try
                        {
                            newUser = dirEntry.Children.Add($"CN={basicInformation.ColumnValue}", "user");
                            //Set new samAccountName
                            newUser.Properties["samAccountName"].Value = basicInformation.ColumnValue;
                            foreach (var map in mapKey.Value)
                            {
                                //Prevent duplication of CN
                                if (!string.IsNullOrWhiteSpace(map.ColumnValue))
                                    if (map.AttributeName.ToLower() != "cn")
                                        newUser.Properties[map.AttributeName].Value = map.ColumnValue;
                            }

                            newUser.CommitChanges();

                            newUser.Invoke("SetPassword", new object[] { basicInformation.Password });
                            newUser.CommitChanges();


                            var val = (int)newUser.Properties["userAccountControl"].Value;
                            newUser.Properties["userAccountControl"].Value = val | 0x10000;
                            newUser.CommitChanges();

                            //UF_ACCOUNTDISABLE 0x0002
                            val = (int)newUser.Properties["userAccountControl"].Value;
                            newUser.Properties["userAccountControl"].Value = val & ~0x0002;
                            newUser.CommitChanges();
                            newUser.Close();
                            if (syncTransaction.SyncMode == SyncMode.Full) //Only log the full sync
                                UpdateLogsAsync(context, syncTransaction.SyncTransactionID, mapKey.Key, ActionTypeOption.Create);

                        }
                        catch (Exception ex)
                        {
                            newUser.Close();
                            logger.LogError("Errore user cretion {key}", mapKey.Key);
                            UpdateLogsAsync(context, syncTransaction.SyncTransactionID, mapKey.Key, ActionTypeOption.Error, exception: ex);
                        }
                    }
                    else //Update only the new values
                    {
                        try
                        {
                            bool userUpdated = false;
                            foreach (var map in mapKey.Value)
                            {
                                //Prevent duplication of CN
                                if (!string.IsNullOrWhiteSpace(map.ColumnValue))
                                    if (map.AttributeName.ToLower() != "cn")
                                    {
                                        if (newUser.Properties[map.AttributeName].Value == null) //mean we need to update the value
                                        {
                                            newUser.Properties[map.AttributeName].Value = map.ColumnValue;
                                            userUpdated = true;
                                        }
                                        else if (newUser.Properties[map.AttributeName].Value.ToString() != map.ColumnValue) //Mean value changed and we need to update it
                                        {
                                            newUser.Properties[map.AttributeName].Value = map.ColumnValue;
                                            userUpdated = true;
                                        }
                                    }
                            }
                            //Check if user create while sync out of service
                            if (LastRun.HasValue)
                            {
                                var userCreation = DateTime.Parse(newUser.Properties["whenCreated"].Value.ToString());
                                if (DateTime.Compare(userCreation, LastRun.Value) > 0)//mean user created while sync stopped
                                    UpdateLogsAsync(context, syncTransaction.SyncTransactionID, mapKey.Key, ActionTypeOption.Update);
                            }
                            if (userUpdated)
                            {
                                //Enable User Account
                                newUser.CommitChanges();
                                UpdateLogsAsync(context, syncTransaction.SyncTransactionID, mapKey.Key, ActionTypeOption.Update);
                            }
                        }
                        catch (Exception ex)
                        {
                            newUser.Close();
                            logger.LogError("Errore object cretion {key}", mapKey.Key);
                            UpdateLogsAsync(context, syncTransaction.SyncTransactionID, mapKey.Key, ActionTypeOption.Error, exception: ex);

                        }
                    }

                }
                //Close directory entry
                dirEntry.Close();
            }
            catch (Exception ex)
            {
                UpdateLogsAsync(context, syncTransaction.SyncTransactionID, "0", ActionTypeOption.Error, exception: ex);
            }
        }
        private void UpdateLogsAsync(ActiveContext context, int transactionID, string key, ActionTypeOption actionType, DateTime? cratedAt = null, Exception exception = null)
        {

            string exceptionMessag = null;
            if (exception != null)
                exceptionMessag = exception.ToString();
            context.SyncLogs.Add(new SyncLog
            {
                CreateAt = cratedAt ?? DateTime.Now,
                Key = key,
                ActionType = actionType,
                SyncTransactionID = transactionID,
                Exception = exceptionMessag
            });
        }
    }
}
