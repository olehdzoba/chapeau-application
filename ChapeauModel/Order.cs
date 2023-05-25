using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChapeauModel
{
    public class Order
    {
        public List<OrderItem> OrderItems { get; set; }
        public int Id { get; set; }
        public int Number { get; set; }
        public DateTime PlacementTime { get; set; }
        public int EmployeeNumber { get; set; }
        public int BillId { get; set; }

        public Order()
        {
            OrderItems = new List<OrderItem>();
        }
    }
}
