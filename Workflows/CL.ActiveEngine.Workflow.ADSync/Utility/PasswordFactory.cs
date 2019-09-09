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

        public static PasswordGenerator CreatePasswordGenerator()
        {
            PasswordGenerator _passwordGenerator;
            _passwordGenerator = new PasswordGenerator(8).IncludeNumeric().IncludeLowercase();
            return _passwordGenerator;

        }
    }
}
