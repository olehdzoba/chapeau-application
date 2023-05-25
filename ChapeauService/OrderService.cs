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

        public static List<Order> GetLatestFive()
        {
            return orderDao.GetLatestFive();
        }

        public static Order GetOrderWithItems(int itemId)
        {
            return orderDao.GetOrderWithItems(itemId);
        }
    }
}
