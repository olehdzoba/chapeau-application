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
        private CashPayment cashPayment;
        private CardPayment cardPayment;
        
        
        
        
        public PaymentView(ChapeauLayout layout)
        {
            feedbackView = new FeedbackView(this);
            cashPayment = new CashPayment(this);
            cardPayment = new CardPayment(this);


            this.layout = layout;
            InitializeComponent();
            InitializeViews();
        }


        decimal amount = 0; //declare

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            if (decimal.TryParse(textBox1.Text, out decimal enteredAmount))
            {
                amount = enteredAmount; // Assign the entered value to the amount variable
            }
            else
            {
                MessageBox.Show("Invalid input! Please enter a valid decimal value.");
                textBox1.Text = ""; // Clear the TextBox
            }
            textBox1.Text = amount.ToString();

        }



        decimal split = 0; // Declare
        private void textBox2_TextChanged(object sender, EventArgs e)
        {
            if (decimal.TryParse(textBox2.Text, out decimal enteredSplit))
            {
                split = enteredSplit;
            }
            else 
            {
                MessageBox.Show("Invalid input! Please enter a valid decimal value.");
                textBox1.Text = ""; // Clear the TextBox
            }
            textBox1.Text = split.ToString();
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
    }
}
