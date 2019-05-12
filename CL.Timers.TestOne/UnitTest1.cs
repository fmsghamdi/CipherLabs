using CL.ActiveEngine.Logger;
using CL.Timers.Core;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Reflection;

namespace CL.Timers.TestOne
{
    [TestClass]
    public class UnitTest1
    {
        [TestMethod]
        public void TestMethod1()
        {
           var logger= LoggerFactory.CreateDbLogger(LogSourceOptions.TimerLog);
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
        }
    }
}
