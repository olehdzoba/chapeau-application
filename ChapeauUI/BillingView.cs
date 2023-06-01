using ChapeauModel;
using ChapeauService;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace ChapeauUI
{
    public partial class BillingView : UserControl
    {
        double foodVAT = 0.9;
        double alcoholVAT = 21.0;
        decimal price = 0;
        decimal totalPrice = 0;

        private Order currentOrder = new Order();
        private ChapeauLayout layout;
        private List<Order> tableOrders = new List<Order>();

        public BillingView(ChapeauLayout layout)
        {
            this.layout = layout;
            InitializeComponent();
        }

        private void BillingView_Load(object sender, EventArgs e)
        {
            ApplicationState global = ApplicationState.GetInstance();

            tableOrders = OrderService.GetOpenOrdersForTable(global.CurrentTable);

            // Once all table orders are loaded, display order items
            DisplayOrderItems();
        }

        private void RedirectBack()
        {
            layout.ShowView(layout.GetRestaurauntView());
            // Redirect to restaurant view
        }

        private void btnBack2_Click(object sender, EventArgs e)
        {
            RedirectBack();
        }

        private void DisplayOrderItems()
        {
            listBill.Items.Clear();

            foreach (Order order in tableOrders)
            {
                foreach (OrderItem orderItem in order.OrderItems)
                {
                    MenuItem menuItem = orderItem.MenuItem;

                    ListViewItem item = new ListViewItem(menuItem.Name);
                    item.SubItems.Add(orderItem.Count.ToString());
                    item.SubItems.Add(menuItem.Price.ToString("c2"));

                    listBill.Items.Add(item);
                }
            }
        }

        private void btnPay_Click(object sender, EventArgs e)
        {
            if (cmbPaymentMethod.SelectedItem.ToString() == "Cash")
            {
                // Handle cash payment
            }
            else if (cmbPaymentMethod.SelectedItem.ToString() == "Card")
            {
                // Handle card payment
            }
        }
        
        
           
        
    }
}
