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

        public TableViewMenu(ChapeauLayout layout)
        {
            InitializeComponent();
            this.layout = layout;
            ApplicationState global = ApplicationState.GetInstance();
            this.global = global;

        }

        private void TableViewMenu_Load(object sender, EventArgs e)
        {
            timer1.Start();
            timer1.Interval = 1000;
            timer1.Tick += Refreshing;
            RenderOrderItemsList();
        }

        public void Refreshing(object sender, EventArgs e)
        {
            Refresh();
        }

        public void RenderOrderItemsList()
        {

            if(global.CurrentTable == null)
            {
                return;
                MessageBox.Show("Table isn't selected");
                
            }
            TableNumberLbl.Text = $"Table №{global.CurrentTable.TableNumber.ToString()}";
            EmployeeNameLbl.Text = global.EmployeeAccount.FullName;
            listView1.Items.Clear();

            List<Order> tableOrders = new List<Order>();
            tableOrders = OrderService.GetOpenOrdersForTable(global.CurrentTable);

            CheckOrders(tableOrders);

            foreach (Order order in tableOrders)
            {
                TimeSpan waitingTime = DateTime.Now - order.PlacementTime;

                foreach (OrderItem Item in order.OrderItems)
                {
                    
                    ListViewItem li = new ListViewItem(new string[]
                    {
                        Item.MenuItem.Name,
                        Item.Status.ToString(),
                        Item.Count.ToString(),
                        waitingTime.ToString("mm\\:ss")
                    });

                    li.Tag = order;
                    listView1.Items.Add(li);
                }
            }

        }

        private void CheckOrders(List<Order> tableOrders)
        {
            foreach (Order order in tableOrders)
            {
                foreach (OrderItem Item in order.OrderItems)
                {
                    if (Item.Status != OrderItemStatus.Ready || tableOrders.Count == 0)
                    {
                        Markbtn.Enabled = false;
                    }
                    else
                    {
                        Markbtn.Enabled = true;
                    }
                }
            }
        }

        private void Markbtn_Click(object sender, EventArgs e)
        {
            List<Order> tableOrders = new List<Order>();
            tableOrders = OrderService.GetOpenOrdersForTable(global.CurrentTable);

            foreach (Order order in tableOrders)
            {
                foreach (OrderItem Item in order.OrderItems)
                {
                    if (Item.Status == OrderItemStatus.Ready)
                    {
                        OrderService.MarkAsServed(Item);
                    }
                }
            }
            RenderOrderItemsList();
        }
    }
}
