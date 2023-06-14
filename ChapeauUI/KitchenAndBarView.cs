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
    public partial class KitchenAndBarView : UserControl
    {
        private Timer timer;
        private ApplicationState global;
        private ChapeauLayout layout;
        private List<Order> orders; // Store all fetched orders here

        private ViewMode currentViewMode { get; set; }
        private bool shouldFetchRunningOrders = true; // Flag to indicate if running orders should be fetched
        private bool isCompletedOrderView = false;

        public KitchenAndBarView(ChapeauLayout layout)
        {
            InitializeComponent();
            this.layout = layout;

            global = ApplicationState.GetInstance();
            this.global = global;

            // Mocking, remove later.
            global.EmployeeAccount = new Employee()
            {
                FirstName = "Pierre",
                LastName = "Dubois",
                ID = 332 // should be employee number
            };

            timerClock.Interval = 1000; // 1 second
            timerClock.Tick += TimerClock_Tick;
            timerClock.Start();
            lblEmployeeName.Text = global.EmployeeAccount.FullName;
            lblEmployeeId.Text = "Employee ID:" + global.EmployeeAccount.ID.ToString();

            timer = new Timer();
            timer.Interval = 5000; // 5 seconds
            timer.Tick += Timer_Tick;
            timer.Start();

            FetchRunningOrders();
            RenderOrders(currentViewMode);
        }

        public void SetViewMode(ViewMode viewMode) // Setter method
        {
            currentViewMode = viewMode;
            lblKitchenView.Text = viewMode == ViewMode.Kitchen ? "Kitchen View" : "Bar View";
            FetchOrders();
            RenderOrders(currentViewMode);
        }


        private void RenderOrders(ViewMode currentViewMode)
        {
            flowLayoutOrders.Controls.Clear();

            if (orders.Count == 0)
            {
                string viewModeString = currentViewMode == ViewMode.Kitchen ? "Kitchen" : "Bar";
                DisplayNoOrdersMessage(viewModeString);
                return;
            }

            foreach (Order order in orders)
            {
                if (ShouldDisplayOrder(order, currentViewMode))
                {
                    KitchenAndBarOrderControl kitchenOrder = new KitchenAndBarOrderControl(order, currentViewMode, isCompletedOrderView);
                    kitchenOrder.OrderReady += RemoveOrderControl; // Attach the event handler
                    flowLayoutOrders.Controls.Add(kitchenOrder);
                }
            }
        }

        private void DisplayNoOrdersMessage(string viewModeString)
        {
            Label lblNoOrders = new Label();
            lblNoOrders.Font = new Font(FontFamily.GenericSansSerif, 14, FontStyle.Bold);
            lblNoOrders.TextAlign = ContentAlignment.MiddleCenter;
            lblNoOrders.AutoSize = true;
            flowLayoutOrders.Controls.Add(lblNoOrders);

            if (!isCompletedOrderView)
            {
                lblNoOrders.Text = $"There are no running orders in the {viewModeString} yet";
            }
            else
            {
                lblNoOrders.Text = $"There are no completed orders in the {viewModeString} yet";
            }
        }



        private void RemoveOrderControl(Order order)
        {
            // Remove the corresponding order control from flowLayoutOrders
            var orderControl = flowLayoutOrders.Controls.OfType<KitchenAndBarOrderControl>()
                .FirstOrDefault(control => control.order == order);

            if (orderControl != null)
            {
                flowLayoutOrders.Controls.Remove(orderControl);
                orderControl.Dispose();
            }
        }


        private bool ShouldDisplayOrder(Order order, ViewMode currentViewMode)
        {
            if (currentViewMode == ViewMode.Kitchen)
            {
                return order.OrderItems.Any(oi => oi.MenuItem.Type == MenuItemType.Food);
            }
            else if (currentViewMode == ViewMode.Bar)
            {
                return order.OrderItems.Any(oi => oi.MenuItem.Type != MenuItemType.Food);
            }

            return false;
        }


        private void TimerClock_Tick(object sender, EventArgs e)
        {
            lblSystemClock.Text = DateTime.Now.ToString("HH:mm:ss");
            lblsystemDate.Text = DateTime.Now.ToString("yyyy-MM-dd");
        }

        private void FetchRunningOrders()
        {
            orders = OrderService.GetRunningOrders();
        }

        private void FetchCompletedOrders()
        {
            orders = OrderService.GetCompletedOrders();
        }

        public void FetchOrders()
        {
            if (currentViewMode == ViewMode.Kitchen || currentViewMode == ViewMode.Bar)
            {
                if (shouldFetchRunningOrders)
                    FetchRunningOrders();
                else
                    FetchCompletedOrders();
            }
        }

        private void btnRunningOrders_Click(object sender, EventArgs e)
        {
            shouldFetchRunningOrders = true;
            isCompletedOrderView = false;
            FetchOrders();
            RenderOrders(currentViewMode);
        }

        private void btnCompletedOrders_Click(object sender, EventArgs e)
        {
            shouldFetchRunningOrders = false;
            isCompletedOrderView = true;
            FetchOrders();
            RenderOrders(currentViewMode);
            
        }

        private void Timer_Tick(object sender, EventArgs e)
        {
            FetchOrders();
        }
    }
}