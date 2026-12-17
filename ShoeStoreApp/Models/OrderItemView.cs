using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChudoObuvi.Models
{
    public class OrderItemView
    {
        public int StockItemId { get; set; }
        public string ProductName { get; set; } = null!;
        public string ManufacturerName { get; set; } = null!;
        public decimal SizeValue { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal TotalPrice => Quantity * UnitPrice;
    }
}
