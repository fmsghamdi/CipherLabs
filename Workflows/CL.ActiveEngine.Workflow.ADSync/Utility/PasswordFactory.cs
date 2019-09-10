using PasswordGenerator;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CL.ActiveEngine.Workflow.ADSync.Utility
{
    /// <summary>
    /// Utility method used to generate password generator
    /// </summary>
    public class PasswordFactory
    {

        public static IPassword CreatePasswordGenerator()
        {
           
            var passowrd = new Password(8).IncludeNumeric().IncludeLowercase();
            return passowrd;

        }
    }
}
