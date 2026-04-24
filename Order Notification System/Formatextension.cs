using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Order_Notification_System
{
    internal static class Formatextension
    {
        
            public static string FormatOrderMessage(this string order)
            {
                return $"ORDER => {order.ToUpper()}";
            }
        
    }
}
