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
            DirectoryEntry dirEntry = new DirectoryEntry("LDAP://OU=ActiveUsers,DC=sso,DC=com");
            var commonName = mapperList.Where(member => member.AttributeName == "cn").Select(m => new { m.Prefix, m.ColumnValue }).FirstOrDefault();
            DirectoryEntry newUser = dirEntry.Children.Add($"CN={commonName.ColumnValue}", "user");
            //Set new samAccountName
            newUser.Properties["samAccountName"].Value = commonName.ColumnValue;
            foreach (var map in mapperList)
            {
                if (!string.IsNullOrWhiteSpace(map.ColumnValue))
                    if (map.AttributeName.ToLower() != "cn")
                        newUser.Properties[map.AttributeName].Value = map.ColumnValue;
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
            //DirectoryEntry dirEntry = new DirectoryEntry("LDAP://OU=ActiveUsers,DC=sso,DC=com");
            //DirectoryEntry newUser = dirEntry.Children.Add
            //    ("CN=" + "s41470832", "user");
            //newUser.Properties["samAccountName"].Value = "s41470832";
            //newUser.CommitChanges();
            //newUser.Invoke("SetPassword", new object[] { "#bluecipher111" });
            //newUser.CommitChanges();
            //dirEntry.Close();
            //newUser.Close();
        }
    }
}
