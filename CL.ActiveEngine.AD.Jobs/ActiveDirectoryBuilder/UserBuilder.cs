using CL.ActiveEngine.AD.Jobs.Workflows;
using CL.ActiveEngine.Core.Models;
using System.Collections.Generic;
using System.DirectoryServices;
using System.Linq;

namespace CL.ActiveEngine.AD.Jobs.ActiveDirectoryBuilder
{
    public class UserBuilder
    {
        DirectoryEntry startingEntry;
        public UserBuilder(string ldapPath)
        {
            startingEntry = new DirectoryEntry(ldapPath);
        }
        public void CreateUser(List<Mapper> mapperList, SyncSettingViewModel passwordOption)
        {
            var commonName = mapperList.Where(member => member.AttributeName == "cn").Select(m => new { m.Prefix, m.ColumnValue }).FirstOrDefault();
            DirectoryEntry newUser = startingEntry.Children.Add($"CN={commonName.ColumnValue}", "user");
            //Set new samAccountName
            newUser.Properties["samAccountName"].Value = commonName.ColumnValue;
            foreach (var map in mapperList)
            {
                newUser.Properties[map.AttributeName].Value = map.Prefix + map.ColumnValue;
                //newUser.CommitChanges();
                //Set Password option

              

            }
            //Save Changes to user
            newUser.CommitChanges();
            if (passwordOption.PasswordType == PaswordTypeOption.Fixed)//Set the fixed passowrd
                newUser.Invoke("SetPassword", new object[] { passwordOption.PasswordFixedValue });
            else
                newUser.Invoke("SetPassword", new object[] { "#bluecipher11" });// passwordOption.PasswordSuffix+passwordOption.PasswordSuffixValue });
            newUser.Close();
        }
    }
}
