using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChapeauModel
{
    public class Order
    {
        public int OrderId { get; set; }

        public DateTime PlacementTime { get; set; }

        public int EmployeeNumber { get; set; }

        public int TableId { get; set; }

        public int? BillId { get; set; }

        public List<OrderItem> OrderItems { get; set; } = new List<OrderItem>();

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

        // in the kitchen/bar orders that are ready or served considered completed
        public bool IsCompleted
        {
            get { return IsReady || IsServed;  }
        }

        public bool IsPreparing
        {
            get 
            {
                return OrderItems.Any(orderItem => orderItem.Status == OrderItemStatus.Preparing);
            }
        }

        public bool IsReady
        {
            get
            {
                return OrderItems.Any(orderItem => orderItem.Status == OrderItemStatus.Ready);
            }
        }
        
        public bool IsServed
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

        public void SetStatus(OrderItemStatus status)
        {
            foreach (OrderItem orderItem in OrderItems)
            {
                orderItem.Status = status;
            }
        }

        public Order ReplaceOrderItems(List<OrderItem> newOrderItems)
        {
            // creating new order to avoid errors with references
            return new Order
            {
                OrderId = OrderId,
                PlacementTime = PlacementTime,
                TableId = TableId,
                BillId = BillId,
                OrderItems = newOrderItems,
            };
        }

        public int AddMenuItem(MenuItem menuItem)
        {
            OrderItem? existingItem = OrderItems.Find(ordered => ordered.MenuItem.ItemId == menuItem.ItemId);

            if (existingItem == null)
            {
                OrderItem orderItem = CreateOrderItem(menuItem);
                OrderItems.Add(orderItem);
                return 1;
            }

            UpdateExistingItem(existingItem, existingItem.Count + 1);
            return existingItem.Count;
        }

        public int RemoveMenuItem(MenuItem menuItem)
        {
            OrderItem? existingItem = OrderItems.Find(ordered => ordered.MenuItem.ItemId == menuItem.ItemId);

            if (existingItem == null) return 0;

            UpdateExistingItem(existingItem, existingItem.Count - 1);
            return existingItem.Count;
        }

        public int CountMenuItems(MenuItem menuItem)
        {
            OrderItem? orderedItem = OrderItems.Find(ordered => ordered.MenuItem.ItemId == menuItem.ItemId);
            return orderedItem == null ? 0 : orderedItem.Count;
        }
        
        private OrderItem CreateOrderItem(MenuItem menuItem)
        {
            return new OrderItem()
            {
                MenuItem = menuItem,
                Status = OrderItemStatus.Opened,
                Count = 1,
                Comment = ""
            };
        }

        private void UpdateExistingItem(OrderItem existingItem, int newCount)
        {
            existingItem.Count = newCount;
            if (existingItem.Count == 0) OrderItems.Remove(existingItem);
        }
    }
}
