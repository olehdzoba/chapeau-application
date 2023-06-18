using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChapeauModel
{
    public class Bill
    {
        const decimal LowVatRate = 0.9m;
        const decimal HighVatRate = 0.21m;

        public int BillId { get; set; }
        
        // TODO: payment time is unset 
        public DateTime PaymentTime { get; set; } = DateTime.Now;

        public PaymentType PaymentType { get; set; }
        
        public decimal TipAmount { get; set; } 

        public string Feedback { get; set; }

        public Order FinalOrder { get; set; }

        public decimal LowVat
        {
            get
            {
                decimal lowVat = 0;
                foreach (OrderItem orderItem in FinalOrder.OrderItems)
                {
                    if (orderItem.MenuItem.Type != MenuItemType.AlcoholicDrink)
                        lowVat += orderItem.MenuItem.Price * LowVatRate;
                }
                return lowVat;
            }
        }

        public decimal HighVat
        {
            get
            {
                decimal highVat = 0;
                foreach (OrderItem orderItem in FinalOrder.OrderItems)
                {
                    if (orderItem.MenuItem.Type == MenuItemType.AlcoholicDrink)
                        highVat += orderItem.MenuItem.Price * HighVatRate;
                }

                return highVat;
            }
        }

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
                }
                else
                {
                    existingItem.Count += orderItem.Count;
                }

            }
        }
    }
}
