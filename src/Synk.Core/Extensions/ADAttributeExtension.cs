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
        public static string ConvertDomainToPath(this string domainName)
        {
            if (domainName == null)
                throw new ArgumentNullException(nameof(domainName));
            //split domain
            var dcList = domainName.Split('.');
            StringBuilder builder = new StringBuilder();
            for (int i = 0; i < dcList.Length; i++)
            {
                builder.Append("DC=");
                builder.Append(dcList[i]);
                if (i < dcList.Length - 1)
                    builder.Append(",");
            }
            return builder.ToString();
        }
    }
}
