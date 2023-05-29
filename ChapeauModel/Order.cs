using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChapeauModel
{
    public class Order
    {
        public int Id { get; set; }
        public int Number { get; set; }
        public DateTime PlacementTime { get; set; }
        public int EmployeeNumber { get; set; }
        public int TableId { get; set; }
        public int? BillId { get; set; }
        public List<OrderItem> OrderItems { get; set; }

        public decimal TotalPrice
        {
            get
            {
                decimal totalPrice = 0;
                foreach (OrderItem item in OrderItems)
                {
                    totalPrice += item.MenuItem.Price * item.Count;
                }
                return totalPrice;
            }
        }

        public Order()
        {
            OrderItems = new List<OrderItem>();
        }
    }
}
