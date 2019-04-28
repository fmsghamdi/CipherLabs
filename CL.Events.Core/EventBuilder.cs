using CL.Entity.SyncAD;
using CL.Entity.SyncAD.Events;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;

namespace CL.Events.Core
{
    public class EventBuilder
    {
        private IEnumerable<DbMapperAD> _mapper;
        private ItemEventProperties itemProperties;
        Assembly assembly;
        public EventBuilder SetDbMapperAd(IEnumerable<DbMapperAD> mapper)
        {
            _mapper = mapper;
            return this;
        }
        public EventBuilder SetAssemblyName(string assemblyName)
        {
          //  var dlls = Directory.GetFiles(@"C:\Users\amdnaji.SSO\source\repos\CipherLab\libs").FirstOrDefault();
            assembly = Assembly.LoadFile(assemblyName);
            return this;
        }
        public void Build()
        {
            itemProperties = new ItemEventProperties(_mapper);
            foreach (var type in assembly.DefinedTypes)
            {
                if (type.BaseType.Name==("EventBase"))
                {
                    var method = type.GetMethod("ItemAdding");
                    var obj = Activator.CreateInstance(type);
                    method.Invoke(obj, new object[] { itemProperties });
                }
            }
        }
    }
}
