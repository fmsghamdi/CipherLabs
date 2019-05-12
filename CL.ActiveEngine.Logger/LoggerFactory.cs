using Serilog;
using Serilog.Sinks.MSSqlServer;
using System.Collections.ObjectModel;
using System.Data;

namespace CL.ActiveEngine.Logger
{
    //Handle the log factory
    public class LoggerFactory
    {
        public static ILogger CreateDbLogger(LoggerSetting setting)
        {
            //var file = File.CreateText(@"c:\logs\log.txt");
            //Serilog.Debugging.SelfLog.Enable(TextWriter.Synchronized(file));
            //var logger=  new LoggerConfiguration().WriteTo.Console().CreateLogger();
            var logDB = setting.ConnectionString;// @"Server=localhost;Database=ActiveEngineDb;Trusted_Connection=True;";
            var logConfig = LogConfig(setting.LogSourceOptions);
            var log = new LoggerConfiguration()
                // .WriteTo.Logger(lg => lg
                //.Filter.ByIncludingOnly(lc => lc.Properties.ContainsKey("data"))
                .WriteTo.MSSqlServer(
                    connectionString: logDB,
                    tableName: logConfig.tableName,
                    autoCreateSqlTable: true,
                    columnOptions: logConfig.options
                // ,columnOptions: opts
                ).WriteTo.Console()
                .CreateLogger();
            return log;
        }
        private static (string tableName, ColumnOptions options) LogConfig(LogSourceOptions options)
        {

            var columnOptions = new ColumnOptions();
            columnOptions.Store.Remove(StandardColumn.Properties);
            columnOptions.Store.Add(StandardColumn.LogEvent);
            if (options == LogSourceOptions.SyncLog)
            {
                columnOptions.AdditionalDataColumns = new Collection<DataColumn>
            {
                new DataColumn {
                    DataType = typeof (int), ColumnName = "Attempt"
                },
                new DataColumn {
                    DataType = typeof (bool), ColumnName = "Fixed"
                },
                 new DataColumn {
                    DataType = typeof (int), ColumnName = "ActionType"
                },
                  new DataColumn {
                    DataType = typeof (string), ColumnName = "ItemID"
                },
                  new DataColumn {
                    DataType = typeof (string), ColumnName = "ParentID"
                },
                   new DataColumn {
                    DataType = typeof (string), ColumnName = "Data"
                }
            };

                return ("SyncLog", columnOptions);
            }
            if (options == LogSourceOptions.TimerLog)
            {
                columnOptions.AdditionalDataColumns = new Collection<DataColumn>
                {
                    new DataColumn {DataType = typeof (string), ColumnName = "Data"}
                };
                return ("TimerLog", columnOptions);
            }
            return (null, null);
        }
    }
}
