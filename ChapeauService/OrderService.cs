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
