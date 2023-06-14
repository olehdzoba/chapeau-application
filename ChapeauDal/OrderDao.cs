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
using System.Runtime.InteropServices;

namespace ChapeauDAL
{
    public class OrderDao : BaseDao
    {
        private OrderItemDao orderItemDao = new OrderItemDao();

        public List<Order> GetTodayOrders() // add boolean parameter, if you want running orders or completed orders, and return me list depending on that.
        {
            string query = @"
        SELECT 
            o.OrderId, o.OrderNumber, o.PlacementTime, o.EmployeeNumber, o.TableId, o.BillId,
            oi.OrderItemId, oi.Status, oi.Count, oi.Comment, oi.ItemId,
            mi.ItemId, mi.Name, mi.ShortName, mi.StockQuantity, mi.Type, mi.Price, mi.Vat, mi.CategoryCode
        FROM
            Orders o
            JOIN Order_Items oi ON o.OrderId = oi.OrderId
            JOIN Menu_Items mi ON oi.ItemId = mi.ItemId
        WHERE
            CONVERT(DATE, o.PlacementTime AT TIME ZONE 'Central European Standard Time') = CONVERT(DATE, SYSDATETIMEOFFSET() AT TIME ZONE 'Central European Standard Time')
        ORDER BY
            o.OrderId, oi.OrderItemId";

            DataTable dataTable = ExecuteSelectQuery(query);

            List<Order> orders = ReadTables(dataTable);

            return orders;

        }

        public List<Order> GetOpenOrdersForTable(Table table)
        {
            if(table == null)
            {
                throw new Exception("My exception for null table");
            }
            
            string query = @"SELECT o.OrderId, o.OrderNumber, o.PlacementTime, o.EmployeeNumber, o.TableId, o.BillId, oi.OrderItemId, oi.Status,
                  oi.Count, oi.Comment, oi.ItemId, mi.ItemId, mi.Name, mi.ShortName, mi.StockQuantity, mi.Type, mi.Price, mi.Vat, mi.CategoryCode
              FROM Orders o
              JOIN Order_Items oi ON o.OrderId = oi.OrderId
              JOIN Menu_Items mi ON oi.ItemId = mi.ItemId
              WHERE
              TableId = @TableId AND BillId IS NULL";

           

            DataTable dataTable = ExecuteSelectQuery(query, new SqlParameter[]
            {
                new SqlParameter("@TableId", table.TableId)
            });

            List<Order> orders = ReadTables1(dataTable);

            return orders;
        }

        public int GetLastOrderNumber()
        {
            string query = "SELECT TOP 1 OrderNumber FROM ORDERS ORDER BY OrderNumber DESC;";
            return (int)ExecuteSelectQuery(query).Rows[0][0];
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
            order.Id = decimal.ToInt32((decimal)scalar);

            orderItemDao.SaveOrderItems(order);
        }


        private bool CloseOrder(Bill bill)
        {

            string query2 = @"UPDATE ORDERS SET BillId = @BillId WHERE TableId = @TableId";
            object scalar2 = ExecuteEditQuery(query2, new SqlParameter[]
                {
                    new SqlParameter("@BillId",bill.BillId),
                    new SqlParameter("@TableId",bill.FinalOrder.TableId)
                });

            return true;
        }
        public bool SaveBill(Bill bill)
        {


            string query = @"INSERT INTO BILLS (PaymentTime, PaymentType, TipAmount) 
                    VALUES (@PaymentTime, @PaymentType, @TipAmount)";

            object scalar = ExecuteEditQuery(query, new SqlParameter[]
            {
                new SqlParameter("@PaymentTime", bill.PaymentTime),
                new SqlParameter("@PaymentType", bill.Type),
                new SqlParameter("@TipAmount", bill.TipAmount),
            }, true);

            if (scalar == null)
            {
                return false;
            }
            bill.BillId = int.Parse(scalar.ToString());
            return CloseOrder(bill);
        }

        private List<Order> ReadTables1(DataTable dataTable)
        {
            
            List<Order> orders = new List<Order>();
           
            foreach (DataRow row in dataTable.Rows)
            {
                int orderId = (int)row["OrderId"];

                Order order = orders.FirstOrDefault(o => o.Id == orderId);

                if (order == null)
                {
                    order = new Order()
                    {
                        Id = orderId,
                        Number = (int)row["OrderNumber"],
                        PlacementTime = (DateTime)row["PlacementTime"],
                        EmployeeNumber = (int)row["EmployeeNumber"],
                        TableId = (int)row["TableId"],
                        BillId = DBNull.Value.Equals(row["BillId"]) ? null : (int)row["BillId"],
                        OrderItems = new List<OrderItem>()
                    };

                    orders.Add(order);
                }

                OrderItem orderItem = new OrderItem()
                {
                    OrderItemId = (int)row["OrderItemId"],
                    OrderId = orderId,
                    Status = (OrderItemStatus)Enum.Parse(typeof(OrderItemStatus), row["Status"].ToString()),
                    Count = (int)row["Count"],
                    Comment = row["Comment"].ToString(),
                    MenuItem = new MenuItem()
                    {
                        ItemId = (int)row["ItemId"],
                        Name = row["Name"].ToString(),
                        ShortName = row["ShortName"].ToString(),
                        StockQuantity = (int)row["StockQuantity"],
                        Type = (MenuItemType)Enum.Parse(typeof(MenuItemType), row["Type"].ToString()),
                        Price = (decimal)row["Price"],
                        Vat = (double)row["Vat"],
                    }
                };

                order.OrderItems.Add(orderItem);
            }

            return orders;
        }


