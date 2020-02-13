using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CL.ActiveEngine.Core.Extensions
{
    public static class ADAttributeExtension
    {
        public static   bool IncludeAttribute(this string attributeName)
        {
            if (attributeName != "cn" && attributeName != "mail" && attributeName != "employeeID" && attributeName != "userprincipalname")
                return true;
            return false;
        }
    }
}
