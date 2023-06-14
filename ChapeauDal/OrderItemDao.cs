using ChapeauModel;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChapeauDAL
{
    public class OrderItemDao : BaseDao
    {
        private MenuItemDao menuItemDao = new MenuItemDao();

        public List<OrderItem> GetOrderItems(Order order)
        {
            List<OrderItem> orderItems = new List<OrderItem>();

            string query = "SELECT OrderItemId, Status, Count, Comment, OrderId, ItemId FROM ORDER_ITEMS WHERE OrderId = @OrderId";
            DataTable dataTable = ExecuteSelectQuery(query, new SqlParameter("@OrderId", order.Id));

            foreach (DataRow row in dataTable.Rows)
            {
                OrderItem orderItem = new OrderItem()
                {
                    OrderItemId = (int)row["OrderItemId"],
                    OrderId = (int)row["OrderId"],
                    //ItemId = (int)row["ItemId"],
                    Status = (OrderItemStatus)Enum.Parse(typeof(OrderItemStatus), (string)row["Status"]),
                    Count = (int)row["Count"],
                    Comment = (string)row["Comment"],
                    MenuItem = menuItemDao.GetMenuItemById((int)row["ItemId"]),
                };

                orderItems.Add(orderItem);
            }

            return orderItems;
        }

        public void SaveOrderItems(Order order)
        {
            string query = @"INSERT INTO ORDER_ITEMS (OrderId, ItemId, Status, Count, Comment)
                                VALUES (@OrderId, @ItemId, @Status, @Count, @Comment)";

            foreach (OrderItem orderItem in order.OrderItems)
            {
                ExecuteEditQuery(query, new SqlParameter[]
                {
                    new SqlParameter("@OrderId", order.Id),
                    new SqlParameter("@ItemId", orderItem.MenuItem.ItemId),
                    new SqlParameter("@Status", orderItem.Status.ToString()),
                    new SqlParameter("@Count", orderItem.Count),
                    new SqlParameter("@Comment", orderItem.Comment)
                });
            }
        }

        public void MarkAsServed(OrderItem item)
        {
            string query = @"UPDATE ORDER_ITEMS SET Status = @newStatus WHERE OrderItemId = @ItemId";
            ExecuteEditQuery(query, new SqlParameter[]
            {
                new SqlParameter("newStatus", OrderItemStatus.Served.ToString()),
                new SqlParameter("ItemId", item.OrderItemId)
            });
        }

        public void DecreaseItemsFromStock(List<OrderItem> orderItems)
        {
            string query = @"UPDATE MENU_ITEMS SET StockQuantity = @StockQuantity
                                WHERE ItemId = @ItemId";

            foreach (OrderItem orderItem in orderItems)
            {
                ExecuteEditQuery(query, new SqlParameter[]
                {
                    new SqlParameter("@ItemId", orderItem.MenuItem.ItemId),
                    new SqlParameter("@StockQuantity", orderItem.MenuItem.StockQuantity - orderItem.Count),
                });
            }
        }

        public void UpdateOrderItemStatus(OrderItem orderItem)
        {
            string query = @"UPDATE Order_Items SET Status = @Status WHERE OrderItemId = @OrderItemId";

            ExecuteEditQuery(query, new SqlParameter[]
            {
        new SqlParameter("@Status", orderItem.Status.ToString()),
        new SqlParameter("@OrderItemId", orderItem.OrderItemId)
            });
        }


        public List<OrderItem> ReadTables(DataTable dataTable)
        {
            List<OrderItem> orderItems = new List<OrderItem>();

            foreach (DataRow row in dataTable.Rows)
            {
                OrderItem orderItem = new OrderItem()
                {
                    OrderItemId = (int)row["OrderItemId"],
                    OrderId = (int)row["OrderId"],
                    //ItemId = (int)row["ItemId"],
                    Status = (OrderItemStatus)Enum.Parse(typeof(OrderItemStatus), (string)row["Status"]),
                    Count = (int)row["Count"],
                    Comment = (string)row["Comment"],
                    MenuItem = menuItemDao.GetMenuItemById((int)row["ItemId"]),
                };

                orderItems.Add(orderItem);
            }

            return orderItems;
        }
    }
}
