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
        //making the windows for cash payment, cardpayment and feedback open up
        private ChapeauLayout layout;
        private FeedbackView feedbackView;
        private List<MenuItem> orderedItems = new List<MenuItem>();
        private PaymentView paymentView;





        public BillingView(ChapeauLayout layout)
        {
            feedbackView = new FeedbackView(this);
            paymentView = new PaymentView(this);



            this.layout = layout;
            InitializeComponent();
            InitializeViews();
        }

        // list of constants 
        double foodVAT = 0.9;
        double alcoholVAT = 21.0;
        decimal Price = 0;

        private void InitializeViews()
        {
            List<UserControl> views = new List<UserControl>()
            {
               feedbackView,
               paymentView
            };

            foreach (UserControl view in views)
            {
                view.Dock = DockStyle.Fill;
                view.Hide();
                Controls.Add(view);
            }
        }



        public void ShowView(UserControl view)
        {
            view.Show();
            view.BringToFront();
            Refresh();
        }

        decimal totalPrice = 0;
        private void UpdateTotalPrice()
        {
            decimal totalPrice = 0;

            foreach (MenuItem item in orderedItems)
            {
                totalPrice += item.Price;
            }

            //boxTotal.Text = totalPrice.ToString("c2"); //copied this part from orderview bcs i have to do the same thing of adding up a total 
        }





        private void PaymentView_Load(object sender, EventArgs e)
        {
            // TODO: remove it
            cmbPaymentMethod.Items.Add("Card"); // TODO: remind me to show you later // remider to show how this works x2!
            cmbPaymentMethod.Items.Add("Cash");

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




        //TODO: IT DOESNT WORK IM TRIYING EVERYTHING!!!!!

        private Order currentOrder;

        public BillingView(Order order)
        {
            InitializeComponent();
            currentOrder = order;

            DisplayOrderItems();
        }

        private void DisplayOrderItems()
        {
            listBill.Items.Clear();

            foreach (OrderItem orderItem in currentOrder.OrderItems)
            {
                MenuItem menuItem = orderItem.MenuItem;

                ListViewItem item = new ListViewItem(menuItem.Name);
                item.SubItems.Add(orderItem.Count.ToString());
                item.SubItems.Add(menuItem.Price.ToString("c2"));

                listBill.Items.Add(item);
            }
        }

        private void btnFeedback_Click(object sender, EventArgs e)
        {
            ShowView(feedbackView);
        }



        public void SetTargetUserControl(PaymentView target)
        {
            paymentView = target;
        }

        private void btnPay_Click(object sender, EventArgs e)
        {
            ShowView(paymentView);

            if (cmbPaymentMethod.SelectedItem.ToString() == "Cash")
            {
                paymentView.PaymentLabelText = "Cash Payment";
            }
            if (cmbPaymentMethod.SelectedItem.ToString() == "Card") //i have no clue why but if i put else it gives me an error
            {
                paymentView.PaymentLabelText = "Card Payment";
            }
        }

        
    }
}
