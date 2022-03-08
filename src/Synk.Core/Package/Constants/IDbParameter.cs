namespace CL.ActiveEngine.Core.Data.Automation
{
    /// <summary>
    /// Parameter list based on provider
    /// </summary>
    public interface IDbParameter
    {
        string TableName { get; }
        string OwnerName { get; }
        string Pk { get; }
        string ColumnList { get; }
        string LastRun { get; }
        string PasswordValue { get; }       
        string OrderBy { get; }
        string CurrentPage { get; }
        string PageSize { get; }
        string FromDate { get; }
        string ToDate { get; }
      
    }
}
