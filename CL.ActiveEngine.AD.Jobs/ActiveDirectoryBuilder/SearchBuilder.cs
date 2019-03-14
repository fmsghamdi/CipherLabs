using System.DirectoryServices;
using System.DirectoryServices.AccountManagement;
using System.DirectoryServices.ActiveDirectory;

namespace CL.ActiveEngine.AD.Jobs.ActiveDirectoryBuilder
{
    public class SearchBuilder
    {
        public static DirectoryEntry FindUser(string adPath, string commanName)
        {
            //using (DirectoryEntry entry = new DirectoryEntry(adPath, "activeeng", "AC.369"))
            //{
            //    using (DirectorySearcher searcher = new DirectorySearcher(entry))
            //    {
            //        searcher.Filter = $"(&(objectCategory=person)(objectClass=user)(cn={commanName}))";
            //        var result = searcher.FindOne();
            //        if (result != null)
            //            return result.GetDirectoryEntry();
            //        return null;
            //    }
            //}
            Domain domain = Domain.GetCurrentDomain();
            using (PrincipalContext ctx = new PrincipalContext(ContextType.Domain, domain.Name))//, "activeeng", "AC.369"))
            {
                UserPrincipal usr = UserPrincipal.FindByIdentity(ctx, IdentityType.SamAccountName, commanName);


                    if (usr is null)
                    return null;
                return usr.GetUnderlyingObject() as DirectoryEntry;

            }
        }
    }
}
