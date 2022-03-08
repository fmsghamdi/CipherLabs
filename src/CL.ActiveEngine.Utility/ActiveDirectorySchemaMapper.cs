using System;
using System.Collections.Generic;
using System.DirectoryServices.AccountManagement;
using System.DirectoryServices.ActiveDirectory;
using System.Linq;
using System.Runtime.Versioning;
using System.Text;
using System.Threading.Tasks;

[assembly: SupportedOSPlatform("windows")]
namespace CL.ActiveEngine.Utility
{
    public class ActiveDirectorySchemaMapper
    {
        readonly List<ActiveDirectoryProperty> DirectoryProperties;
        readonly string serverName, userName, password;
        public ActiveDirectorySchemaMapper(string serverName,string userName,string password)
        {
            DirectoryProperties = new List<ActiveDirectoryProperty>();
            this.serverName = serverName;
            this.userName = userName;
            this.password = password;
        }
        public List<ActiveDirectoryProperty> MapActiveDirectoryProperty(DirectoryContextType contextType)
        {
            
            string connectedServer = string.Empty;
            using(PrincipalContext principalContext =
                new PrincipalContext(ContextType.Domain, serverName, userName, password))
            {
                connectedServer = principalContext.ConnectedServer;
            }
            //new DirectoryEntry($"LDAP://{pc.ConnectedServer}/{domainPath}", domain.DelegationAccountName, domain.DelegationPassword);
            var _context = new DirectoryContext(contextType, serverName, userName, password);
            using (var schema = ActiveDirectorySchema.GetSchema(_context))
            {

                using (var userClass = schema.FindClass("user"))
                {

                    var propList = userClass.GetAllProperties();
                    foreach (ActiveDirectorySchemaProperty property in propList)
                    {
                        DirectoryProperties.Add(new ActiveDirectoryProperty
                        {
                            //Special Case for description attribute
                            //https://docs.microsoft.com/en-us/windows/win32/adschema/a-description#remarks
                            IsSingleValue = property.Name == "description" ? true : property.IsSingleValued,
                            PropertyLength = property.RangeUpper,
                            PropertyName = property.Name
                        });
                    }
                }
            }
       
            return DirectoryProperties;
        }
    }
}
