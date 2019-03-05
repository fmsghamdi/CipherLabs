using CL.ActiveEngine.AD.Jobs.Workflows;
using CL.ActiveEngine.Core.Data;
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
        public  async Task<(int success, int error, int newSync, int updateSync)> CreateUserAsync(string OUName, Dictionary<string, List<Mapper>> mapperList, ActiveContext context, int driverID)
        {
            logger.LogInformation("Enter The sync");
            int succesSyncCount = 0, failedSyncCount = 0, newSyncCount = 0, updateSyncCount = 0;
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
                            succesSyncCount += 1;
                            newSyncCount += 1;
                            //await UpdateLogsAsync(context, driverID, mapKey.Key);

                        }
                        catch (Exception ex)
                        {
                            newUser.Close();
                            failedSyncCount++;
                            logger.LogError("Errore user cretion {key}", mapKey.Key);
                            await UpdateLogsAsync(context, driverID, mapKey.Key);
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
                                updateSyncCount += 1;
                            }

                            succesSyncCount++;
                            //await UpdateLogsAsync(context, driverID, mapKey.Key);
                          
                        }
                        catch (Exception ex)
                        {
                            newUser.Close();
                            logger.LogError("Errore object cretion {key}", mapKey.Key);
                            failedSyncCount += 1;
                            await UpdateLogsAsync(context, driverID, mapKey.Key, ex);

                        }
                    }
                }
                //Close directory entry
                dirEntry.Close();
                return (succesSyncCount, failedSyncCount, newSyncCount, updateSyncCount);
            }
            catch (Exception ex)
            {
                return (succesSyncCount, failedSyncCount, newSyncCount, updateSyncCount);
            }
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
