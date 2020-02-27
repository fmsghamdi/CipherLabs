using System.Collections.Generic;
using System.DirectoryServices.ActiveDirectory;
using System.Linq;

namespace CL.ActiveEngine.Utility
{
    public class UserValidator
    {
        //private readonly DirectoryContext _context;
        //ReadOnlyActiveDirectorySchemaPropertyCollection propList;
        private readonly ActiveDirectorySchemaMapper _schemaMapper;
        public List<ActiveDirectoryProperty> DirectoryProperties { get; private set; }
        public UserValidator(ActiveDirectorySchemaMapper schemaMapper)
        {
            //if (_context is null)
            //    _context = new DirectoryContext(DirectoryContextType.Forest);
            _schemaMapper = schemaMapper;
            DirectoryProperties = _schemaMapper.MapActiveDirectoryProperty(DirectoryContextType.Forest);
        }
        public (string errorMessage, bool isValidLength) ValidatAttributeLength(string attributeName, string value)
        {
            //using (var schema = ActiveDirectorySchema.GetSchema(_context))
            //{
            //    var schemalist = schema;
            //    var userClass = schema.FindClass("user");
            //    if (propList is null)
            //        propList = userClass.GetAllProperties();
            //    foreach (ActiveDirectorySchemaProperty property in propList)
            //    {
            //        if (property.Name.ToLower() == attributeName.ToLower() && property.RangeUpper.HasValue)
            //        {
            //            if (value.Length <= property.RangeUpper)
            //                return ("Valid", true);
            //            else
            //                return ($"the attribute {attributeName} excced the length  {property.RangeUpper} " +
            //                     $"with value {value}", false);
            //        }
            //    }
            //}
            //return ("Valid", true);
            var property = DirectoryProperties.Where(p => p.PropertyName.ToLower() == attributeName.ToLower())
                .FirstOrDefault();

            if (property == null)
                return ("Valid", true);

            if (value.Length <= property.PropertyLength)
                return ("Valid", true);
            else
                return ($"the attribute {attributeName} excced the length  {property.PropertyLength} " +
                     $"with value {value}", false);

        }
        public string TrimAttributeValue(string attributeName, string value)
        {
            //using (var schema = ActiveDirectorySchema.GetSchema(_context))
            //{
            //    var schemalist = schema;
            //    var userClass = schema.FindClass("user");
            //    if (propList is null)
            //        propList = userClass.GetAllProperties();
            //    foreach (ActiveDirectorySchemaProperty property in propList)
            //    {
            //        if (property.Name.ToLower() == attributeName.ToLower() && property.RangeUpper.HasValue)
            //        {
            //            if (value.Length > property.RangeUpper)
            //            {
            //                return value.Substring(0, property.RangeUpper.Value);
            //            }
            //        }
            //    }
            //}
            //return value;
            var property = DirectoryProperties.Where(p => p.PropertyName.ToLower() == attributeName.ToLower())
               .FirstOrDefault();
            if (property.PropertyName.ToLower() == attributeName.ToLower() && property.PropertyLength.HasValue)
            {
                if (value.Length > property.PropertyLength)
                {
                    return value.Substring(0, property.PropertyLength.Value);
                }
            }
            return value;
        }
        public bool IsSingleValue(string attributeName)
        {
            var property = DirectoryProperties.Where(p => p.PropertyName.ToLower() == attributeName.ToLower())
               .FirstOrDefault();
            if (property == null)
                return true; //default value
            return property.IsSingleValue;
        }

    }
}
