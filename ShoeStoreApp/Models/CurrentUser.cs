using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChudoObuvi.Models
{
    public class CurrentUser
    {
        public static int UserId { get; set; }
        public static string FullName { get; set; } = string.Empty;
        public static string Login { get; set; } = string.Empty;
        public static string Role { get; set; } = string.Empty;

        public static bool IsAuthorized => !string.IsNullOrEmpty(Login);
        public static bool IsManager => Role == "Менеджер" || Role == "Администратор";
        public static bool IsAdmin => Role == "Администратор";
    }
}
