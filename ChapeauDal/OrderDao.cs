using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ChapeauDAL;
using ChapeauModel;
using System.Data;
using System.Data.SqlClient;

namespace ChapeauDAL
{
    public class OrderDao : BaseDao
    {
        private MenuItemDao menuItemDao;

        public List<Order> GetLatestFive()
        {
            string query = "SELECT TOP 5 * FROM Orders ORDER BY placementtime DESC";

            DataTable dataTable = ExecuteSelectQuery(query);

            List<Order> orders = ReadTables(dataTable);

            return orders;

        }

        private List<Order> ReadTables(DataTable dataTable)
        {
            List<Order> orders = new List<Order>();

            foreach (DataRow row in dataTable.Rows)
            {
                Order order = new Order()
                {
                    Id = (int)row["orderid"],
                    Number = (int)row["ordernumber"],
                    PlacementTime = (DateTime)row["placementtime"],
                    EmployeeNumber = (int)row["employeenumber"],
                    TableId = (int)row["tableid"],
                    BillId = DBNull.Value.Equals(row["billid"]) ? null : (int)row["billid"]
                };

                orders.Add(order);
            }

            return orders;
        }

        public Order GetOrderWithItems(int orderId)
        {
            string orderQuery = "SELECT * FROM Orders WHERE OrderId = @OrderId";

            DataTable orderDataTable = ExecuteSelectQuery(orderQuery, new SqlParameter("@OrderId", orderId));
            if (orderDataTable.Rows.Count == 0)
            {
                return null; // Order not found
            }

            DataRow orderRow = orderDataTable.Rows[0];

            Order order = new Order()
            {
                Id = (int)orderRow["OrderId"],
                Number = (int)orderRow["OrderNumber"],
                PlacementTime = (DateTime)orderRow["PlacementTime"],
                EmployeeNumber = (int)orderRow["EmployeeNumber"],
                TableId = (int)orderRow["TableId"],
                BillId = DBNull.Value.Equals(orderRow["billid"]) ? null : (int)orderRow["billid"]
            };

            string orderItemsQuery = "SELECT * FROM ORDER_ITEMS WHERE OrderId = @OrderId";
            DataTable orderItemsDataTable = ExecuteSelectQuery(orderItemsQuery, new SqlParameter("@OrderId", orderId));

            foreach (DataRow orderItemRow in orderItemsDataTable.Rows)
            {
                OrderItem orderItem = new OrderItem()
                {
                    OrderItemId = (int)orderItemRow["OrderItemId"],
                    OrderId = (int)orderItemRow["OrderId"],
                    ItemId = (int)orderItemRow["ItemId"],
                    Status = (OrderItemStatus)Enum.Parse(typeof(OrderItemStatus), (string)orderItemRow["Status"]),
                    Count = (int)orderItemRow["Count"],
                    Comment = (string)orderItemRow["Comment"],
                    MenuItem = menuItemDao.GetMenuItemById((int)orderItemRow["ItemId"]),
                };

                order.OrderItems.Add(orderItem);
            }

            return order;
        }
    }
}