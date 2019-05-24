
using CL.ActiveEngine.Core.Data;
using CL.ActiveEngine.Core.Data.Automation;
using CL.ActiveEngine.Core.Models;
using CL.ActiveEngine.Utility;
using CL.Entity.SyncAD;
using CL.Events.Core;
using Serilog;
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

        private readonly ILogger _logger;
        public UserBuilder(ILogger logger)
        {
            _logger = logger;

        }

        public void CreateUserAsync(string OUName, DateTime? LastRun, Dictionary<string, List<DbMapperAD>> mapperList, ActiveContext context, SyncTransaction syncTransaction, EventBuilder eventBuilder)
        {


            bool isBuilderNotNull = false;
            if (eventBuilder != null)
                isBuilderNotNull = true;
            try
            {
                Domain domain = Domain.GetCurrentDomain();
                string container = OUName.Replace("LDAP://", "");//Remove the LDAP from path of container
                using (PrincipalContext principalContext = PrincipalFactory.CreatePrincipalContext(domainName: domain.Name, container: container))//, "activeeng", "AC.369"))
                {
                    //Declare EventTrigger
                    EventTrigger trigger;
                    foreach (KeyValuePair<string, List<DbMapperAD>> mapKey in mapperList)
                    {

                        var basicInformation = mapKey.Value.Where(member => member.AttributeName == "cn").Select(m => new { m.Prefix, m.ColumnValue, m.Password }).FirstOrDefault();

                        UserPrincipal user = UserManagement.FindUser(basicInformation.ColumnValue);
                        if (user == null) //mean we need to create otherwise just update it
                        {
                            try
                            {
                                //Fire Event Here before adding
                                if (isBuilderNotNull)
                                {
                                    trigger = eventBuilder
                                        .SetDbMapperAd(mapKey.Value)
                                        .SetPassword(basicInformation.Password)
                                        .Build();
                                    //Run OnAdding
                                    trigger.OnAdding();
                                }
                                user = new UserPrincipal(principalContext);
                                user.SamAccountName = basicInformation.ColumnValue;
                                user.SetPassword(basicInformation.Password);
                                user.PasswordNeverExpires = true;
                                user.Enabled = true;
                                //Save the user to AD
                                user.Save();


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
                                //Added element
                                if (isBuilderNotNull)
                                {
                                    trigger = eventBuilder.SetDbMapperAd(mapKey.Value)
                                        .Build();
                                    trigger.OnAdded();
                                }
                                UpdateLogsAsync(context, syncTransaction.SyncTransactionID, mapKey.Key, ActionTypeOption.Create);

                            }
                            catch (Exception ex)
                            {

                                user.Dispose();
                                //logger.LogError("Errore user cretion {key}", mapKey.Key);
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
                                    //Run updating trigger
                                    if (isBuilderNotNull)
                                    {
                                        trigger = eventBuilder.SetDbMapperAd(mapKey.Value).Build();
                                        trigger.OnUpdating();
                                    }
                                    //Enable User Account
                                    user.Save();
                                    if (isBuilderNotNull)
                                    {
                                        trigger = eventBuilder.SetDbMapperAd(mapKey.Value).Build();
                                        trigger.OnUpdated();
                                    }
                                    UpdateLogsAsync(context, syncTransaction.SyncTransactionID, mapKey.Key, ActionTypeOption.Update);
                                }
                                //Dispose user
                                user.Dispose();
                            }
                            catch (Exception ex)
                            {
                                user.Dispose();
                                //logger.LogError("Errore object cretion {key}", mapKey.Key);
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


            if (exception != null)
                _logger.Error(exception, "Error Occured at {Time} while sync item with this information {ItemID} {ActionType} {ParentID}",
                    cratedAt ?? DateTime.Now, key, actionType, transactionID);
            else
            {
                _logger.Information("Item succefully synced at {Time} to AD with this information {ItemID} {ActionType} {ParentID}",
                     cratedAt ?? DateTime.Now, key, actionType, transactionID);
            }
        }
    }
}
