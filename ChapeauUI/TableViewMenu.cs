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
        private Table selectedTable;
        private ApplicationState global;
        private TimeSpan waitingTime;
        private List<Order> tableOrders;
        public TableViewMenu(ChapeauLayout layout)
        {
            InitializeComponent();
            this.layout = layout;
            ApplicationState global = ApplicationState.GetInstance();
            this.global = global;

        }

        private void TableViewMenu_Load(object sender, EventArgs e)
        {
            if (global.CurrentTable == null || global.EmployeeAccount == null)
            {
                timer.Stop();
                timer.Dispose();
                TableNumberLbl.Text = $"";
                EmployeeNameLbl.Text = "";
            }
            TableNumberLbl.Text = $"Table №";
            EmployeeNameLbl.Text = "Employee name";

           
            timer.Start();
            timer.Interval = 3000;
            timer.Tick += Refreshing;
            RenderOrderItemsList();

           
        }

        public void Refreshing(object sender, EventArgs e)
        {
           
            tableOrders = OrderService.GetOpenOrdersForTable(global.CurrentTable);
            TableNumberLbl.Text = $"Table №{global.CurrentTable.TableNumber}";
            EmployeeNameLbl.Text = global.EmployeeAccount.FullName;
        }

       
        public void RenderOrderItemsList()
        {
            
            OrderItemsView.Items.Clear();

            tableOrders = OrderService.GetOpenOrdersForTable(global.CurrentTable);

            CheckIfOrdersReady(tableOrders);

            foreach (Order order in tableOrders)
            {
                waitingTime = DateTime.Now - order.PlacementTime;

                foreach (OrderItem Item in order.OrderItems)
                {

                    ListViewItem li = new ListViewItem(new string[]
                    {
                        Item.MenuItem.Name,
                        Item.Status.ToString(),
                        Item.Count.ToString(),
                        waitingTime.ToString("hh\\:mm\\:ss")
                    });

                    li.Tag = order;
                    OrderItemsView.Items.Add(li);

                    if(Item.Status == OrderItemStatus.Served)
                    {
                        li = new ListViewItem(new string[]
                    {
                        Item.MenuItem.Name,
                        Item.Status.ToString(),
                        Item.Count.ToString()
                    });
                    }
                }
            }

        }

        private void CheckIfOrdersReady(List<Order> tableOrders)
        {
            Markbtn.Enabled = false;
            foreach (Order order in tableOrders)
            {
                foreach (OrderItem orderItem in order.OrderItems)
                {
                    if (orderItem.Status == OrderItemStatus.Ready)
                    {
                        Markbtn.Enabled = true;
                    }
                    
                }
            }

        }

        private void Markbtn_Click(object sender, EventArgs e)
        {
            OrderService.ServedButtonCheck(global.CurrentTable);
            RenderOrderItemsList();
        }

        
    }
}
