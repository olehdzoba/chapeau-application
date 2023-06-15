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
        public DateTime PlacementTime { get; set; }
        public int EmployeeNumber { get; set; }
        public int TableId { get; set; }
        public int? BillId { get; set; }
        public List<OrderItem> OrderItems { get; set; } = new List<OrderItem>();

        public List<OrderItem> FoodItems
        {
            get
            {
                return OrderItems.Where(orderItem => orderItem.MenuItem.Type == MenuItemType.Food).ToList();
            }
        }

        public List<OrderItem> DrinkItems
        {
            get
            {
                return OrderItems.Where(orderItem => orderItem.MenuItem.Type != MenuItemType.Food).ToList();
            }
        }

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

        // in the kitchen/bar orders that are either ready or served considered completed
        public bool IsAnyItemCompleted
        {
            get { return IsAnyItemReady || IsAnyItemServed;  }
        }

        public bool IsAnyItemPreparing
        {
            get 
            {
                return OrderItems.Any(orderItem => orderItem.Status == OrderItemStatus.Preparing);
            }
        }

        public bool IsAnyItemReady
        {
            get
            {
                return OrderItems.Any(orderItem => orderItem.Status == OrderItemStatus.Ready);
            }
        }
        
        public bool IsAnyItemServed
        {
            get
            {
                return OrderItems.Any(orderItem => orderItem.Status == OrderItemStatus.Served);
            }
        }

        public bool ContainsFoodItem
        {
            get 
            {
                return OrderItems.Any(orderItem => orderItem.MenuItem.Type == MenuItemType.Food);
            }
        }

        public bool ContainsDrinkItem
        {
            get 
            { 
                return OrderItems.Any(orderItem => orderItem.MenuItem.Type != MenuItemType.Food);
            }
        }
    }
}
