namespace CL.ActiveEngine.Core.Data.Automation
{
    public class SQLDbParameter : IDbParameter
    {
        public string TableName => "@tableName";

        public string OwnerName => "@owner";
    }
}
