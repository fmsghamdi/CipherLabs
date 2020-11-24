using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CL.ActiveEngine.Core.Data.Automation
{
    public class OracleSchemaInformationView : ISchemaInformationView
    {
        /// <summary>
        /// Return All the Synonoums and Views of schema
        /// </summary>
        public string SchemaTableView => "select view_name TABLE_NAME from user_views union select TABLE_NAME FROM user_SYNONYMS";

        public string SchemaColumnView => "SELECT TABLE_NAME,COLUMN_NAME FROM ALL_TAB_COLUMNS where Table_Name =:tableName";

        public string SchemaColumnDateTimeView => "SELECT COLUMN_NAME FROM ALL_TAB_COLUMNS where Table_Name=:table_name and data_type='DATE'";

      

        public string SchemaPKColumnView => "SELECT COLUMN_NAME FROM ALL_TAB_COLUMNS where Table_Name=:table_name";


        public string SchemaOnlyNumberView => "SELECT COLUMN_NAME FROM ALL_TAB_COLUMNS where Table_Name=:table_name and data_type='NUMBER'";

        public string PaginationView => @"SELECT {0},{1}, {2}
                                            FROM (SELECT t.*,
                                            ROW_NUMBER () OVER (ORDER BY t.{0} ASC)
                                            line_number
                                            FROM {4} t)
                                            WHERE line_number BETWEEN :skip AND :take
                                            ORDER BY line_number";

        public string TotalUpdatePageCount => "select count(1) FROM {0} where {1} > :lastRun or {2} > :lastRun";

        public string UpdatePaginationView => @"SELECT {0},{1}, {2}
                                            FROM (SELECT t.*,
                                            ROW_NUMBER () OVER (ORDER BY t.{0} ASC)
                                            line_number
                                            FROM {4} t where  (t.{5} >= :lastRun or t.{6}>=:lastRun))
                                            WHERE line_number BETWEEN :skip AND :take
                                            ORDER BY line_number";

        public string SelectItemView => "select {0} from {1} where {2}=:pk";

        public string SchemaColumnNoDateView => "SELECT COLUMN_NAME FROM ALL_TAB_COLUMNS where Table_Name=:table_name and data_type<>'DATE'";

        public string FindItemByLikeView => "select {0},{1},{2} from {3} where {4} like '%{5}%' and rownum<=20";

        public string FindItemByPkView => "select {0} from {1} where {2}=:pk";

        public string BetweenPaginationView => @"SELECT {0},{1}, {2}
                                            FROM (SELECT t.*,
                                            ROW_NUMBER () OVER (ORDER BY t.{0} ASC)
                                            line_number
                                            FROM {4} t where  (t.{5} between @toRun and @fromRun) or (t.{6} between @toRun and @fromRun))                                                            
                                            WHERE line_number BETWEEN :skip AND :take
                                            ORDER BY line_number";

        public string BetweenPaginationCountView => "select count(1) FROM {0} where ({1} between :fromDate and :toDate) or ({2} between :fromDate and :toDate)";

        public string BetweenPaginationDeprovisionView => @"SELECT {0}
                                            FROM(SELECT t.*,
                                            ROW_NUMBER () OVER (ORDER BY t.{0} ASC)
                                            line_number
                                            FROM {1} t)                                                            
                                            WHERE line_number BETWEEN :skip AND :take
                                            ORDER BY line_number";
    }
}
