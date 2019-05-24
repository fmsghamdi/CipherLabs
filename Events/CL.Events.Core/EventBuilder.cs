using CL.Entity.SyncAD;
using System.Collections.Generic;
using System.Reflection;

namespace CL.Events.Core
{
    public class EventBuilder
    {
        private IEnumerable<DbMapperAD> _mapper;
        private EventTrigger trigger;
        private string _password;
        Assembly assembly;
        public EventBuilder SetDbMapperAd(IEnumerable<DbMapperAD> mapper)
        {
            _mapper = mapper;
            return this;
        }
        public EventBuilder SetAssemblyName(string assemblyPath, string assemblyName)
        {
            //  var dlls = Directory.GetFiles(@"C:\Users\amdnaji.SSO\source\repos\CipherLab\libs").FirstOrDefault();
            assembly = Assembly.LoadFrom(assemblyPath + "\\" + assemblyName + ".dll");
            return this;
        }
        public EventBuilder SetPassword(string password)
        {
            _password = password;
            return this;
        }
        public EventTrigger Build()
        {

            trigger = new EventTrigger(_mapper, assembly, _password);
            return trigger;

        }
    }
}
