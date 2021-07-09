namespace CL.ActiveEngine.Core.Data.Automation
{
    public class SQLDbParameter : IDbParameter
    {
        public string TableName => "@tableName";

        public string OwnerName => "@owner";

        public string Pk => "@pk";

        public string ColumnList => "@columnList";

        public string PasswordValue => "@passwordValue";

        public string OrderBy => "@orderBy";

        public string CurrentPage => "@currentPage";

        public string PageSize => "@pageSize";

        public string LastRun => "@lastRun";

        public string FromDate => "@fromDate";

        public string ToDate => "@toDate";
    }
}
