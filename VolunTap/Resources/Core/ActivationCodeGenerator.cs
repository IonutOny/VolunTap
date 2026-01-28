using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VolunTap.Resources.ReusableClasses
{
    public class ActivationCodeGenerator
    {
        public static string Generate()
        {
            Random random = new Random();
            return random.Next(100000, 999999).ToString(); // Cod intre 100000 si 999999
        }
    }

}
