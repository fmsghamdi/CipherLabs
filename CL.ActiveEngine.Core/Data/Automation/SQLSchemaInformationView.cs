namespace CL.ActiveEngine.Core.Data.Automation
{
    /// <summary>
    /// Display MetaData about Database
    /// </summary>
    public class SQLSchemaInformationView : ISchemaInformationView
    {
        ///// <summary>
        ///// Get All Table list
        ///// </summary>
        //public const string SchemaTableView = "select TABLE_NAME from INFORMATION_SCHEMA.TABLES";

        ///// <summary>
        ///// Get All columns list based on table name
        ///// </summary>
        //public const string SchemaColumnView = "select * from INFORMATION_SCHEMA.COLUMNS where Table_Name=@tableName";
        ///// <summary>
        ///// Get all datetime column based on table name
        ///// </summary>
        //public const string SchemaColumnDateTimeView = "select COLUMN_NAME from INFORMATION_SCHEMA.COLUMNS" +
        //    " where DATA_TYPE='datetime' and TABLE_NAME=@tableName";
        ///// <summary>
        ///// Get Primart Key list based on Table
        ///// </summary>
        //public const string SchemaPKColumnView = "select COLUMN_NAME from INFORMATION_SCHEMA.KEY_COLUMN_USAGE where TABLE_NAME = @tableName";

        ///// <summary>
        ///// Get Only Numbers data type columns
        ///// </summary>
        //public const string ScemaNumbersView = "select COLUMN_NAME from INFORMATION_SCHEMA.COLUMNS" +
        //    " where TABLE_NAME=@tableName and(DATA_TYPE= 'float' or DATA_TYPE = 'int')";
        public string SchemaTableView => "select TABLE_NAME from INFORMATION_SCHEMA.TABLES";

        public string SchemaColumnView => "select * from INFORMATION_SCHEMA.COLUMNS where Table_Name=@tableName";

        public string SchemaColumnDateTimeView => "select COLUMN_NAME from INFORMATION_SCHEMA.COLUMNS" +
                                                 " where DATA_TYPE='datetime' and TABLE_NAME=@tableName";

        public string SchemaPKColumnView => "select COLUMN_NAME from INFORMATION_SCHEMA.COLUMNS where TABLE_NAME = @tableName";

        public string SchemaOnlyNumberView => "select COLUMN_NAME from INFORMATION_SCHEMA.COLUMNS" +
                                              " where TABLE_NAME=@tableName and(DATA_TYPE= 'float' or DATA_TYPE = 'int')";

      

        public string TotalUpdatePageCount => "select count(1) from {0} where {1} > @lastRun or ({2} is not null and {2}> @lastRun )";

        

        public string SelectItemView => "select {0} from {1} where {2}=@pk";

        public string SchemaColumnNoDateView => "select COLUMN_NAME from INFORMATION_SCHEMA.COLUMNS where DATA_TYPE <>'datetime' and TABLE_NAME=@tableName";

        public string FindItemByLikeView => "select top 20 {0},{1},{2} from {3} where {4} like '%{5}%'";

        public string FindItemByPkView => "select {0} from {1} where {2}=@pk";

        #region Pagination
        public string PaginationView => "select {0} from {1} order by {2} offset @currentPage * @pageSize rows fetch next @pageSize rows only";
        public string BetweenPaginationView => "select {0} from {1}  where ({2} between @fromDate and @toDate) or ({3} between @fromDate  and @toDate) order by {4} offset @currentPage*@pageSize rows fetch next @pagesize rows only";

        public string UpdatePaginationView => "select {0} from {1}  where {2} > @lastRun  or ({3} > @lastRun ) order by {4} offset @currentPage*@pageSize rows fetch next @pagesize rows only";
        #endregion
        /// <summary>
        /// Count the From To To bewteen date pagination
        /// </summary>
        public string BetweenPaginationCountView => "select count(1) FROM {0} where ({1} between @fromDate and @toDate) or ({2} between @fromDate and @toDate)";

        public string BetweenPaginationDeprovisionView => "select {0} from {1}  offset @currentPage*@pageSize rows fetch next @pagesize rows only";
    }
}
