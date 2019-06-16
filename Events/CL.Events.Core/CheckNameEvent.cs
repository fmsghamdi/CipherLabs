using CL.Entity.SyncAD.Events;
using Oracle.ManagedDataAccess.Client;
using System;
using System.Data.SqlClient;
using System.DirectoryServices.AccountManagement;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;

namespace CL.Events.Core
{
    public class CheckNameEvent : EventBase
    {
        string postFix = "@uqu.edu.sa";
        public override void ItemAdding(ItemEventProperties itemEventProperties)
        {

            var dataList = itemEventProperties.ItemValueTable("Email");
            var employeeType = itemEventProperties.GetItem("EmployeeType");
            if (employeeType == "instructor")
                itemEventProperties.Update("EmployeeType", "1");
            if (employeeType == "employee")
                itemEventProperties.Update("EmployeeType", "2");
            if (employeeType == "collaborator")
                itemEventProperties.Update("EmployeeType", "4");
            if (employeeType == "contractor")
                itemEventProperties.Update("EmployeeType", "5");

            string firstName = dataList["FIRST_NAME_S"].ToString();
            string fatherName = dataList["FATHER_NAME_S"].ToString();
            string midName = dataList["MID_NAME_S"].ToString();
            string lastName = dataList["LAST_NAME_S"].ToString();

            //remove white spaces
            var userResult = ApplyRole(firstName.Replace(" ", ""), 
                fatherName.Replace(" ", ""), midName.Replace(" ", ""), 
                lastName.Replace(" ", ""));
            if (!userResult.IsEventValide)
                itemEventProperties.RiseError(userResult.EventMessage);
            else
            {
                //Update user email
                itemEventProperties.Update("Email", userResult.EventMessage.ToLower() + postFix);
                //Update cn
                itemEventProperties.Update("CommonName", userResult.EventMessage.ToLower());
                //Update UserPrincipleName
                itemEventProperties.Update("PrincipalName", userResult.EventMessage.ToLower() + postFix);
                //Get user name Initials
                string initName = itemEventProperties.GetItem("Initials").ToString();
                itemEventProperties.Update("Initials", initName.TakeChar(1));
                string displayName = CultureInfo.CurrentCulture.TextInfo.ToTitleCase(string.Concat(firstName, " ", initName.TakeChar(1), " .", lastName));
                itemEventProperties.Update("DisplayName", displayName);
            }
            base.ItemAdding(itemEventProperties);

        }
        public override void ItemAdded(ItemEventProperties itemEventProperties)
        {


            //var userEMail = itemEventProperties.GetItem("CommonName");
            //var nationalID = itemEventProperties.GetItem("NationalID");
            //var employeeID = itemEventProperties.GetItem("EmployeeID");
            //var mobileNo = itemEventProperties.GetItem("Mobile");
            //var userNameArabic = itemEventProperties.GetItem("EmployeeName");
            //var userNameEnglish = itemEventProperties.GetItem("DisplayName");
            //var employeeType = itemEventProperties.GetItem("EmployeeType");
            //string conStr = "Data Source=(DESCRIPTION =(ADDRESS = (PROTOCOL = TCP)(HOST = uqu-scan)(PORT = 1521))(CONNECT_DATA =(SERVER = DEDICATED)(SERVICE_NAME = uquprod)));User ID=sharepoint;Password=SHAREPOINT#22";
            //using (OracleConnection connection = new OracleConnection(conStr))
            //{
            //    connection.Open();
            //    int roleID = 2;
            //    if (employeeType == "1" || employeeType == "2")
            //        roleID = 2;
            //    if (employeeType == "4")
            //        roleID = 3;
            //    if (employeeType == "5")
            //        roleID = 4;

            //    using (var cmd = connection.CreateCommand())
            //    {
            //        cmd.CommandText = "insert into NET_NEW_MAIL (USER_ID,NATIONAL_ID,MOBILE_NO,EMPLOYEE_NAME,EMPLOYEE_NAME_S,ENTRY_DATE,ROLE_ID,USER_NAME,ENTRY_USER) values(:USER_ID,:NATIONAL_ID,:MOBILE_NO,:EMPLOYEE_NAME,:EMPLOYEE_NAME_S,:ENTRY_DATE,:ROLE_ID,:USER_NAME,:ENTRY_USER) ";
            //        cmd.Parameters.Add(":USER_ID", employeeID);
            //        cmd.Parameters.Add(":NATIONAL_ID", nationalID);
            //        cmd.Parameters.Add(":MOBILE_NO", mobileNo);
            //        cmd.Parameters.Add(":EMPLOYEE_NAME", userNameArabic);
            //        cmd.Parameters.Add(":EMPLOYEE_NAME_S", userNameEnglish);
            //        cmd.Parameters.Add(":ENTRY_DATE", DateTime.Now);
            //        cmd.Parameters.Add(":ROLE_ID", roleID);
            //        cmd.Parameters.Add(":USER_NAME", userEMail);
            //        cmd.Parameters.Add(":ENTRY_USER", 324);
            //        cmd.ExecuteNonQuery();
            //    }
            //}
            //base.ItemAdded(itemEventProperties);

        }
        public override void ItemUpdating(ItemEventProperties itemEventProperties)
        {
            //get item list 
            var dataList = itemEventProperties.ItemValueTable("Email");
            string initName = itemEventProperties.GetItem("Initials").ToString();
            itemEventProperties.Update("Initials", initName.TakeChar(1));
            //Update email
            string firstName = dataList["FIRST_NAME_S"].ToString();
            string fatherName = dataList["FATHER_NAME_S"].ToString();
            string midName = dataList["MID_NAME_S"].ToString();
            string lastName = dataList["LAST_NAME_S"].ToString();
           string displayName = CultureInfo.CurrentCulture.TextInfo.ToTitleCase(string.Concat(firstName, " ", initName.TakeChar(1), " .", lastName));
            itemEventProperties.Update("DisplayName", displayName);

            //Remove All Computed Value
            //remove user email
            itemEventProperties.RemoveItem("Email");
            //Update cn
            itemEventProperties.RemoveItem("CommonName");
            //Update UserPrincipleName
            itemEventProperties.RemoveItem("PrincipalName");
            //Remove EmployeeType
            itemEventProperties.RemoveItem("EmployeeType");
            //itemEventProperties.RemoveItem("Initials");
            //itemEventProperties.RemoveItem("DisplayName");

            base.ItemUpdating(itemEventProperties);
        }

