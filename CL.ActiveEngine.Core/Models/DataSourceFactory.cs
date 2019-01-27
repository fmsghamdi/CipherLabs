using CL.ActiveEngine.Core.Models;
using System.Collections.Generic;

namespace CL.ActiveEngine.Core.Factory
{
    public class DataSourceFactory
    {
        public static IEnumerable<DataSourceType> GetDataSourceList()
        {
            return new List<DataSourceType>
            {
                new DataSourceType{DataSourceID=1,DataSourceName="SQL Server"},
                new DataSourceType{DataSourceID=2,DataSourceName="Oracle"}
            };
        }
    }
}
