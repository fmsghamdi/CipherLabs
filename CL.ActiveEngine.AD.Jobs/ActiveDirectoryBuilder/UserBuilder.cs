using CL.ActiveEngine.AD.Jobs.Workflows;
using CL.ActiveEngine.Core.Data;
using CL.ActiveEngine.Core.Models;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.DirectoryServices;
using System.Linq;
using System.Threading.Tasks;

namespace CL.ActiveEngine.AD.Jobs.ActiveDirectoryBuilder
{
    public class UserBuilder
    {
        private readonly ILogger logger;
        public UserBuilder(ILoggerFactory loggerFactory)
        {
            logger = loggerFactory.CreateLogger("CL.ActiveEngine.AD.Jobs.ActiveDirectoryBuilder.UserBuilder");
        }
        public async Task CreateUserAsync(string OUName, Dictionary<string, List<Mapper>> mapperList, ActiveContext context, SyncTransaction syncTransaction)
        {
            logger.LogInformation("Enter The sync");
            int successSync = 0, failedSync = 0, newSync = 0, updateSync = 0;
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
                            newSync += 1;
                            //await UpdateLogsAsync(context, driverID, mapKey.Key);

                        }
                        catch (Exception ex)
                        {
                            newUser.Close();
                            failedSync += 1;
                            logger.LogError("Errore user cretion {key}", mapKey.Key);
                            await UpdateLogsAsync(context, syncTransaction.SyncDriverID, mapKey.Key);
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
                            if (userUpdated)

                            {
                                //Enable User Account
                                newUser.CommitChanges();
                                updateSync += 1;
                                
                            }
                        }
                        catch (Exception ex)
                        {
                            newUser.Close();
                            logger.LogError("Errore object cretion {key}", mapKey.Key);
                            failedSync += 1;
                            await UpdateLogsAsync(context, syncTransaction.SyncDriverID, mapKey.Key, ex);

                        }
                    }
                    successSync += 1;
                }
                //Close directory entry
                dirEntry.Close();
                await UpdateSuccessSyncState(context, syncTransaction, successSync, failedSync, newSync, updateSync);
            }
            catch (Exception ex)
            {
                await UpdateLogsAsync(context, syncTransaction.SyncDriverID, "0", ex);
            }
        }

        private async Task UpdateSuccessSyncState(ActiveContext context,SyncTransaction syncTransaction,int successSync ,int failedSync,int newSync,int updateSync)
        {
            syncTransaction.SuccessSync += successSync;
            syncTransaction.NewSync += newSync;
            syncTransaction.FailedSync += failedSync;
            syncTransaction.UpdateSync += updateSync;
            context.Entry(syncTransaction).State = Microsoft.EntityFrameworkCore.EntityState.Modified;
            await context.SaveChangesAsync();
        }
        private async Task UpdateFailedSyncState(ActiveContext context, SyncTransaction syncTransaction)
        {
            syncTransaction.FailedSync += 1;
            context.Entry(syncTransaction).State = Microsoft.EntityFrameworkCore.EntityState.Modified;
            await context.SaveChangesAsync();
        }
        private static async Task UpdateLogsAsync(ActiveContext context, int driverID, string key, Exception exception = null)
        {

            string exceptionMessag = null;
            if (exception != null)
                exceptionMessag = exception.ToString();
            context.SyncLogs.Add(new Core.Models.SyncLog
            {
                CreateAt = DateTime.Now,
                Key = key,
                SyncDriverID = driverID,
                Exception = exceptionMessag
            });
            await context.SaveChangesAsync();
        }
    }
}
