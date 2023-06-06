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
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace ChapeauUI
{
    // do if else to show food if kitchenview, show drinks if barview
    //change the name to KitchenBarView

    public partial class KitchenAndBarView : UserControl
    {
        private ChapeauLayout layout;

        public KitchenAndBarView(ChapeauLayout layout)
        {
            this.layout = layout;
            InitializeComponent();

            // Configure the timer
            timerClock.Interval = 1000; // 1 second
            timerClock.Tick += TimerClock_Tick;

            // Start the timer
            timerClock.Start();

            LoadOrders();
            //printEmployeeInfo

        }

        public void LoadOrders()
        {
            kitchenTableLayout.Controls.Clear();
            List<Order> orders = OrderService.GetTodayOrders();

            for (int i = 0; i < Math.Min(orders.Count, 5); i++)
            {
                Order order = orders[i];
                KitchenOrderControl kitchenOrder = new KitchenOrderControl(order);
                kitchenTableLayout.Controls.Add(kitchenOrder, i, 0);

            }
        }

        private void TimerClock_Tick(object sender, EventArgs e)
        {
            // Update the label with the current time
            lblSystemClock.Text = DateTime.Now.ToString("HH:mm:ss");
            DateTime currentDate = DateTime.Now;
            lblsystemDate.Text = currentDate.ToString("yyyy-MM-dd");
        }

        //public void printEmployeeInfo (Employee employee)
    }
}
