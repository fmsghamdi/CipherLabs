using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CL.ActiveEngine.Workflow.ADSync
{
    public class InputValidation
    {
        public static bool IsInputValid(string input,int minLength )
        {
            if (input.Length < minLength)
                return false;
            return true;
           
        }
    }
}
