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

namespace ChapeauUI
{
    public partial class CardPayment : UserControl
    {
        private ChapeauLayout layout;
        private List<MenuItem> orderedItems = new List<MenuItem>();
        private PaymentView paymentView;
        public CardPayment(PaymentView paymentView)
        {
            this.layout = layout;
            InitializeComponent();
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

        private void button3_Click(object sender, EventArgs e)
        {
            if (decimal.TryParse(button3.Text, out decimal amountPaid))
            {
                decimal difference = totalPrice - amountPaid;
                if (difference != 0)
                {
                    MessageBox.Show("Please complete the payment before proceeding.");
                    // Redirect to the paymentView user control
                    layout.ShowView(paymentView);
                }
            }
        }
    }
}
