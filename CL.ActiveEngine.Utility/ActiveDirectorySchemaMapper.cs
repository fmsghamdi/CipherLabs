using System;
using System.Collections.Generic;
using System.DirectoryServices.ActiveDirectory;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CL.ActiveEngine.Utility
{
    public class ActiveDirectorySchemaMapper
    {
        readonly List<ActiveDirectoryProperty> DirectoryProperties;
        public ActiveDirectorySchemaMapper()
        {
            DirectoryProperties = new List<ActiveDirectoryProperty>(); 
        }
        public List<ActiveDirectoryProperty> MapActiveDirectoryProperty(DirectoryContextType contextType)
        {
            var _context = new DirectoryContext(contextType);
            using (var schema = ActiveDirectorySchema.GetSchema(_context))
            {

                using (var userClass = schema.FindClass("user"))
                {

                    var propList = userClass.GetAllProperties();
                    foreach (ActiveDirectorySchemaProperty property in propList)
                    {
                        DirectoryProperties.Add(new ActiveDirectoryProperty
                        {
                            IsSingleValue=property.IsSingleValued,
                            PropertyLength=property.RangeUpper,
                            PropertyName=property.Name
                        });
                    }
                }
            }
            return DirectoryProperties;
        }
    }
}
