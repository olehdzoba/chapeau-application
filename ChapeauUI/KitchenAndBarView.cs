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
        private bool fetchRunningOrders = true; // Flag to indicate if running orders should be fetched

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
            RenderOrders();
        }

        public void SetViewMode(ViewMode viewMode) // Setter method
        {
            currentViewMode = viewMode;
            lblKitchenView.Text = viewMode == ViewMode.Kitchen ? "Kitchen View" : "Bar View";
            FetchOrders();
            RenderOrders();
        }

        public void RenderOrders()
        {
            flowLayoutOrders.Controls.Clear();

            foreach (Order order in orders)
            {
                KitchenAndBarOrderControl kitchenOrder = new KitchenAndBarOrderControl(order, currentViewMode);
                flowLayoutOrders.Controls.Add(kitchenOrder);
            }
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

        private void FetchOrders()
        {
            if (currentViewMode == ViewMode.Kitchen || currentViewMode == ViewMode.Bar)
            {
                if (fetchRunningOrders)
                    FetchRunningOrders();
                else
                    FetchCompletedOrders();
            }
        }

        private void btnRunningOrders_Click(object sender, EventArgs e)
        {
            fetchRunningOrders = true;
            FetchOrders();
            RenderOrders();
        }

        private void btnCompletedOrders_Click(object sender, EventArgs e)
        {
            fetchRunningOrders = false;
            FetchOrders();
            RenderOrders();
        }

        private void Timer_Tick(object sender, EventArgs e)
        {
            FetchOrders();
            //RenderOrders(); just fetch every 5 seconds no need to display
        }
    }
}
