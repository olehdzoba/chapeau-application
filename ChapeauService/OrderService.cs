using ChapeauDAL;
using ChapeauModel;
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

        public static List<Order> GetTodayOrders()
        {
            return orderDao.GetTodayOrders();
        }

        public static Order GetOneOrder(int orderId)
        {
            return orderDao.GetOneOrder(orderId);
        }


        public static List<Order> GetOpenOrdersForTable(Table table)
        {
            
            return orderDao.GetOpenOrdersForTable(table);
        }
        public static int GetLastOrderNumber()
        {
            return orderDao.GetLastOrderNumber();
        }

        public static void PlaceOrder(Order order)
        {
            orderDao.SaveOrder(order);
            orderItemDao.DecreaseItemsFromStock(order.OrderItems);
        }

        public static void UpdateOrderItemsStatus (OrderItem orderItem)
        {
            orderItemDao.UpdateOrderItemStatus(orderItem);
        }

        public static List<Order> GetRunningOrders()
        {
            return orderDao.GetRunningOrders();
        }

        public static List<Order> GetCompletedOrders()
        {
            return orderDao.GetCompletedOrders();
        }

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

        public static void MarkAsServed(OrderItem item)
        {
            orderItemDao.MarkAsServed(item);
        }

        public static void ServedButtonCheck(Table table)
        {
            List<Order> tableOrders = new List<Order>();
            tableOrders = OrderService.GetOpenOrdersForTable(table);

            foreach (Order order in tableOrders)
            {
                foreach (OrderItem Item in order.OrderItems)
                {
                    if (Item.Status == OrderItemStatus.Ready)
                    {
                        OrderService.MarkAsServed(Item);
                    }
                }
            }
        }

       
    }
}
