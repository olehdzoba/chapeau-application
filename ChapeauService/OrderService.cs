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

        public static void SaveOrder(Order order)
        {
            orderDao.SaveOrder(order);
        }

        public static void SaveBill(Bill bill)
        {
            orderDao.SaveBill(bill);
        }

        public static async Task<int> CountOrderItemsByStatus(Table table, OrderItemStatus status)
        {
            return await orderDao.CountOrderItemsByStatus(table, status);
        }

        public static int TestCount(Table table, OrderItemStatus status)
        {
            return orderDao.TestCount(table, status);
        }

        public static void UpdateOrderStatus(Order order, OrderItemStatus status)
        {
            orderDao.UpdateOrderStatus(order, status);
        }

        public static void ServeTableOrders(Table table)
        {
            List<Order> tableOrders = GetOpenOrders(table);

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
                // if order does not contain appropriate item we don't use it
                bool isAppropriateOrder = (kitchenBarMode == KitchenBarMode.Kitchen && order.ContainsFoodItem) ||
                        (kitchenBarMode == KitchenBarMode.Bar && order.ContainsDrinkItem);

                if (isAppropriateOrder)
                {
                    List<OrderItem> appropriateItems = kitchenBarMode == KitchenBarMode.Kitchen ? 
                        order.FoodItems : order.DrinkItems;

                    Order validOrder = order.ReplaceOrderItems(appropriateItems);
                    filteredOrders.Add(validOrder);
                }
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
