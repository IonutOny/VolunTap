using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VolunTap.Resources.ReusableClasses
{
    public static class UserSession
    {
        public static string? Username { get; set; }
        public static string? Email { get; set; }
        public static string? Password { get; set; }
        public static int? UserID { get; set; }
        public static string? Role { get; set; }
    }

}
