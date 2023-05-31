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




        //TODO: create calculateing alchohol VAT and food VAT event!



        private void RenderOrderedItems()
        {
            listBill.Controls.Clear();
            listBill.Enabled = false;

            foreach (OrderItem item in listBill.OrderItems)
            {
                MenuItemControl orderedItem = new MenuItemControl(item.MenuItem, item.Count, item.Comment, listBill.Width, true, this);
                flowOrder.Controls.Add(orderedItem);
            }
        }



    }
}
