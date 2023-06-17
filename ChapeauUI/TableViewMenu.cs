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

        private void TableViewMenu_Load(object sender, EventArgs e)
        {
            StartRefreshing();
        }

        private void TableViewMenu_VisibleChanged(object sender, EventArgs e)
        {
            if (!Visible) return;
            if (applicationState.CurrentTable == null)
            {
                chapeauLayout.ShowRestaurantView();
                return;
            }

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

            UpdateMarkAsServedButton();

            OrderItemsList.Items.Clear();

            foreach (Order order in tableOrders)
            {
                TimeSpan waitingTime = DateTime.Now - order.PlacementTime;

                // to avoid rendering past orders
                if (waitingTime.TotalDays > 1) continue;

                foreach (OrderItem orderItem in order.OrderItems)
                {
                    ListViewItem li = new ListViewItem(new string[]
                    {
                            orderItem.MenuItem.Name,
                            orderItem.Status.ToString(),
                            orderItem.Count.ToString(),
                            orderItem.Status == OrderItemStatus.Served ? "N/A" : $"{waitingTime.TotalMinutes:f0} minutes",
                    });

                    li.Tag = orderItem;
                    OrderItemsList.Items.Add(li);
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
        
        private void RefreshOrderItems()
        {
            if (chapeauLayout.ActiveView == this) RenderOrderItems();
        }

        private void UpdateMarkAsServedButton()
        {
            Markbtn.Enabled = tableOrders.Any(order => order.IsReady);
        }

        private void Markbtn_Click(object sender, EventArgs e)
        {
            if (applicationState.CurrentTable == null) return;

            OrderService.ServeTableOrders(applicationState.CurrentTable);
            RenderOrderItems();
        }

        private void Backbtn_Click(object sender, EventArgs e)
        {
            chapeauLayout.ShowRestaurantView();
        }

        
    }
}
