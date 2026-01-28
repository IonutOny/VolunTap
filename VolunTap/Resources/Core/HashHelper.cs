using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Security.Cryptography;

namespace VolunTap.Resources.ReusableClasses
{
    public static class HashHelper
    {
        public static string HashPasswordMD5(string password)
        {
            using (var md5 = MD5.Create())
            {
                // Generare hash
                var bytes = md5.ComputeHash(Encoding.UTF8.GetBytes(password));

                // Convertire hash la string hexadecimal
                return BitConverter.ToString(bytes).Replace("-", "").ToLower();
            }
        }
    }
}
