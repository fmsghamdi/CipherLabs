using System;
using System.DirectoryServices.ActiveDirectory;

namespace CL.ActiveEngine.Utility
{
    public class DomainFactory
    {
        public static Domain GetDomain()
        {
            try
            {
                
                return Domain.GetCurrentDomain();
            }
            catch(ActiveDirectoryObjectNotFoundException )
            {
                return null; 
            }
            catch(Exception )
            {
                return null;
            }
        }
    }
}
