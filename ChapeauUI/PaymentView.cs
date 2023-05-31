using ChapeauModel;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Linq.Expressions;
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
        decimal totalPrice = 0;
        decimal amountPaid = 0; 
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
            layout.ShowView(layout.GetRestaurauntView()); //shit doesnt work anymore idk why
            // redirect to restaurant view
        }
        private void btnBack_Click(object sender, EventArgs e)
        {
            RedirectBack();
        }


        internal void IncrementLabelNumber()
        {
            throw new NotImplementedException();
        }


     
        
        
        
        
        private void button1_Click(object sender, EventArgs e)
        {
            decimal change = totalPrice - amountPaid;
            textBox4.Text = change.ToString();
        }

        decimal zero = 0; // lmao 
        private void button2_Click(object sender, EventArgs e)
        {
            amountPaid = totalPrice;
            textBox3.Text = amountPaid.ToString();
            textBox4.Text = zero.ToString();
        }

        public string PaymentLabelText
        {
            get { return labelPayment.Text; }
            set { labelPayment.Text = value; }
        }


    }
}
