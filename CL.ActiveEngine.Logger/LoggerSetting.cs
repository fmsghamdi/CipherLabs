using System;
using System.Collections.Generic;
using System.Text;

namespace CL.ActiveEngine.Logger
{
    public class LoggerSetting
    {
        private readonly string _connectionString;
        private readonly LogSourceOptions _options;
        public LoggerSetting(string connectionString,LogSourceOptions options)
        {
            _connectionString = connectionString;
            _options = options;
        }
        public string ConnectionString { get { return _connectionString; } }
        public LogSourceOptions LogSourceOptions { get { return _options; } }
    }
}