        private EventResult ApplyRole(string firstName, string fatherName, string midName, string lastName)
        {
            Regex regex = new Regex("^[a-zA-Z ]+$");
            string name = (firstName + fatherName + midName + lastName).Trim();
            if (!regex.IsMatch(name))
                return new EventResult { IsEventValide = false, EventMessage = "Non english violation in the name (" + name + " )" };
            //First Role
            //fist letter first name +first letter scond name + sure name without AL
            string emailName = firstName.TakeChar(1) + fatherName.TakeChar(1) + LastNameNoAL(lastName);
            bool emailexist = false;
            emailexist = CheckIfMailExist(emailName);

            if (emailexist) //move to next step
            {
                //Second rule
                //fist letter first name +first letter scond name + sure name with AL
                emailName = firstName.TakeChar(1) + fatherName.TakeChar(1) + LastNameWithAL(lastName);
                emailexist = CheckIfMailExist(emailName);
            }
            else
                return new EventResult { IsEventValide = true, EventMessage = emailName };

            if (emailexist)
            {
                //Third rule
                //fist letter first name +first letter scond name + sure name without AL
                emailName = firstName.TakeChar(1) + fatherName.TakeChar(1) + midName.TakeChar(1) + LastNameNoAL(lastName);
                emailexist = CheckIfMailExist(emailName);
            }
            else
                return new EventResult { IsEventValide = true, EventMessage = emailName };

            if (emailexist)
            {
                //Forth rule
                //fist letter first name +first letter scond name + sure name without AL
                emailName = firstName.TakeChar(1) + fatherName.TakeChar(1) + midName.TakeChar(1) + LastNameWithAL(lastName);
                emailexist = CheckIfMailExist(emailName);
            }
            else
                return new EventResult { IsEventValide = true, EventMessage = emailName };

            if (emailexist)
            {
                //Fifth rule
                //first +second letter first name +first +second letter scond name + sure name without AL
                emailName = firstName.TakeChar(2) + fatherName.TakeChar(1) + LastNameNoAL(lastName);
                emailexist = CheckIfMailExist(emailName);
            }
            else
                return new EventResult { IsEventValide = true, EventMessage = emailName };


            if (emailexist)
            {
                //sixth rule
                //first +second letter first name +first +second letter scond name + sure name with AL
                emailName = firstName.TakeChar(2) + fatherName.TakeChar(1) + LastNameWithAL(lastName);
                emailexist = CheckIfMailExist(emailName);
            }
            else
                return new EventResult { IsEventValide = true, EventMessage = emailName };
            if (emailexist)
            {
                //Seventh rule
                //first +second letter first name +first +second letter scond name + sure name with AL
                emailName = firstName.TakeChar(2) + fatherName.TakeChar(2) + LastNameNoAL(lastName);
                emailexist = CheckIfMailExist(emailName);
            }
            if (emailexist)
            {
                //Eigth rule
                //first +second letter first name +first +second letter scond name + sure name with AL
                emailName = firstName.TakeChar(2) + fatherName.TakeChar(2) + LastNameWithAL(lastName);
                emailexist = CheckIfMailExist(emailName);
            }
            else
                return new EventResult { IsEventValide = true, EventMessage = emailName };
            return new EventResult { IsEventValide = false, EventMessage = "User policy violation, email not exist" };
        }

        private static string LastNameWithAL(string lastName)
        {
            return lastName; //With AL
        }

        private static string LastNameNoAL(string lastName)
        {
            if (lastName.Length == 3)
                return lastName;
            if (lastName.Length > 3)
            {
                if (lastName.Substring(0, 2).ToLower() == "al") //take the reset
                    return string.Concat(lastName.Skip(2));
            }
            return lastName;
        }
        private static bool CheckIfMailExist(string mailPattern)
        {
            using (PrincipalContext context = new PrincipalContext(ContextType.Domain))
            {
                using (UserPrincipal insUserPrincipal = UserPrincipal.FindByIdentity(context, mailPattern))
                {
                    return insUserPrincipal != null;
                }
            }

        }
    }
}
