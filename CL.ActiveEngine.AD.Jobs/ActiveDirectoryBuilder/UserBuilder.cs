using CL.ActiveEngine.AD.Jobs.Workflows;
using CL.ActiveEngine.Core.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.DirectoryServices;
using System.Linq;

namespace CL.ActiveEngine.AD.Jobs.ActiveDirectoryBuilder
{
    public class UserBuilder
    {
        public static async System.Threading.Tasks.Task CreateUserAsync(string OUName, Dictionary<string, List<Mapper>> mapperList, ActiveContext context)
        {
            DirectoryEntry dirEntry = new DirectoryEntry(OUName);
            int succesSyncCount = 0, failedSyncCount = 0;
            foreach (KeyValuePair<string, List<Mapper>> mapKey in mapperList)
            {
                var basicInformation = mapKey.Value.Where(member => member.AttributeName == "cn").Select(m => new { m.Prefix, m.ColumnValue, m.Password, m.Emiil }).FirstOrDefault();
                DirectoryEntry newUser;
                newUser = SearchBuilder.FindUser(OUName, basicInformation.ColumnValue);
                if (newUser == null) //mean we need to create otherwise just update it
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
                //Enable User Account
                newUser.CommitChanges();
                int val = (int)newUser.Properties["userAccountControl"].Value;
                newUser.Properties["userAccountControl"].Value = val & ~0x2;

                newUser.Invoke("SetPassword", new object[] { "#bluecipher11" });
                newUser.Properties["mail"].Value = basicInformation.Emiil;
                newUser.CommitChanges();
                newUser.Close();
                succesSyncCount++;
            }
            //Retrive the context
            var syncTransaction = context.SyncTransactions.FirstOrDefault();
            syncTransaction.SuccessSync = syncTransaction.SuccessSync+ succesSyncCount;
            syncTransaction.FailedSync = failedSyncCount;
            syncTransaction.SyncFinished = DateTime.Now;
            context.Entry(syncTransaction).State = EntityState.Modified;
            await context.SaveChangesAsync();
            dirEntry.Close();
        }
    }
}
