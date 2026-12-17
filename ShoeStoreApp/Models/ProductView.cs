using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChudoObuvi.Models
{
    public class ProductView
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; } = null!;
        public string CategoryName { get; set; } = null!;
        public string ManufacturerName { get; set; } = null!;
        public string Composition { get; set; } = null!;
        public string ImagePath { get; set; } = null!;
        public string ImageSource { get; set; } = null!;
        public decimal Price { get; set; }
        public int TotalQuantity { get; set; }
        public bool IsLowStock => TotalQuantity <= 3;
        public string QuantityText => TotalQuantity > 5 ? "много" : "мало";

    }
}
