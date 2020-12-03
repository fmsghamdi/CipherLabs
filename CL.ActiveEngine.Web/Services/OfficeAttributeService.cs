using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CL.ActiveEngine.Web.Models;
using Microsoft.AspNetCore.Mvc;

namespace CL.ActiveEngine.Web.Services
{
    public class OfficeAttributeService
    {
        public static List<ActiveDirecotryAttribute> AttributeItems()
        {
            var items = new List<ActiveDirecotryAttribute>();
            items.Add(new ActiveDirecotryAttribute { AttributeName = "EmployeeId" });
            items.Add(new ActiveDirecotryAttribute { AttributeName = "DisplayName" });
            items.Add(new ActiveDirecotryAttribute { AttributeName = "Department" });
            items.Add(new ActiveDirecotryAttribute { AttributeName = "UserPrincipalName" });
            items.Add(new ActiveDirecotryAttribute { AttributeName = "MobilePhone" });
            items.Add(new ActiveDirecotryAttribute { AttributeName = "Country" });
            items.Add(new ActiveDirecotryAttribute { AttributeName = "City" });
            items.Add(new ActiveDirecotryAttribute { AttributeName = "CompanyName" });
            items.Add(new ActiveDirecotryAttribute { AttributeName = "GivenName" });
            items.Add(new ActiveDirecotryAttribute { AttributeName = "SurName" });
            items.Add(new ActiveDirecotryAttribute { AttributeName = "JobTitle" });
            items.Add(new ActiveDirecotryAttribute { AttributeName = "State" });
            items.Add(new ActiveDirecotryAttribute { AttributeName = "OtherMails" });
            return items;

        }
        public static List<ActiveDirecotryAttribute> ContactItems()
        {
            var items = new List<ActiveDirecotryAttribute>();
            items.Add(new ActiveDirecotryAttribute { AttributeName = "DisplayName" });
            items.Add(new ActiveDirecotryAttribute { AttributeName = "Department" });
            items.Add(new ActiveDirecotryAttribute { AttributeName = "EmailAddresses" });
            items.Add(new ActiveDirecotryAttribute { AttributeName = "MobilePhone" });
            items.Add(new ActiveDirecotryAttribute { AttributeName = "Country" });
            items.Add(new ActiveDirecotryAttribute { AttributeName = "City" });
            items.Add(new ActiveDirecotryAttribute { AttributeName = "CompanyName" });
            items.Add(new ActiveDirecotryAttribute { AttributeName = "GivenName" });
            items.Add(new ActiveDirecotryAttribute { AttributeName = "SurName" });
            items.Add(new ActiveDirecotryAttribute { AttributeName = "Title" });
            items.Add(new ActiveDirecotryAttribute { AttributeName = "JobTitle" });
            items.Add(new ActiveDirecotryAttribute { AttributeName = "State" });
            return items;
        }
    }
}
