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

        public static List<Order> GetOpenOrdersForTable(Table selectedTable)
        {
            List<Order> orders = new List<Order>();

            OrderItemDao orderItemDao = new OrderItemDao();

            string connectionString = ConfigurationManager.ConnectionStrings["ChapeauDatabase"].ConnectionString;

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();

                string query = @"
              SELECT O.OrderId, O.EmployeeNumber, M.Name, M.Price, M.VAT, M.Type
              FROM ORDERS AS O
              INNER JOIN ORDER_ITEMS AS OI ON O.OrderId = OI.OrderId
              INNER JOIN MENU_ITEMS AS M ON OI.ItemId = M.ItemId
              WHERE O.TableId = @TableId AND O.BillId IS NULL";


                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@TableId", selectedTable.TableId);

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            Order order = new Order()
                            {
                                Id = reader.GetInt32(reader.GetOrdinal("OrderId")),
                                EmployeeNumber = reader.GetInt32(reader.GetOrdinal("EmployeeNumber")),
                            };

                            MenuItem menuItem = new MenuItem()
                            {
                                Name = reader.GetString(reader.GetOrdinal("Name")),
                                Price = reader.GetDecimal(reader.GetOrdinal("Price")),
                                Vat = reader.GetDouble(reader.GetOrdinal("VAT")),
                                Type = GetMenuItemType(reader.GetString(reader.GetOrdinal("Type"))),
                            };

                            OrderItem orderItem = new OrderItem()
                            {
                                MenuItem = menuItem
                            };

                            order.OrderItems.Add(orderItem);

                            orders.Add(order);
                        }
                    }
                }
            }  return orders;
        }


        private static MenuItemType GetMenuItemType(string type)
        {
            switch (type.ToLower())
            {
                case "food":
                    return MenuItemType.Food;
                case "nonalcoholicdrink":
                    return MenuItemType.NonAlcoholicDrink;
                case "alcoholicdrink":
                    return MenuItemType.AlcoholicDrink;
                default:
                    throw new ArgumentException("Invalid MenuItemType value.");
            }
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