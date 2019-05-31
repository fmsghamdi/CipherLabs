using CL.Entity.SyncAD;
using CL.Entity.SyncAD.Events;
using System;
using System.Collections.Generic;
using System.Reflection;

namespace CL.Events.Core
{
    public class EventTrigger
    {
        private readonly ItemEventProperties itemProperties;
        private readonly Assembly assembly;
        public EventTrigger(IEnumerable<DbMapperAD> mapper, Assembly _assembly,string password)
        {

            itemProperties = new ItemEventProperties(mapper,password);
            assembly = _assembly;
        }
        
        public void OnAdding()
        {
            foreach (var type in assembly.DefinedTypes)
            {
                if (type.BaseType.Name == ("EventBase"))
                {
                    var method = type.GetMethod("ItemAdding");
                    var obj = Activator.CreateInstance(type);
                    method.Invoke(obj, new object[] { itemProperties });
                }
            }
        }
        public void OnAdded()
        {
            foreach (var type in assembly.DefinedTypes)
            {
                if (type.BaseType.Name == ("EventBase"))
                {
                    var method = type.GetMethod("ItemAdded");
                    var obj = Activator.CreateInstance(type);
                    method.Invoke(obj, new object[] { itemProperties });
                }
            }
        }
        public void OnUpdating()
        {
            foreach (var type in assembly.DefinedTypes)
            {
                if (type.BaseType.Name == ("EventBase"))
                {
                    var method = type.GetMethod("ItemUpdating");
                    var obj = Activator.CreateInstance(type);
                    method.Invoke(obj, new object[] { itemProperties });
                }
            }
        }
        public void OnUpdated()
        {

        }
        public EventResult EventValidate()
        {
            return itemProperties.EventValidateResult();
        }
    }
}
