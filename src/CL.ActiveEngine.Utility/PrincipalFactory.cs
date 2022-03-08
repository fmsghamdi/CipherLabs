using System.DirectoryServices.AccountManagement;

namespace CL.ActiveEngine.Utility
{
    public class PrincipalFactory
    {
        public static PrincipalContext CreatePrincipalContext(string domainName, string container, string accountName, string password)
        {         
            return new PrincipalContext(ContextType.Domain, domainName, container, accountName, password);
        }
        public static PrincipalContext CreatePrincipalContext(string domainName, string accountName , string password )
        {
        
            return new PrincipalContext(ContextType.Domain, domainName, accountName, password);
        }
     
    }
}
