#define RunAsService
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
        public static UserPrincipal FindUser(string identity, bool useEmployeeID = false)
        {
            UserPrincipal user;
            using (Domain domain = DomainFactory.GetDomain())
            {
#if RunAsService
                using (PrincipalContext ctx = PrincipalFactory.CreatePrincipalContext(domain.Name))
                {
#else
 using (PrincipalContext ctx =PrincipalFactory.CreatePrincipalContext(domain.Name, "activeeng", "AC.369"))
                {
                    
#endif
                    if (!useEmployeeID)
                    {
                        user = UserPrincipal.FindByIdentity(ctx, IdentityType.SamAccountName, identity);
                        return user;
                    }
                    else
                    {
                        using (user = new UserPrincipal(ctx))
                        {
                            using (PrincipalSearcher ps = new PrincipalSearcher())
                            {
                                user.EmployeeId = identity;
                                ps.QueryFilter = user;
                                var result = ps.FindOne();
                                return result as UserPrincipal;
                            }
                        }
                    }

                }
            }
        }
        
    }
}
