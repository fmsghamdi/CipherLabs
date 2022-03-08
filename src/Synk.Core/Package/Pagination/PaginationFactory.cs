using CL.ActiveEngine.Core.Models;
using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CL.ActiveEngine.Core.Package.Pagination
{
    public class PaginationFactory
    {
        public static PaginationBase CreateDataPagination(DbType dbType,DbCommand command)
        {
            if (dbType == DbType.SQLServer)
                return new SqlDataPagination(command);
            else 
            return new OracleDataPagination(command);
        }
    }
}
