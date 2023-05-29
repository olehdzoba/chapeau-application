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


        int amount = 0; //declare

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            if (int.TryParse(textBox1.Text, out int enteredAmount))
            {
                amount = enteredAmount; // Assign the entered value to the amount variable
            }

            textBox1.Text = amount.ToString();

        }

        int tip = 0; // Declare 

        private void textBox2_TextChanged(object sender, EventArgs e)
        {
            if (int.TryParse(textBox2.Text, out int enteredTip))
            {
                tip = enteredTip; 
            }

        }

        int split = 0; // Declare
        private void textBox3_TextChanged(object sender, EventArgs e)
        {
            if (int.TryParse(textBox3.Text, out int enteredSplit))
            {
                split = enteredSplit;
            }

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
    }
}
