using System.DirectoryServices.AccountManagement;

namespace CL.ActiveEngine.Utility
{
    public class PrincipalFactory
    {
        public static PrincipalContext CreatePrincipalContext(string domainName, string container, string accountName = null, string password = null)
        {
            if (string.IsNullOrEmpty(accountName) || string.IsNullOrEmpty(password))
                return new PrincipalContext(ContextType.Domain, domainName, container);

            return new PrincipalContext(ContextType.Domain, domainName, container, accountName, password);
        }
        public static PrincipalContext CreatePrincipalContext(string domainName, string accountName = null, string password = null)
        {
            if (string.IsNullOrEmpty(accountName) || string.IsNullOrEmpty(password))
                return new PrincipalContext(ContextType.Domain, domainName);
            return new PrincipalContext(ContextType.Domain, domainName, accountName, password);
        }
     
    }
}
