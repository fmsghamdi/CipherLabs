using CL.ActiveEngine.Logger;
using CL.Timers.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace CL.Timer.Test
{
    class Program
    {
        static void Main(string[] args)
        {
            string connectionString = "Server=.;Database=ActiveEngineDb;Trusted_Connection=True;MultipleActiveResultSets=true";
            var logSetting = new LoggerSetting(connectionString, LogSourceOptions.TimerLog);
            var logger = LoggerFactory.CreateDbLogger(logSetting);
            //Serilog.Debugging.SelfLog.Enable(Console.Error);
            TimerProperties properties = new TimerProperties("", logger);
            Assembly assembly = Assembly.LoadFrom(@"C:\Users\amdnaji.SSO\source\repos\CipherLab\Timers\CL.Timers.Test\bin\Debug\netstandard2.0\CL.Timers.Test.dll");
            foreach (var type in assembly.DefinedTypes)
            {
                if (type.BaseType.Name == ("BaseTimer"))
                {
                    var method = type.GetMethod("Execute");
                    var obj = Activator.CreateInstance(type);
                    method.Invoke(obj, new[] { properties });
                }
            }
            Console.ReadKey();
        }
    }
}
