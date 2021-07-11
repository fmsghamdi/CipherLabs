namespace CL.ActiveEngine.Core.Data.Automation
{
    /// <summary>
    /// Abstraction layer for Schema driver (oracle and sql server)
    /// </summary>
    public interface ISchemaInformationView
    {
        /// <summary>
        /// Get All Table list
        /// </summary>
        string SchemaTableView { get; }

        /// <summary>
        /// Get All columns list based on table name
        /// </summary>
        string SchemaColumnView { get; }
        /// <summary>
        /// Get all datetime column based on table name
        /// </summary>
        string SchemaColumnDateTimeView { get; }
        string SchemaColumnNoDateView { get; }
        /// <summary>
        /// Get Primart Key list based on Table
        /// </summary>
        string SchemaPKColumnView { get; }
        /// <summary>
        /// Get Only Numbers data type columns
        /// </summary>
        string SchemaOnlyNumberView { get; }
        string PaginationView { get; }
        string TotalUpdatePageCount { get; }
        string UpdatePaginationView { get; }
        string SelectItemView { get; }
        /// <summary>
        /// View used to retrive item information
        /// </summary>
        string FindItemByLikeView { get; }
        /// <summary>
        /// </summary>
        string FindItemByPkView { get; }
        /// <summary>
        /// Allow Start from Sync
        /// </summary>
        string BetweenPaginationView { get; }
        string BetweenPaginationCountView { get; }
        string BetweenPaginationDeprovisionView { get; }
    }
}
