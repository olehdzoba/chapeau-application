using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChapeauModel
{
    internal class OrderItem
    {
        public MenuItem MenuItem { get; set; }
        public OrderItemStatus Status { get; set; }
        public int Count { get; set; }
        public string Comment { get; set; }
    }
}
