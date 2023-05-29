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
    public partial class CashPayment : UserControl
    {

        private FeedbackView feedbackView;

        private ChapeauLayout layout;
        public CashPayment(PaymentView paymentView)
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
    }
}
