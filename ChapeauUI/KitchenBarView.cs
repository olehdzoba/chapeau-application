using ChapeauDAL;
using ChapeauModel;
using ChapeauModel.Enumerations;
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
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using Timer = System.Windows.Forms.Timer;

namespace ChapeauUI
{
    public partial class KitchenBarView : UserControl
    {
        private ApplicationState applicationState = ApplicationState.GetInstance();
        private ChapeauLayout chapeauLayout;

        private List<Order> orders;
        private KitchenBarMode currentMode;
        private Timer clockTimer = new Timer();
        private Timer refreshTimer = new Timer();
        private bool isRefreshing = false;
        private bool isRunningOrders = true;

        public KitchenBarView(ChapeauLayout chapeauLayout)
        {
            InitializeComponent();
            this.chapeauLayout = chapeauLayout;
        }

        private void KitchenBarView_Load(object sender, EventArgs e)
        {
            StartClockTimer();
            StartRefreshing();
        }

        private void KitchenBarView_VisibleChanged(object sender, EventArgs e)
        {
            if (!Visible) return;

            isRunningOrders = true;

            SetTopButtonsStatus();
            SetEmployeeDetails();
            SetViewTitle();

            orders = OrderService.GetRunningOrders();
            RenderOrders();
        }

        public void SetViewMode(KitchenBarMode viewMode)
        {
            currentMode = viewMode;
            SetViewTitle();

            orders = OrderService.GetRunningOrders();
            RenderOrders();
        }

        private void RenderOrders()
        {
            List<Order> filteredOrders = OrderService.FilterOrders(orders, currentMode);

            flowLayoutOrders.Controls.Clear();

            if (filteredOrders.Count == 0)
            {
                DisplayNoOrdersMessage();
                return;
            }

            HideNoOrdersMessage();

            foreach (Order order in filteredOrders)
            {
                OrderCardControl orderCardControl = new OrderCardControl(this, order);
                flowLayoutOrders.Controls.Add(orderCardControl);
            }
        }

        public void TriggerOrderReady(Order order)
        {
            OrderCardControl? orderCardControl = flowLayoutOrders.Controls.OfType<OrderCardControl>()
                .FirstOrDefault(control => control.Order == order);

            if (orderCardControl != null) flowLayoutOrders.Controls.Remove(orderCardControl);
        }

        private void RefreshOrders()
        {
            if (chapeauLayout.ActiveView == this)
            {
                MessageBox.Show("Refreshed");
                bool areSameOrders;
                if (isRunningOrders) orders = OrderService.GetRunningOrders(out areSameOrders);
                else orders = OrderService.GetTodaysCompletedOrders(out areSameOrders);

                if (!areSameOrders) RenderOrders();
            }
        }

        private void StartClockTimer()
        {
            clockTimer.Interval = 1000;
            clockTimer.Tick += (s, e) => SetClock();
            clockTimer.Start();
        }

        private void StartRefreshing()
        {
            if (isRefreshing) return;
            isRefreshing = true;

            refreshTimer.Start();
            refreshTimer.Interval = 5000;
            refreshTimer.Tick += (s, e) => RefreshOrders();
        }

        private void SetEmployeeDetails()
        {
            lblEmployeeName.Text = applicationState.EmployeeAccount.FullName;
            lblEmployeeId.Text = $"Number: {applicationState.EmployeeAccount.EmployeeNumber}";
        }

        private void SetViewTitle()
        {
            lblKitchenView.Text = currentMode == KitchenBarMode.Kitchen ? "Kitchen View" : "Bar View";
        }

        private void SetClock()
        {
            lblSystemClock.Text = DateTime.Now.ToString("HH:mm:ss");
            lblsystemDate.Text = DateTime.Now.ToString("yyyy-MM-dd");
        }

        private void SetTopButtonsStatus()
        {
            if (isRunningOrders)
            {
                btnRunningOrders.Enabled = false;
                btnCompletedOrders.Enabled = true;
            } else
            {
                btnRunningOrders.Enabled = true;
                btnCompletedOrders.Enabled = false;
            }
        }

        private void DisplayNoOrdersMessage()
        {
            lblNoOrders.Show();
            if (isRunningOrders) lblNoOrders.Text = $"There are no running orders.";
            else lblNoOrders.Text = $"There are no completed orders.";
        }

        private void HideNoOrdersMessage()
        {
            lblNoOrders.Hide();
        }

        private void btnRunningOrders_Click(object sender, EventArgs e)
        {
            isRunningOrders = true;
            SetTopButtonsStatus();

            orders = OrderService.GetRunningOrders();
            RenderOrders();
        }

        private void btnCompletedOrders_Click(object sender, EventArgs e)
        {
            isRunningOrders = false;
            SetTopButtonsStatus();

            orders = OrderService.GetTodaysCompletedOrders();
            RenderOrders();
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            chapeauLayout.Logout();
        }
    }
}