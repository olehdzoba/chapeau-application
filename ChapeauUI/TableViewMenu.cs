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
using Timer = System.Windows.Forms.Timer;

namespace ChapeauUI
{
    public partial class TableViewMenu : UserControl
    {
        private ChapeauLayout chapeauLayout;
        private ApplicationState applicationState = ApplicationState.GetInstance();

        private List<Order> tableOrders;
        private TimeSpan waitingTime;
        private Timer refreshTimer = new Timer();
        private bool isRefreshing = false;

        public TableViewMenu(ChapeauLayout chapeauLayout)
        {
            InitializeComponent();
            this.chapeauLayout = chapeauLayout;
        }

        private void TableViewMenu_VisibleChanged(object sender, EventArgs e)
        {
            if (!Visible)
            {
                StopRefreshing();
                return;
            }

            StartRefreshing();

            SetTableNumber();
            SetEmployeeFullname();

            RenderOrderItems();
        }

        public void SetTableNumber()
        {
            if (applicationState.CurrentTable == null) return;

            TableNumberLbl.Visible = true;
            TableNumberLbl.Text = $"Table №{applicationState.CurrentTable.TableNumber}";
        }

        private void SetEmployeeFullname()
        {
            if (applicationState.EmployeeAccount == null) return;

            EmployeeNameLbl.Visible = true;
            EmployeeNameLbl.Text = applicationState.EmployeeAccount.FullName;
        }

        private void RenderOrderItems()
        {
            tableOrders = OrderService.GetOpenOrders(applicationState.CurrentTable);
            CheckIfOrdersReady(tableOrders);

            OrderItemsView.Items.Clear();

            foreach (Order order in tableOrders)
            {
                waitingTime = DateTime.Now - order.PlacementTime;

                foreach (OrderItem orderItem in order.OrderItems)
                {
                    if (orderItem.Status == OrderItemStatus.Served)
                        waitingTime = TimeSpan.Zero;

                    ListViewItem li = new ListViewItem(new string[]
                    {
                         orderItem.MenuItem.Name,
                         orderItem.Status.ToString(),
                         orderItem.Count.ToString(),
                         waitingTime.ToString("hh\\:mm\\:ss")
                    });

                    li.Tag = order;
                    OrderItemsView.Items.Add(li);
                }
            }
        }

        private void StartRefreshing()
        {
            if (isRefreshing) return;
            isRefreshing = true;

            refreshTimer.Start();
            refreshTimer.Interval = 5000;
            refreshTimer.Tick += (s, e) => RefreshOrderItems();
        }

        private void StopRefreshing()
        {
            if (!isRefreshing) return;
            isRefreshing = false;

            refreshTimer.Stop();
            refreshTimer.Dispose();
        }

        private void RefreshOrderItems()
        {
            if (chapeauLayout.ActiveView == this) RenderOrderItems();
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
                        return;
                    }
                }
            }
        }

        private void Markbtn_Click(object sender, EventArgs e)
        {
            if (applicationState.CurrentTable == null) return;

            OrderService.ServedButtonCheck(applicationState.CurrentTable);
            RenderOrderItems();
        }

        private void Backbtn_Click(object sender, EventArgs e)
        {
            chapeauLayout.ShowRestaurantView();
        }
    }
}
