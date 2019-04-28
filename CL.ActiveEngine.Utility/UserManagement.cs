#define Azure
using System.DirectoryServices.AccountManagement;
using System.DirectoryServices.ActiveDirectory;

namespace CL.ActiveEngine.Utility
{
    /// <summary>
    /// Manage All Users operations against Active Directory
    /// </summary>
    public class UserManagement
    {
        /// <summary>
        /// Find User in AD
        /// </summary>
        /// <param name="samAccountName"></param>
        /// <returns></returns>
        public static UserPrincipal FindUser(string samAccountName)
        {

            using (Domain domain = DomainFactory.GetDomain())
            {
#if Azure
                using (PrincipalContext ctx = PrincipalFactory.CreatePrincipalContext(domain.Name))
                {
#else
 using (PrincipalContext ctx =PrincipalFactory.CreatePrincipalContext(domain.Name, "activeeng", "AC.369"))
                {
#endif
                    UserPrincipal usr = UserPrincipal.FindByIdentity(ctx, IdentityType.SamAccountName, samAccountName);

                    if (usr is null)
                        return null;
                    return usr;

                }
            }
        }

    }
}
