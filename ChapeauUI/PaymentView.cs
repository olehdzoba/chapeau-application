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
    public partial class PaymentView : UserControl
    {
        //making the windows for cash payment, cardpayment and feedback open up
        private ChapeauLayout layout;
        private FeedbackView feedbackView;
        private List<MenuItem> orderedItems = new List<MenuItem>();
        private CashPayment cashPayment;
        private CardPayment cardPayment;
        
        
        
        
        public PaymentView(ChapeauLayout layout)
        {
            feedbackView = new FeedbackView(this);
            cashPayment = new CashPayment(this);
            cardPayment = new CardPayment(this); //TODO: card payment on one screen


            this.layout = layout;
            InitializeComponent();
            InitializeViews();
        }



        private void InitializeViews()
        {
            List<UserControl> views = new List<UserControl>()
            {
               feedbackView,
               cashPayment,
               cardPayment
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

            boxTotal.Text = totalPrice.ToString("c2"); //copied this part from orderview bcs i have to do the same thing of adding up a total 
        }





        private void PaymentView_Load(object sender, EventArgs e)
        {
              // TODO: remove it
            cmbPaymentMethod.Items.Add("Card"); // TODO: remind me to show you later
            cmbPaymentMethod.Items.Add("Cash");

        }





        private void RenderOrderedItems() 
        {
            listBill.Items.Clear();

            // TODO: should be rewritten


            foreach (MenuItem item in orderedItems.Distinct())
            {
                int count = orderedItems.Count(ordered => item == ordered);

                // Get the total price for the item (assuming there's a Price property in the MenuItem class)
                decimal totalPrice = count * item.Price;

                ListViewItem li = new ListViewItem(new string[]
                {
                    item.Name,
                    count.ToString(),
                    totalPrice.ToString() // Add the totalPrice as a new sub-item
                });;

                li.Tag = item;

                listBill.Items.Add(li);
            }
        }




        private void btnCash_Click(object sender, EventArgs e)
        {
            ShowView(cashPayment);
        }

        private void btnCard_Click(object sender, EventArgs e)
        {
            ShowView(cardPayment);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            ShowView(feedbackView);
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


 

        private void txtBoxFoodVAT_TextChanged(object sender, EventArgs e)
        {
            if (decimal.TryParse(txtBoxFoodVAT.Text, out decimal totalPrice))
            {
                // TODO: incorrect vat calculation
                decimal foodVAT = totalPrice * 0.09m; // Calculate VAT (9%)
                                                      
            }

        }



        private void txtxBoxAlcVAT_TextChanged(object sender, EventArgs e)
        {
            if (decimal.TryParse(txtBoxFoodVAT.Text, out decimal totalPrice))
            {
                decimal alcoholVAT = totalPrice * 0.21m; // Calculate VAT (21%)
                                                         
            }
        }




    }
}
