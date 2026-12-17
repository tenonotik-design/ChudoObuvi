using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChudoObuvi.Models
{
    public static class OrderCart
    {
        public static List<OrderItemView> Items { get; set; } = new List<OrderItemView>();

        public static void Clear()
        {
            Items.Clear();
        }
    }
}
