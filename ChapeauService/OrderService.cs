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

        //public static Order GetOpenOrdersForSelectedTable(Table table)
        //{
        //    return orderDao.GetOpenOrdersForSelectedTable(table);
        //}

        //public static List<OrderItem> GetAllOrderItemsOfTable(Table table)
        //{
        //    List<OrderItem> AllOrderItems = new List<OrderItem>();
        //    List<OrderItem> reductedOrderItems = new List<OrderItem>();
        //    List<Order> orders = new List<Order>();
        //    AllOrderItems = orderDao.GetOpenOrdersForSelectedTable(table);

        //    //foreach(Order order in orders)
        //    //{
        //    //    foreach(OrderItem item in order.OrderItems)
        //    //    {
        //    //        AllOrderItems.Concat<List<OrderItem> AllOrderItems;
        //    //    }
        //    //}
        //    return AllOrderItems;
            
        //}
    }
}
