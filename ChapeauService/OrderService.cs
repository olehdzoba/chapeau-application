using ChapeauDAL;
using ChapeauModel;
using System;
using System.Collections.Generic;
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
    }
}
