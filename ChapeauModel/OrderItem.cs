using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChapeauModel
{
    public class OrderItem
    {
        public int OrderItemId { get; set; }
        public int OrderId { get; set; }
        public DateTime PlacementTime { get; set; }
        public OrderItemStatus Status { get; set; }
        public int Count { get; set; }
        public string Comment { get; set; }
        public MenuItem MenuItem { get; set; }

    }
}
