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
        /// Return All the Anonymous
        /// </summary>
        public string SchemaTableView => "select TABLE_NAME FROM ALL_SYNONYMS where OWNER=:owner";

        public string SchemaColumnView => throw new NotImplementedException();

        public string SchemaColumnDateTimeView => throw new NotImplementedException();

        public string SchemaPKColumnView => throw new NotImplementedException();

        public string SchemaOnlyNumberView => throw new NotImplementedException();
    }
}
