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
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using System.Diagnostics;

namespace ChapeauUI
{
    public partial class TableViewMenu : UserControl
    {
        private ChapeauLayout layout;
        public TableService tableService = new TableService();
        private Table selectedTable;
        private ApplicationState global;
        private Order tableOrders = new();
        public TableViewMenu(ChapeauLayout layout)
        {
            InitializeComponent();
            this.layout = layout;
            ApplicationState global = ApplicationState.GetInstance();
            this.global = global;

        }

        private void TableViewMenu_Load(object sender, EventArgs e)
        {
            //listView1.Items.Clear();
            TableNumberLbl.Text = $"Table №{global.CurrentTable.TableNumber.ToString()}";
            EmployeeNameLbl.Text = global.EmployeeAccount.FullName;

            RenderOrderItemsList();
        }

        //orderItem.PlacementTime.ToString(),
        //            orderItem.MenuItem.ToString(),
        //            orderItem.Status.ToString(),
        //            orderItem.Count.ToString()

        private void RenderOrderItemsList()
        {
            listView1.Items.Clear();
            tableOrders = OrderService.GetOpenOrdersForSelectedTable(global.CurrentTable);

            foreach (OrderItem orderItem in tableOrders.OrderItems)
            {


                //ListViewItem row = new ListViewItem();
                //row.Text = orderItem.PlacementTime.ToString();
                //row.SubItems.AddRange(new string[] { orderItem.MenuItem.ToString(), orderItem.Status.ToString(), orderItem.Count.ToString()});
                //TableOrderView.Items.Add(row);

                ListViewItem li = new ListViewItem(new string[]
                {
                    orderItem.PlacementTime.ToString(),
                    orderItem.MenuItem.ToString(),
                    orderItem.Status.ToString(),
                    orderItem.Count.ToString()
                });

                li.Tag = orderItem;
                listView1.Items.Add(li);
            }
        }
    }
}
