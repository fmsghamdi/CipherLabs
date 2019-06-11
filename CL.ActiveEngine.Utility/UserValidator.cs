using System.DirectoryServices.ActiveDirectory;

namespace CL.ActiveEngine.Utility
{
    public class UserValidator
    {
        private readonly DirectoryContext _context;
        ReadOnlyActiveDirectorySchemaPropertyCollection propList;
        public UserValidator()
        {
            if (_context is null)
                _context = new DirectoryContext(DirectoryContextType.Forest);
        }
        public (string errorMessage, bool isValidLength) ValidatAttributeLength(string attributeName, string value)
        {
            using (var schema = ActiveDirectorySchema.GetSchema(_context))
            {
                var schemalist = schema;
                var userClass = schema.FindClass("user");
                if (propList is null)
                    propList = userClass.GetAllProperties();
                foreach (ActiveDirectorySchemaProperty property in propList)
                {
                    if (property.Name.ToLower() == attributeName.ToLower() && property.RangeUpper.HasValue)
                    {
                        if (value.Length <= property.RangeUpper)
                            return ("Valid", true);
                        else
                            return ($"the attribute {attributeName} excced the length  {property.RangeUpper} " +
                                 $"with value {value}", false);
                    }
                }
            }
            return ("Valid", true);
        }
        public string TrimAttributeValue(string attributeName, string value)
        {
            using (var schema = ActiveDirectorySchema.GetSchema(_context))
            {
                var schemalist = schema;
                var userClass = schema.FindClass("user");
                if (propList is null)
                    propList = userClass.GetAllProperties();
                foreach (ActiveDirectorySchemaProperty property in propList)
                {
                    if (property.Name.ToLower() == attributeName.ToLower() && property.RangeUpper.HasValue)
                    {
                        if (value.Length > property.RangeUpper)
                        {
                            return value.Substring(0, property.RangeUpper.Value);
                        }
                    }
                }
            }
            return value;
        }

    }
}
