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
        private List<Order> tableOrders = new List<Order>();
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
           

            foreach (Order order in tableOrders)
            {
                ListViewItem li = new ListViewItem(new string[]
                {
                    order.PlacementTime.ToString(),
                    order.OrderItems.ToString(),
                    order.Number.ToString()
                });

                li.Tag = order;
                TableOrderView.Items.Add(li);
            }
        }
    }
}
