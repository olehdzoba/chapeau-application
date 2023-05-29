using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ChapeauDal;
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
                    BillId = (int)row["billid"]
                };

                orders.Add(order);
            }

            return orders;
        }
        public class Bill
        {
            public string Name { get; set; }
            public int Quantity { get; set; }
            public decimal Price { get; set; }
            // Add more properties as needed
        }

        public void SaveBill(Bill bill)
        {
            string query = @"INSERT INTO BILLS (Name, Quantity, Price) 
                    VALUES (@Name, @Quantity, @Price)";

            object scalar = ExecuteEditQuery(query, new SqlParameter[]
            {
        new SqlParameter("@Name", bill.Name),
        new SqlParameter("@Quantity", bill.Quantity),
        new SqlParameter("@Price", bill.Price),
            }, true);

            
        }

        private object ExecuteEditQuery(string query, SqlParameter[] sqlParameters, bool v)
        {
            throw new NotImplementedException(); // it was giving an error otherwise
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
                BillId = (int)orderRow["BillId"]
            };

            string orderItemsQuery = "SELECT * FROM ORDER_ITEMS WHERE OrderId = @OrderId";
            DataTable orderItemsDataTable = ExecuteSelectQuery(orderItemsQuery, new SqlParameter("@OrderId", orderId));

            foreach (DataRow orderItemRow in orderItemsDataTable.Rows)
            {
                OrderItem orderItem = new OrderItem()
                {
                    MenuItem = menuItemDao.GetMenuItemById((int)orderItemRow["ItemId"]),
                    Status = (OrderItemStatus)Enum.Parse(typeof(OrderItemStatus), (string)orderItemRow["Status"]),
                    Count = (int)orderItemRow["Count"],
                    Comment = (string)orderItemRow["Comment"]
                };

                order.OrderItems.Add(orderItem);
            }

            return order;
        }
    }
}