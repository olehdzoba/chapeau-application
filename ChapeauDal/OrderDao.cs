using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ChapeauDAL;
using ChapeauModel;
using System.Data;
using System.Data.SqlClient;
using System.Xml.Linq;
using System.Configuration;
using System.Collections;

namespace ChapeauDAL
{
    public class OrderDao : BaseDao
    {
        private OrderItemDao orderItemDao = new OrderItemDao();

        public List<Order> GetTodayOrders()
        {
            string query = "SELECT * FROM Orders WHERE CAST(PlacementTime AS DATE) = CAST(GETDATE() AS DATE) ORDER BY PlacementTime ASC";

            DataTable dataTable = ExecuteSelectQuery(query);

            List<Order> orders = ReadTables(dataTable);

            return orders;

        }
        
        public List<Order> GetOpenOrdersForTable(Table table)
        {
            string query = @"SELECT * FROM ORDERS WHERE TableId = @TableId AND BillId IS NULL";

            DataTable dataTable = ExecuteSelectQuery(query, new SqlParameter[]
            {
                new SqlParameter("@TableId", table.TableId)
            }) ;

            List<Order> orders = ReadTables(dataTable);

            foreach (Order order in orders)
            {
                order.OrderItems = orderItemDao.GetOrderItems(order);
            }

            return orders;
        }

        public Order GetOneOrder(int orderId)
        {
            string query = @"SELECT OrderId, OrderNumber, PlacementTime, EmployeeNumber, TableId, BillId 
                                FROM ORDERS
                                WHERE OrderId = @OrderId";

            DataTable dataTable = ExecuteSelectQuery(query, new SqlParameter("@OrderId", orderId));
            if (dataTable.Rows.Count == 0) return null;

            DataRow row = dataTable.Rows[0];

            Order order = new Order()
            {
                Id = (int)row["OrderId"],
                Number = (int)row["OrderNumber"],
                PlacementTime = (DateTime)row["PlacementTime"],
                EmployeeNumber = (int)row["EmployeeNumber"],
                TableId = (int)row["TableId"],
                BillId = DBNull.Value.Equals(row["BillId"]) ? null : (int)row["BillId"]
            };

            order.OrderItems = orderItemDao.GetOrderItems(order);

            return order;
        }

        public int GetLastOrderNumber()
        {
            string query = "SELECT TOP 1 OrderNumber FROM ORDERS ORDER BY OrderNumber DESC;";
            return (int)ExecuteSelectQuery(query).Rows[0][0];
        }

        public List<Order> GetOpenOrdersForSelectedTable(Table selectedTable)
        {
            throw new NotImplementedException();

            // in service layer

            // list of order items (OrderItem)
            // pizza x 2 (Order: PlacementTime = 12:45; OrderItem: Count = 2, MenuItem = Pizza)
            // pizza x 1 (Order: PlacementTime = 12:55; OrderItem: Count = 1, MenuItem = Pizza)


            // => pizza x 3 (Order: PlacementTime = ?; OrderItem: Count = 3, MenuItem = Pizza)

            // ---------------------------------------------------

            // 1) iterate over all order items from all order for the selected table
            // 1) foreach (Order in Orders)
            // foreach (OrderItem in Order.OrderItems)
            // ...

            // 1) [ all order items from all orders ] (List<OrderItem>) ({1, 2, 3}).Concat({1, 2, 3}) -> {1,2,3,1,2,3}

            // 2) [ reducted order item ] - create empty list for items with optimized count
            // 2) take order item from that list 1
            // 2) if order item (orderItem.MenuItem.ItemId) exists in list 2
            // then you add this item count to item count of existing item in the list 2
            // 2) if does not exist
            // then just add it to the list 2

            // 3) return this optimzed list 2


            // in design ui take this list 2 and display in ListView (waiting time



            //string query = @"
            //SELECT O.PlacementTime, M.Name, OI.Count, OI.Status
            //FROM ORDERS AS O
            //INNER JOIN ORDER_ITEMS AS OI ON O.OrderId = OI.OrderId
            //INNER JOIN MENU_ITEMS AS M ON OI.ItemId = M.ItemId
            //WHERE O.TableId = @TableId AND O.BillId IS NULL";

            //DataTable dataTable = ExecuteSelectQuery(query, new SqlParameter("TableId", selectedTable.TableId));

            //List<Order> orders = ReadTables(dataTable);

            //foreach(Order order in orders)
            //{
            //    order.OrderItems = orderItemDao.GetOrderItems(order);
            //}

            //return orders;
        }

        public void SaveOrder(Order order)
        {
            string query = @"INSERT INTO ORDERS (OrderNumber, PlacementTime, EmployeeNumber, TableId) 
	                            VALUES (@OrderNumber, @PlacementTime, @EmployeeNumber, @TableId)";

            object scalar = ExecuteEditQuery(query, new SqlParameter[]
            {
                new SqlParameter("@OrderNumber", order.Number),
                new SqlParameter("@PlacementTime", order.PlacementTime),
                new SqlParameter("@EmployeeNumber", order.EmployeeNumber),
                new SqlParameter("@TableId", order.TableId),
            }, true);

            // sql server returns id as decimal (no idea why)
            int orderId = decimal.ToInt32((decimal)scalar);

            orderItemDao.SaveOrderItems(orderId, order.OrderItems);
        }

        private List<Order> ReadTables(DataTable dataTable)
        {
            List<Order> orders = new List<Order>();

            foreach (DataRow row in dataTable.Rows)
            {
                Order order = new Order()
                {
                    Id = (int)row["OrderId"],
                    Number = (int)row["OrderNumber"],
                    PlacementTime = (DateTime)row["PlacementTime"],
                    EmployeeNumber = (int)row["EmployeeNumber"],
                    TableId = (int)row["TableId"],
                    BillId = DBNull.Value.Equals(row["BillId"]) ? null : (int)row["BillId"]
                };

                orders.Add(order);
            }

            return orders;
        }

    }
}