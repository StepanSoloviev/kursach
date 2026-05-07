using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Qvetok
{
    internal class CartItem
    {
        public int IDT { get; set; }
        public string Name { get; set; }
        public decimal Price { get; set; }
        public int Quantity { get; set; }
        public string ImagePath { get; set; }
        public int IDZ { get; set; }
        public decimal TotalPrice => Price * Quantity;
    }
}
