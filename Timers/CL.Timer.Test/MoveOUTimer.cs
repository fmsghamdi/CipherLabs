using CL.Timer.Core;
using System;
using System.Collections.Generic;
using System.DirectoryServices;
using System.DirectoryServices.AccountManagement;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CL.Timer.Test
{
    public class MoveOUTimer : BaseTimer
    {
       
        public override void Execute()
        {
            PrincipalContext context = new PrincipalContext(ContextType.Domain);
            UserPrincipal user = new UserPrincipal(context);
            user.SamAccountName = "s43870295";
            // Create a PrincipalSearcher object to perform the search.
            PrincipalSearcher ps = new PrincipalSearcher();

            //// Tell the PrincipalSearcher what to search for.
            ps.QueryFilter = user;

            //// Run the query. The query locates users 
            //// that match the supplied user principal object. 
            PrincipalSearchResult<Principal> results = ps.FindAll();
            foreach (var principal in results)
            {
                var userInfo = principal as UserPrincipal;
                Console.WriteLine("Sam" + userInfo.SamAccountName);
                Console.WriteLine("Last Login : " + userInfo.LastLogon);
                Console.WriteLine("Last Wrong password :" + userInfo.LastBadPasswordAttempt);
                //userInfo.GivenName = "Ahmed Naji";
                // userInfo.Save();
                //new OU
                string ou = "LDAP://OU=MovedOU,DC=sso,DC=com";
                var newOu = new DirectoryEntry(ou);
                var entry = userInfo.GetUnderlyingObject() as DirectoryEntry;
                entry.MoveTo(newOu);
            }

        }
    }
}
