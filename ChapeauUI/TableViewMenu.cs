using ChapeauModel;
using ChapeauService;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ChapeauModel;
using ChapeauService;
using static System.Windows.Forms.LinkLabel;

namespace ChapeauUI
{
    public partial class TableViewMenu : UserControl
    {
        private ChapeauLayout layout;
        public TableService tableService = new TableService();
        private Table selectedTable;
        private ApplicationState global;
        private Order tableOrders = new ();
        public TableViewMenu(ChapeauLayout layout)
        {
            InitializeComponent();
            this.layout = layout;
            ApplicationState global = ApplicationState.GetInstance();
            this.global = global;

        }

        private void TableViewMenu_Load(object sender, EventArgs e)
        {
            TableOrderView.Items.Clear();
            TableNumberLbl.Text = $"Table №{global.CurrentTable.TableNumber.ToString()}";
            EmployeeNameLbl.Text = global.EmployeeAccount.FullName;
            tableOrders = OrderService.GetOpenOrdersForSelectedTable(global.CurrentTable);

            //List<OrderItem> orderItems = new List<OrderItem>();
            //orderItems = OrderService.GetAllOrderItemsOfTable(selectedTable);
            foreach (OrderItem orderItem in tableOrders.OrderItems)
            {
                ListViewItem li = new ListViewItem(new string[]
                {
                    orderItem.PlacementTime.ToString(),
                    orderItem.MenuItem.ToString(),
                    orderItem.Status.ToString(),
                    orderItem.Count.ToString()
                });

                li.Tag = orderItem;
                TableOrderView.Items.Add(li);
            }
        }
    }
}
