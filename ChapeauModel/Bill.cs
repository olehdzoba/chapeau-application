using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChapeauModel
{
    public class Bill
    {
        public Order FinalOrder { get; set; }

        public void AddOrder(Order order)
        {
            if (FinalOrder == null)
            {
                FinalOrder = order;
                return;
            }

            foreach (OrderItem orderItem in order.OrderItems)
            {
                OrderItem? existingItem = FinalOrder.OrderItems.Find(o => o.MenuItem.ItemId == orderItem.MenuItem.ItemId);

                if (existingItem == null) 
                {
                    FinalOrder.OrderItems.Add(orderItem);
                } else
                {
                    existingItem.Count += orderItem.Count;
                }
            }//TODO; add the calculations here, and only call tehm once in BillingView ;D
        }
    }
}
