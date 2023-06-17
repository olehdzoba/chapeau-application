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
        public List<Order> GetOpenOrders(Table table)
        {
            string query = @"
                SELECT
                    O.OrderId, O.PlacementTime, O.EmployeeNumber, O.TableId, O.BillId,
                    OI.OrderItemId, OI.Status, OI.Count, OI.Comment, OI.ItemId,
                    MI.ItemId, MI.Name, MI.ShortName, MI.StockQuantity, MI.Type, MI.Price
                FROM
                    Orders AS O
                    INNER JOIN Order_Items AS OI ON O.OrderId = OI.OrderId
                    INNER JOIN Menu_Items AS MI ON OI.ItemId = MI.ItemId
                WHERE
                    O.TableId = @TableId
                    AND O.BillId IS NULL
                ORDER BY PlacementTime ASC";

            DataTable dataTable = ExecuteSelectQuery(query, new SqlParameter[]
            {
                new SqlParameter("@TableId", table.TableId)
            });

            List<Order> orders = ReadTables(dataTable);

            return orders;
        }

        public List<Order> GetRunningOrders()
        {
            string query = @"
                SELECT
                    O.OrderId, O.PlacementTime, O.EmployeeNumber, O.TableId, O.BillId,
                    OI.OrderItemId, OI.Status, OI.Count, OI.Comment, OI.ItemId,
                    MI.ItemId, MI.Name, MI.ShortName, MI.StockQuantity, MI.Type, MI.Price
                FROM
                    Orders AS O
                    INNER JOIN Order_Items AS OI ON O.OrderId = OI.OrderId
                    INNER JOIN Menu_Items AS MI ON OI.ItemId = MI.ItemId
                WHERE
                    OI.Status = @Status1 OR OI.Status = @Status2
                ORDER BY PlacementTime ASC";


            DataTable dataTable = ExecuteSelectQuery(query, new SqlParameter[]
            {
                new SqlParameter("@Status1", OrderItemStatus.Opened.ToString()),
                new SqlParameter("@Status2", OrderItemStatus.Preparing.ToString())
            });
            
            List<Order> runningOrders = ReadTables(dataTable);

            return runningOrders;
        }

        public List<Order> GetTodaysCompletedOrders()
        {
            string query = @"
                SELECT
                    O.OrderId, O.PlacementTime, O.EmployeeNumber, O.TableId, O.BillId,
                    OI.OrderItemId, OI.Status, OI.Count, OI.Comment, OI.ItemId,
                    MI.ItemId, MI.Name, MI.ShortName, MI.StockQuantity, MI.Type, MI.Price
                FROM
                    Orders AS O
                    INNER JOIN Order_Items AS OI ON O.OrderId = OI.OrderId
                    INNER JOIN Menu_Items AS MI ON OI.ItemId = MI.ItemId
                WHERE
	                CAST(O.PlacementTime AS DATE) = CAST(GETDATE() AS DATE) AND
	                (OI.Status = @Status1 OR OI.Status = @Status2)
                ORDER BY PlacementTime ASC";


            DataTable dataTable = ExecuteSelectQuery(query, new SqlParameter[]
            {
                new SqlParameter("@Status1", OrderItemStatus.Ready.ToString()),
                new SqlParameter("@Status2", OrderItemStatus.Served.ToString())
            });
            
            List<Order> completedOrders = ReadTables(dataTable);
            
            return completedOrders;
        }

        public void SaveOrder(Order order)
        {
            string query = @"INSERT INTO ORDERS (PlacementTime, EmployeeNumber, TableId) 
	                            VALUES (@PlacementTime, @EmployeeNumber, @TableId)";

            order.OrderId = ExecuteEditQuery(query, new SqlParameter[]
            {
                new SqlParameter("@PlacementTime", order.PlacementTime),
                new SqlParameter("@EmployeeNumber", order.EmployeeNumber),
                new SqlParameter("@TableId", order.TableId),
            });

            SaveOrderItems(order);
            DescreaseStock(order);
        }

        public void SaveOrderItems(Order order)
        {
            string query = @"INSERT INTO ORDER_ITEMS (OrderId, ItemId, Status, Count, Comment)
                                VALUES (@OrderId, @ItemId, @Status, @Count, @Comment)";

            foreach (OrderItem orderItem in order.OrderItems)
            {
                ExecuteEditQuery(query, new SqlParameter[]
                {
                    new SqlParameter("@OrderId", order.OrderId),
                    new SqlParameter("@ItemId", orderItem.MenuItem.ItemId),
                    new SqlParameter("@Status", orderItem.Status.ToString()),
                    new SqlParameter("@Count", orderItem.Count),
                    new SqlParameter("@Comment", orderItem.Comment)
                });
            }
        }

        public void SaveBill(Bill bill)
        {
            string query = @"INSERT INTO BILLS (PaymentTime, PaymentType, TipAmount, Feedback) 
                    VALUES (@PaymentTime, @PaymentType, @TipAmount, @Feedback)";

            bill.BillId = ExecuteEditQuery(query, new SqlParameter[]
            {
                new SqlParameter("@PaymentTime", bill.PaymentTime),
                new SqlParameter("@PaymentType", bill.PaymentType),
                new SqlParameter("@TipAmount", bill.TipAmount),
                new SqlParameter("@Feedback", bill.Feedback),
            });

            CloseOrders(bill);
        }

        private void CloseOrders(Bill bill)
        {
            string query = @"UPDATE ORDERS SET BillId = @BillId WHERE TableId = @TableId";
            ExecuteEditQuery(query, new SqlParameter[]
            {
                new SqlParameter("@BillId",bill.BillId),
                new SqlParameter("@TableId",bill.FinalOrder.TableId)
            });
        }

        public async Task<int> CountOrderItemsByStatus(Table table, OrderItemStatus status)
        {
            string query = @"SELECT COUNT(*) 
                        FROM ORDERS AS O
                            JOIN ORDER_ITEMS AS OI ON O.OrderId = OI.OrderId
                        WHERE O.TableId = @TableId AND OI.Status = @Status AND O.BillId IS NULL";

            DataTable dataTable = await ExecuteSelectQueryAsync(query, new SqlParameter[]
            {
        new SqlParameter("TableId", table.TableId),
        new SqlParameter("Status", status.ToString())
            });

            return (int)dataTable.Rows[0][0];
        }

        public int TestCount(Table table, OrderItemStatus status)
        {
            string query = @"SELECT COUNT(*) 
                        FROM ORDERS AS O
                            JOIN ORDER_ITEMS AS OI ON O.OrderId = OI.OrderId
                        WHERE O.TableId = @TableId AND OI.Status = @Status AND O.BillId IS NULL";

            DataTable dataTable = ExecuteSelectQuery(query, new SqlParameter[]
            {
        new SqlParameter("TableId", table.TableId),
        new SqlParameter("Status", status.ToString())
            });

            return (int)dataTable.Rows[0][0];
        }

        public void UpdateOrderStatus(Order order, OrderItemStatus status)
        {
            string query = @"UPDATE ORDER_ITEMS SET Status = @Status WHERE OrderId = @OrderId";

            ExecuteEditQuery(query, new SqlParameter[]
            {
                new SqlParameter("@Status", status.ToString()),
                new SqlParameter("@OrderId", order.OrderId)
            });
        }

        public void DescreaseStock(Order order)
        {
            string query = @"UPDATE MENU_ITEMS SET StockQuantity = @StockQuantity
                                WHERE ItemId = @ItemId";

            foreach (OrderItem orderItem in order.OrderItems)
            {
                ExecuteEditQuery(query, new SqlParameter[]
                {
                    new SqlParameter("@ItemId", orderItem.MenuItem.ItemId),
                    new SqlParameter("@StockQuantity", orderItem.MenuItem.StockQuantity - orderItem.Count),
                });
            }
        }

        private List<Order> ReadTables(DataTable dataTable)
        {
            List<Order> orders = new List<Order>();

            foreach (DataRow row in dataTable.Rows)
            {
                // there can be multiple items for one order in the query
                // we need to ensure that they all are added to the same order
                Order? order = orders.Find(order => order.OrderId == (int)row["OrderId"]);
                
                if (order == null)
                {
                    order = new Order()
                    {
                        OrderId = (int)row["OrderId"],
                        PlacementTime = (DateTime)row["PlacementTime"],
                        EmployeeNumber = (int)row["EmployeeNumber"],
                        TableId = (int)row["TableId"],
                        BillId = DBNull.Value.Equals(row["BillId"]) ? null : (int)row["BillId"],
                        OrderItems = new List<OrderItem>()
                    };

                    orders.Add(order);
                }

                OrderItem orderItem = ReadOrderItem(row); 
                order.OrderItems.Add(orderItem);
            }

            return orders;
        }

        private OrderItem ReadOrderItem(DataRow row)
        {
            MenuDao menuDao = new MenuDao();
            MenuItem menuItem = menuDao.ReadMenuItem(row);

            Enum.TryParse((string)row["Status"], out OrderItemStatus itemStatus);

            return new OrderItem()
            {
                OrderItemId = (int)row["OrderItemId"],
                Status = itemStatus,
                Count = (int)row["Count"],
                Comment = (string)row["Comment"],
                MenuItem = menuItem
            };
        }
    }
}