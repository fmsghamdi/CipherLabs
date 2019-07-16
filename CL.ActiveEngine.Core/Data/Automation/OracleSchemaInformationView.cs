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

        //        string colum = @" SELECT cols.table_name, cols.column_name
        //    FROM all_constraints cons, all_cons_columns cols
        //   WHERE     cols.table_name = :table_name
        //         AND cons.constraint_type = 'P'
        //         AND cons.constraint_name = cols.constraint_name
        //         AND cons.owner = cols.owner
        //ORDER BY cols.table_name, cols.position";

        public string SchemaPKColumnView => "SELECT COLUMN_NAME FROM ALL_TAB_COLUMNS where Table_Name=:table_name";


        public string SchemaOnlyNumberView => "SELECT COLUMN_NAME FROM ALL_TAB_COLUMNS where Table_Name=:table_name and data_type='NUMBER'";

        public string PaginationView => @"SELECT {0},{1}, {2}
                                            FROM (SELECT t.*,
                                            ROW_NUMBER () OVER (ORDER BY t.{3} ASC)
                                            line_number
                                            FROM {4} t)
                                            WHERE line_number BETWEEN :skip AND :take
                                            ORDER BY line_number";

        public string TotalUpdatePageCount => "select count(1) FROM {0} where entry_date > :date_time or update_date > :date_time";

        public string UpdatePaginationView => @"SELECT {0},{1}, {2}
                                            FROM (SELECT t.*,
                                            ROW_NUMBER () OVER (ORDER BY t.{3} ASC)
                                            line_number
                                            FROM {4} t where  (t.{5} >= :lastRun or t.{6}>=:lastRun))
                                            WHERE line_number BETWEEN :skip AND :take
                                            ORDER BY line_number";

        public string SelectItemView => "select {0} from {1} where {2}=:pk";
    }
}
