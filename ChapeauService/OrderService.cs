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

        private static List<Order> cachedRunningOrders = new List<Order>();
        private static List<Order> cachedCompletedOrders = new List<Order>();

        public static List<Order> GetOpenedOrders(Table table)
        {
            
            return orderDao.GetOpenedOrders(table);
        }

        public static List<Order> GetRunningOrders(out bool areSameOrders)
        {
            List<Order> newOrders = orderDao.GetRunningOrders();
            areSameOrders = AreOrdersSame(newOrders, cachedRunningOrders);
            if (!areSameOrders) cachedRunningOrders = newOrders;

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
            if (!areSameOrders) cachedCompletedOrders = newOrders;

            return newOrders;
        }

        public static List<Order> GetTodaysCompletedOrders()
        {
            // overload to allow default value for out ref
            return GetTodaysCompletedOrders(out bool _);
        }

        public static void SaveOrder(Order order)
        {
            List<OrderItem> foodItems = order.OrderItems.Where(orderItem => orderItem.MenuItem.Type == MenuItemType.Food).ToList();
            List<OrderItem> drinkItems = order.OrderItems.Where(orderItem => orderItem.MenuItem.Type != MenuItemType.Food).ToList();

            // seperate food and drink orders for kitchen and bar views
            if (foodItems.Count > 0) orderDao.SaveOrder(order.ReplaceOrderItems(foodItems));
            if (drinkItems.Count > 0) orderDao.SaveOrder(order.ReplaceOrderItems(drinkItems));
        }

        public static void SaveBill(Bill bill)
        {
            orderDao.SaveBill(bill);
        }

        public static async Task<int> CountOrderItemsByStatus(Table table, OrderItemStatus status)
        {
            return await orderDao.CountOrderItemsByStatus(table, status);
        }

        public static void UpdateOrderStatus(Order order, OrderItemStatus status)
        {
            orderDao.UpdateOrderStatus(order, status);
        }

        public static void ServeTableOrders(Table table)
        {
            List<Order> tableOrders = GetOpenedOrders(table);

            foreach (Order order in tableOrders)
            {
                if (order.IsReady) orderDao.UpdateOrderStatus(order, OrderItemStatus.Served);
            }
        }
        
        public static List<Order> FilterOrders(List<Order> allOrders, KitchenBarMode kitchenBarMode)
        {
            List<Order> filteredOrders = new List<Order>();
            foreach (Order order in allOrders)
            {
                bool isAppropriateOrder = (kitchenBarMode == KitchenBarMode.Kitchen && order.IsFoodOrder) ||
                        (kitchenBarMode == KitchenBarMode.Bar && order.IsDrinkOrder);

                if (isAppropriateOrder) filteredOrders.Add(order);
            }

            return filteredOrders;
        }

        private static bool AreOrdersSame(List<Order> orders1, List<Order> orders2)
        {
            if (orders1.Count != orders2.Count) return false;

            HashSet<int> orderIds1 = new HashSet<int>(orders1.Select(order => order.OrderId));
            HashSet<int> orderIds2 = new HashSet<int>(orders2.Select(order => order.OrderId));

            return orderIds1.SetEquals(orderIds2);
        }
    }
}
