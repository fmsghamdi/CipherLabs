using System;
using System.Reflection;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace CL.Timer.Core.Test
{
    [TestClass]
    public class UnitTest1
    {
        [TestMethod]
        public void TestMethod1()
        {
            Assembly assembly = Assembly.LoadFrom(@"C:\Users\amdnaji.SSO\source\repos\CipherLab\Timers\CL.Timer.Test\bin\Debug\CL.Timer.Test.dll");
            foreach (var type in assembly.DefinedTypes)
            {
                if (type.BaseType.Name == ("BaseTimer"))
                {
                    var method = type.GetMethod("Execute");
                    var obj = Activator.CreateInstance(type);
                    method.Invoke(obj, null);
                }
            }
        }
    }
}
