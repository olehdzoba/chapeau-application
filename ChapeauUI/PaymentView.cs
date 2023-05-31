using ChapeauModel;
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
    public partial class PaymentView : UserControl
    {

        private FeedbackView feedbackView;

        private ChapeauLayout layout;
        private List<MenuItem> orderedItems = new List<MenuItem>();
        private BillingView paymentView;
        public PaymentView(BillingView paymentView)
        {
            this.layout = layout;
            InitializeComponent();

        }

        decimal tip = 0;
        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            if (decimal.TryParse(textBox1.Text, out decimal enteredTip))
            {
                tip = enteredTip; // Assign the entered value to the tip variable
            }
            else
            {
                MessageBox.Show("Invalid input! Please enter a valid decimal value.");
                textBox1.Text = ""; // Clear the TextBox
            }
            textBox1.Text = tip.ToString();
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

        internal void IncrementLabelNumber()
        {
            throw new NotImplementedException();
        }

        decimal totalPrice = 0;
        private void UpdateTotalPrice()
        {
            decimal totalPrice = 0;

            foreach (MenuItem item in orderedItems)
            {
                totalPrice += item.Price;
            }

            textBox1.Text = totalPrice.ToString("c2"); //copied this part from orderview bcs i have to do the same thing of adding up a total 
        }


       

        decimal amountPaid = 0; // Declare
        private void textBox3_TextChanged(object sender, EventArgs e)
        {
            if (decimal.TryParse(textBox2.Text, out decimal enteredamountPaid))
            {
                amountPaid = enteredamountPaid;
            }
            else
            {
                MessageBox.Show("Invalid input! Please enter a valid decimal value.");
                textBox3.Text = ""; // Clear the TextBox
            }
            textBox3.Text = amountPaid.ToString();
        }
        
        
        
        
        private void button1_Click(object sender, EventArgs e)
        {
            decimal change = totalPrice - amountPaid;
            textBox4.Text = change.ToString();
        }

        decimal zero = 0;
        private void button2_Click(object sender, EventArgs e)
        {
            amountPaid = totalPrice;
            textBox3.Text = amountPaid.ToString();
            textBox4.Text = zero.ToString();
        }
    }
}
