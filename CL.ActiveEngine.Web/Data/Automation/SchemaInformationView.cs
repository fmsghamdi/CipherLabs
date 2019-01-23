using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CL.ActiveEngine.Web.Data.Automation
{
    /// <summary>
    /// Display MetaData about Database
    /// </summary>
    public class SchemaInformationView
    {
        public const string SchemaTableView = "select TABLE_NAME from INFORMATION_SCHEMA.TABLES";
        public const string SchemaColumnView = "select * from INFORMATION_SCHEMA.COLUMNS where Table_Name=@tableName";
    }
}
