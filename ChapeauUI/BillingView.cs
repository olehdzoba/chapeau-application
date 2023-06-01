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

        //making the windows for cash payment, cardpayment and feedback open up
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

            //tableOrders = OrderService.GetOpenOrdersForTable(global.CurrentTable);

            // once all table orders are loaded you display orders items
            DisplayOrderItems();
        }

        private void RedirectBack()
        {
            layout.ShowView(layout.GetRestaurauntView());
            // redirect to restaurant view
        }
        private void btnBack2_Click(object sender, EventArgs e)
        {
            RedirectBack();
        }

        //TODO: IT DOESNT WORK IM TRIYING 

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
                //paymentView.PaymentLabelText = "Cash Payment";
            }
            if (cmbPaymentMethod.SelectedItem.ToString() == "Card") //i have no clue why but if i put else it gives me an error
            {
                //paymentView.PaymentLabelText = "Card Payment";
            }
        }
    }
}
