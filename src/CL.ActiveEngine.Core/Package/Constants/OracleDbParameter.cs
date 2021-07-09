using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CL.ActiveEngine.Core.Data.Automation
{
    public class OracleDbParameter : IDbParameter
    {
        public string TableName => ":tableName";

        public string OwnerName => ":owner";

        public string Pk => ":pk";

        public string ColumnList => throw new NotImplementedException();

        public string PasswordValue => throw new NotImplementedException();

        public string OrderBy => throw new NotImplementedException();

        public string CurrentPage => throw new NotImplementedException();

        public string PageSize => throw new NotImplementedException();

        public string LastRun => ":lastRun";

        public string FromDate => ":fromDate";

        public string ToDate => ":toDate";
    }
}
