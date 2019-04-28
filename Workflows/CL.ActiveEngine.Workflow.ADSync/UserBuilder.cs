
using CL.ActiveEngine.Core.Data;
using CL.ActiveEngine.Core.Data.Automation;
using CL.ActiveEngine.Core.Models;
using CL.ActiveEngine.Utility;
using CL.Entity.SyncAD;
using CL.Events.Core;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.DirectoryServices;
using System.DirectoryServices.AccountManagement;
using System.DirectoryServices.ActiveDirectory;
using System.Linq;

namespace CL.ActiveEngine.Workflow.ADSync
{
    public class UserBuilder
    {
        private readonly ILogger logger;
        public UserBuilder(ILoggerFactory loggerFactory)
        {
            logger = loggerFactory.CreateLogger("CL.ActiveEngine.Workflow.ADSync.UserBuilder");
        }
        public void CreateUserAsync(string OUName, DateTime? LastRun, Dictionary<string, List<DbMapperAD>> mapperList, ActiveContext context, SyncTransaction syncTransaction)
        {
            logger.LogInformation("Enter The sync");
            try
            {
                Domain domain = Domain.GetCurrentDomain();
                string container = OUName.Replace("LDAP://", "");//Remove the LDAP from path of container
                using (PrincipalContext principalContext = PrincipalFactory.CreatePrincipalContext(domainName: domain.Name,container: container))//, "activeeng", "AC.369"))
                {
                    foreach (KeyValuePair<string, List<DbMapperAD>> mapKey in mapperList)
                    {

                        var basicInformation = mapKey.Value.Where(member => member.AttributeName == "cn").Select(m => new { m.Prefix, m.ColumnValue, m.Password }).FirstOrDefault();

                        UserPrincipal user = UserManagement.FindUser(basicInformation.ColumnValue);
                        if (user == null) //mean we need to create otherwise just update it
                        {
                            try
                            {
                                user = new UserPrincipal(principalContext);
                                user.SamAccountName = basicInformation.ColumnValue; // dirEntry.Children.Add($"CN={basicInformation.ColumnValue}", "user");
                                user.SetPassword(basicInformation.Password);
                                user.PasswordNeverExpires = true;
                                user.Enabled = true;
                                //Save the user to AD
                                user.Save();

                                //Fire Event Here
                                EventBuilder builder = new EventBuilder();
                                builder.SetAssemblyName(@"C:\Users\amdnaji.SSO\source\repos\CipherLab\CL.Events.Core\bin\Debug\CL.Events.Core.dll")
                                    .SetDbMapperAd(mapKey.Value)
                                    .Build();
                                //Now get the user entry
                                var userEntry = user.GetUnderlyingObject() as DirectoryEntry;
                                //Set new samAccountName
                                //user.Properties["samAccountName"].Value = basicInformation.ColumnValue;
                             
                                foreach (var map in mapKey.Value)
                                {
                                    //Prevent duplication of CN
                                    if (!string.IsNullOrWhiteSpace(map.ColumnValue))
                                        if (map.AttributeName.ToLower() != "cn")
                                            userEntry.Properties[map.AttributeName].Value = map.ColumnValue;
                                }

                                //Save the extra value
                                user.Save();
                                //Dispose object                         
                                user.Dispose();

                                //user.CommitChanges();

                                //user.Invoke("SetPassword", new object[] { basicInformation.Password });
                                //user.CommitChanges();


                                //var val = (int)user.Properties["userAccountControl"].Value;
                                //user.Properties["userAccountControl"].Value = val | 0x10000;
                                //user.CommitChanges();

                                ////UF_ACCOUNTDISABLE 0x0002
                                //val = (int)user.Properties["userAccountControl"].Value;
                                //user.Properties["userAccountControl"].Value = val & ~0x0002;
                                //user.CommitChanges();
                                //user.Close();
                                //if (syncTransaction.SyncMode == SyncMode.Full) //Only log the full sync
                                UpdateLogsAsync(context, syncTransaction.SyncTransactionID, mapKey.Key, ActionTypeOption.Create);

                            }
                            catch (Exception ex)
                            {

                                user.Dispose();
                                logger.LogError("Errore user cretion {key}", mapKey.Key);
                                UpdateLogsAsync(context, syncTransaction.SyncTransactionID, mapKey.Key, ActionTypeOption.Error, exception: ex);
                            }
                        }
                        else //Update only the new values
                        {
                            try
                            {
                                var userEntry = user.GetUnderlyingObject() as DirectoryEntry;
                                bool userUpdated = false;
                                foreach (var map in mapKey.Value)
                                {
                                    //Prevent duplication of CN
                                    if (!string.IsNullOrWhiteSpace(map.ColumnValue))
                                        if (map.AttributeName.ToLower() != "cn")
                                        {
                                            if (userEntry.Properties[map.AttributeName].Value == null) //mean we need to update the value
                                            {
                                                userEntry.Properties[map.AttributeName].Value = map.ColumnValue;
                                                userUpdated = true;
                                            }
                                            else if (userEntry.Properties[map.AttributeName].Value.ToString() != map.ColumnValue) //Mean value changed and we need to update it
                                            {
                                                userEntry.Properties[map.AttributeName].Value = map.ColumnValue;
                                                userUpdated = true;
                                            }
                                        }
                                }
                                //Check if user create while sync out of service
                                if (LastRun.HasValue)
                                {
                                    var userCreation = DateTime.Parse(userEntry.Properties["whenCreated"].Value.ToString());
                                    if (DateTime.Compare(userCreation, LastRun.Value) > 0)//mean user created while sync stopped
                                        UpdateLogsAsync(context, syncTransaction.SyncTransactionID, mapKey.Key, ActionTypeOption.Update);
                                }
                                if (userUpdated)
                                {
                                    //Enable User Account
                                    //   user.Save();
                                    UpdateLogsAsync(context, syncTransaction.SyncTransactionID, mapKey.Key, ActionTypeOption.Update);
                                }
                                //Dispose user
                                user.Dispose();
                            }
                            catch (Exception ex)
                            {
                                user.Dispose();
                                logger.LogError("Errore object cretion {key}", mapKey.Key);
                                UpdateLogsAsync(context, syncTransaction.SyncTransactionID, mapKey.Key, ActionTypeOption.Error, exception: ex);

                            }
                        }

                    }
                    //Close directory entry
                    //dirEntry.Close();
                }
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
