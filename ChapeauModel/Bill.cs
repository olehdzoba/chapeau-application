using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChapeauModel
{
    public class Bill
    {

        public int BillId { get; set; }
        public DateTime PaymentTime { get; set; } = DateTime.Now;
        public PaymentType Type { get; set; }
        public decimal TipAmount { get; set; }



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

            }
            decimal totalPrice = CalculateTotalPrice();
        }
        public decimal CalculateTotalPrice()
            {
                decimal totalPrice = 0;
            if (FinalOrder == null || FinalOrder.OrderItems.Count == 0)
            {
                return 0;
            }
                foreach (OrderItem orderItem in FinalOrder.OrderItems)
                {
                    decimal itemTotal = orderItem.MenuItem.Price * orderItem.Count;
                    totalPrice += itemTotal;
                }

                return totalPrice;
            }
        public decimal CalculateTotalByItemType(MenuItemType itemType)
        {
            decimal total = 0;
            if (FinalOrder == null || FinalOrder.OrderItems.Count == 0)
            {
                return 0;
            }
            foreach (OrderItem orderItem in FinalOrder.OrderItems)
            {
                if (orderItem.MenuItem.Type == itemType)
                {
                    decimal itemTotal = orderItem.MenuItem.Price * orderItem.Count;
                    total += itemTotal;
                }
            }

            return total;
        }
    }
}
