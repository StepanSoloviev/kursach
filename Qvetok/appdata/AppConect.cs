using Qvetok;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Qvetok.AppData
{
    internal class AppConect
    {
        public static QvetEntities2 model0db;
        public static int CurrentUserId { get; set; } = 0;
        public static string CurrentUserRole { get; set; }
        public static bool IsAdmin { get; set; }
    }
}
