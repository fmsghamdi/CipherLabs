using CL.Entity.SyncAD;
using CL.Entity.SyncAD.Events;
using System.Collections.Generic;
using System.Reflection;

namespace CL.Events.Core
{
    public class EventBuilder
    {
        private IEnumerable<DbMapperAD> _mapper;
        private readonly ItemEventProperties itemProperties;
        private EventTrigger trigger;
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
        public EventTrigger Build()
        {

            trigger = new EventTrigger(_mapper, assembly);
            return trigger;

        }
    }
}
