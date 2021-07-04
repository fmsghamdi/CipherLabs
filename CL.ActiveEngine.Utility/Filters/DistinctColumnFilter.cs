using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CL.ActiveEngine.Utility.Filters
{
    public class DistinctColumnFilter
    {

        public string RemoveFullPaginationDuplicatColumns(string pkName, string attributeColumns, string passwordSuffixName, string orderByName, string tableName, string viewName)
        {
            //first ungroup columns
            var columngroups = attributeColumns.Split(',');
            var columnsList = columngroups.ToList();
            columnsList.Add(pkName);
            columnsList.Add(orderByName);
            columnsList.Add(passwordSuffixName);
            var columnsArray = columnsList.GroupBy(s => s).Select(s => s.First()).ToArray();
            var columnsString = string.Join(",", columnsArray.Where(s => s !=null));


            return string.Format(viewName, columnsString, tableName, pkName);//Order by primary key
        }
        public string RemovePartialPaginationDuplicatColumns(string viewName, string tableName, string pkName, string attributeColumns, string passwordSuffixName, string orderBy, string lastUpdate)
        {
            //schemaDb.BetweenPaginationView, setting.PkName
            //               , setting.ColumnsName, setting.PasswordSuffixName ?? "0", setting.TableName, setting.OrderByName, setting.UpdateByName
            var columngroups = attributeColumns.Split(',');
            var columnsList = columngroups.ToList();
            columnsList.Add(pkName);
            columnsList.Add(passwordSuffixName);
            columnsList.Add(orderBy);
            columnsList.Add(lastUpdate);
            var columnsArray = columnsList.GroupBy(s => s).Select(s => s.First()).ToArray();
            var columnsString = string.Join(",", columnsArray);
            return string.Format(viewName, columnsString, tableName, orderBy, lastUpdate, pkName);
        }
    }
}
