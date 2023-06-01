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

        public static List<Order> GetLatestFive()
        {
            return orderDao.GetLatestFive();
        }

        public static Order GetOneOrder(int orderId)
        {
            return orderDao.GetOneOrder(orderId);
        }

        public static List<Order> GetOpenOrdersForTable(Table table)
        {
            // use dao to:
            // fetch ORDERS table and filter WHERE TableId = table.TableId AND BillId IS NULL;
            throw new NotImplementedException();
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
    }
}
