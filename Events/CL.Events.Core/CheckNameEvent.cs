using CL.Entity.SyncAD.Events;
using System.Data.SqlClient;
using System.DirectoryServices.AccountManagement;
using System.Linq;
using System.Text.RegularExpressions;

namespace CL.Events.Core
{
    public class CheckNameEvent : EventBase
    {
        string postFix = "@sso.com";
        public override void ItemAdding(ItemEventProperties itemEventProperties)
        {

            var dataList = itemEventProperties.ItemValueTable("Email");
            string firstName = dataList["FIRST_NAME_S"].ToString();
            string fatherName = dataList["FATHER_NAME_S"].ToString();
            string midName = dataList["MID_NAME_S"].ToString();
            string lastName = dataList["LAST_NAME_S"].ToString();
          
            var userResult = ApplyRole(firstName, fatherName, midName, lastName);
            if (!userResult.IsEventValide)
                itemEventProperties.RiseError(userResult.EventMessage);
            else
            {
                //Update user email
                itemEventProperties.Update("Email", userResult.EventMessage.ToLower() + postFix);
                //Update cn
                itemEventProperties.Update("CommonName", userResult.EventMessage.ToLower());
                //Update UserPrincipleName
                itemEventProperties.Update("PrincipalName", userResult.EventMessage.ToLower());
                //Get user name Initials
                string initName = itemEventProperties.GetItem("Initials").ToString();
                itemEventProperties.Update("Initials", initName.TakeChar(1).ToUpper());
                string displayName = string.Concat(firstName.ToUpper(), " ", initName.TakeChar(1).ToUpper(), " .", lastName.ToUpper());
                itemEventProperties.Update("DisplayName", displayName);
            }
            base.ItemAdding(itemEventProperties);

        }
        public override void ItemAdded(ItemEventProperties itemEventProperties)
        {
            //1- Get user data
            var userEMail = itemEventProperties.GetItem("Email");
            //2- Save data to database
            using (SqlConnection connection = new SqlConnection("Server=.;Database=UQU;Trusted_Connection=True;MultipleActiveResultSets=true"))
            {
                connection.Open();
                using (SqlCommand command = new SqlCommand())
                {
                    command.Connection = connection;
                    command.CommandText = "INSERT INTO [dbo].[UserMail] ([Mail]) VALUES (@mail)";
                    command.Parameters.AddWithValue("@mail", userEMail + postFix);
                    command.ExecuteNonQuery();
                }
            }
            base.ItemAdded(itemEventProperties);

        }
        public override void ItemUpdating(ItemEventProperties itemEventProperties)
        {
            //Update user email
            itemEventProperties.RemoveItem("Email");
            //Update cn
            itemEventProperties.RemoveItem("CommonName");
            //Update UserPrincipleName
            itemEventProperties.RemoveItem("PrincipalName");
            itemEventProperties.RemoveItem("Initials");

            base.ItemUpdating(itemEventProperties);
        }

        private  EventResult ApplyRole(string firstName, string fatherName, string midName, string lastName)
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
                if (lastName.Substring(0, 2) == "al") //take the reset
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
