using System.DirectoryServices;
using System.DirectoryServices.AccountManagement;
using System.DirectoryServices.ActiveDirectory;

namespace CL.ActiveEngine.AD.Jobs.ActiveDirectoryBuilder
{
    public class SearchBuilder
    {
        public static UserPrincipal FindUser(string adPath, string commanName)
        {
          
            Domain domain = Domain.GetCurrentDomain();
            using (PrincipalContext ctx = new PrincipalContext(ContextType.Domain, domain.Name, "activeeng", "AC.369"))
            {
                UserPrincipal usr = UserPrincipal.FindByIdentity(ctx, IdentityType.SamAccountName, commanName);


                    if (usr is null)
                    return null;
                return usr;

            }
        }
    }
}
