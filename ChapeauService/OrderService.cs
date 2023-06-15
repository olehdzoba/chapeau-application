using ChapeauDAL;
using ChapeauModel;
using ChapeauModel.Enumerations;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChapeauService
{
    public static class OrderService
    {
        private static OrderDao orderDao = new OrderDao();
        private static OrderItemDao orderItemDao = new OrderItemDao();

        private static List<Order> cachedRunningOrders = new List<Order>();
        private static List<Order> cachedCompletedOrders = new List<Order>();

        public static List<Order> GetOpenOrders(Table table)
        {
            
            return orderDao.GetOpenOrders(table);
        }

        public static List<Order> GetRunningOrders(out bool areSameOrders)
        {
            List<Order> newOrders = orderDao.GetRunningOrders();
            areSameOrders = AreOrdersSame(newOrders, cachedRunningOrders);
            cachedRunningOrders = newOrders;
            return newOrders;
        }
        public static List<Order> GetRunningOrders()
        {
            // overload to allow default value for out ref
            return GetRunningOrders(out bool _);
        }

        public static List<Order> GetTodaysCompletedOrders(out bool areSameOrders)
        {
            List<Order> newOrders = orderDao.GetTodaysCompletedOrders();
            areSameOrders = AreOrdersSame(newOrders, cachedCompletedOrders);
            cachedCompletedOrders = newOrders;
            return newOrders;
        }

        public static List<Order> GetTodaysCompletedOrders()
        {
            // overload to allow default value for out ref
            return GetTodaysCompletedOrders(out bool _);
        }

        // TODO: move to model >>>>
        public static int IncreaseOrderItem(Order order, MenuItem menuItem)
        {
            OrderItem? existingItem = order.OrderItems.Find(ordered => ordered.MenuItem.ItemId == menuItem.ItemId);

            if (existingItem == null)
            {
                CreateOrderItem(order, menuItem);
                return 1;
            } 
            
            UpdateExistingItem(order, existingItem, existingItem.Count + 1);
            return existingItem.Count;
        }

        public static int DescreaseOrderItem(Order order, MenuItem menuItem)
        {
            OrderItem? existingItem = order.OrderItems.Find(ordered => ordered.MenuItem.ItemId == menuItem.ItemId);

            if (existingItem == null) return 0;
            
            UpdateExistingItem(order, existingItem, existingItem.Count - 1);
            return existingItem.Count;
        }

        public static void CreateOrderItem(Order order, MenuItem menuItem)
        {
            OrderItem ordered = new OrderItem()
            {
                MenuItem = menuItem,
                Status = OrderItemStatus.Opened,
                Count = 1,
                Comment = ""
            };

            order.OrderItems.Add(ordered);
        }

        public static void UpdateExistingItem(Order order, OrderItem existingItem, int newCount)
        {
            existingItem.Count = newCount;
            if (existingItem.Count == 0) order.OrderItems.Remove(existingItem);
        }

        // <<<<
        public static void PlaceOrder(Order order)
        {
            orderDao.SaveOrder(order);
            orderItemDao.DecreaseItemsFromStock(order.OrderItems);
        }

        public static void MarkAsServed(OrderItem item)
        {
            orderItemDao.MarkAsServed(item);
        }

        // TODO: weird
        public static void ServedButtonCheck(Table table)
        {
            List<Order> tableOrders = GetOpenOrders(table);

            foreach (Order order in tableOrders)
            {
                foreach (OrderItem Item in order.OrderItems)
                {
                    if (Item.Status == OrderItemStatus.Ready)
                    {
                        MarkAsServed(Item);
                    }
                }
            }
        }
        public static void UpdateOrderItemsStatus(OrderItem orderItem)
        {
            orderItemDao.UpdateOrderItemStatus(orderItem);
        }

        public static List<Order> FilterOrders(List<Order> allOrders, KitchenBarMode kitchenBarMode)
        {
            List<Order> filteredOrders = new List<Order>();
            foreach (Order order in allOrders)
            {
                // if order does not contain appropriate item we don't use it
                bool isAppropriateOrder = (kitchenBarMode == KitchenBarMode.Kitchen && order.ContainsFoodItem) ||
                        (kitchenBarMode == KitchenBarMode.Bar && order.ContainsDrinkItem);

                if (isAppropriateOrder)
                {
                    List<OrderItem> appropriateItems = kitchenBarMode == KitchenBarMode.Kitchen ? 
                        order.FoodItems : order.DrinkItems;

                    Order validOrder = ReplaceOrderItems(order, appropriateItems);
                    filteredOrders.Add(validOrder);
                }
            }

            return filteredOrders;
        }
        
        private static Order ReplaceOrderItems(Order order, List<OrderItem> newOrderItems)
        {
            // creating new order to avoid errors with references
            return new Order
            {
                Id = order.Id,
                PlacementTime = order.PlacementTime,
                TableId = order.TableId,
                BillId = order.BillId,
                OrderItems = newOrderItems,
            };
        }

        private static bool AreOrdersSame(List<Order> orders1, List<Order> orders2)
        {
            if (orders1.Count != orders2.Count) return false;

            HashSet<int> orderIds1 = new HashSet<int>(orders1.Select(order => order.Id));
            HashSet<int> orderIds2 = new HashSet<int>(orders2.Select(order => order.Id));

            return orderIds1.SetEquals(orderIds2);
        }
    }
}