        private List<Order> ReadTables(DataTable dataTable)
        {
            List<Order> orders = new List<Order>();

            foreach (DataRow row in dataTable.Rows)
            {
                int orderId = (int)row["OrderId"];

                Order order = orders.FirstOrDefault(o => o.Id == orderId);

                if (order == null)
                {
                    order = new Order()
                    {
                        Id = orderId,
                        Number = (int)row["OrderNumber"],
                        PlacementTime = (DateTime)row["PlacementTime"],
                        EmployeeNumber = (int)row["EmployeeNumber"],
                        TableId = (int)row["TableId"],
                        BillId = DBNull.Value.Equals(row["BillId"]) ? null : (int)row["BillId"],
                        OrderItems = new List<OrderItem>()
                    };

                    orders.Add(order);
                }

                OrderItem orderItem = new OrderItem()
                {
                    OrderItemId = (int)row["OrderItemId"],
                    OrderId = orderId,
                    Status = (OrderItemStatus)Enum.Parse(typeof(OrderItemStatus), row["Status"].ToString()),
                    Count = (int)row["Count"],
                    Comment = row["Comment"].ToString(),
                    MenuItem = new MenuItem()
                    {
                        ItemId = (int)row["ItemId"],
                        Name = row["Name"].ToString(),
                        ShortName = row["ShortName"].ToString(),
                        StockQuantity = (int)row["StockQuantity"],
                        Type = (MenuItemType)Enum.Parse(typeof(MenuItemType), row["Type"].ToString()),
                        Price = (decimal)row["Price"],
                        Vat = (double)row["Vat"],
                    }
                };

                order.OrderItems.Add(orderItem);
            }

            return orders;
        }

        public List<Order> GetRunningOrders()
        {
            string query = @"
        SELECT 
            o.OrderId, o.OrderNumber, o.PlacementTime, o.EmployeeNumber, o.TableId, o.BillId,
            oi.OrderItemId, oi.Status, oi.Count, oi.Comment, oi.ItemId,
            mi.ItemId, mi.Name, mi.ShortName, mi.StockQuantity, mi.Type, mi.Price, mi.Vat, mi.CategoryCode
        FROM
            Orders o
            JOIN Order_Items oi ON o.OrderId = oi.OrderId
            JOIN Menu_Items mi ON oi.ItemId = mi.ItemId
        WHERE
            oi.Status = @Status1 OR oi.Status = @Status2";

            // Parameters for the query
            SqlParameter[] parameters = new SqlParameter[]
            {
        new SqlParameter("@Status1", OrderItemStatus.Opened.ToString()),
        new SqlParameter("@Status2", OrderItemStatus.Preparing.ToString())
            };

            DataTable dataTable = ExecuteSelectQuery(query, parameters);
            List<Order> runningOrders = ReadTables(dataTable);
            return runningOrders;
        }


        public List<Order> GetCompletedOrders()
        {
            string query = @"
        SELECT 
            o.OrderId, o.OrderNumber, o.PlacementTime, o.EmployeeNumber, o.TableId, o.BillId,
            oi.OrderItemId, oi.Status, oi.Count, oi.Comment, oi.ItemId,
            mi.ItemId, mi.Name, mi.ShortName, mi.StockQuantity, mi.Type, mi.Price, mi.Vat, mi.CategoryCode
        FROM
            Orders o
            JOIN Order_Items oi ON o.OrderId = oi.OrderId
            JOIN Menu_Items mi ON oi.ItemId = mi.ItemId
        WHERE
            oi.Status = @Status1 OR oi.Status = @Status2";

            // Parameters for the query
            SqlParameter[] parameters = new SqlParameter[]
            {
        new SqlParameter("@Status1", OrderItemStatus.Ready.ToString()),
        new SqlParameter("@Status2", OrderItemStatus.Served.ToString())
            };

            DataTable dataTable = ExecuteSelectQuery(query, parameters);
            List<Order> completedOrders = ReadTables(dataTable);
            return completedOrders;
        }
    }
}