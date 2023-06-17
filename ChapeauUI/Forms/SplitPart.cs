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
    public partial class SplitPart : Form
    {
        public decimal totalPrice;
        private decimal amountEntered;
        private decimal leftToPay;
        private int countSplit;

        public SplitPart(decimal totalPrice)
        {
            InitializeComponent();
            this.totalPrice = totalPrice;
            amountEntered = 0;
            countSplit = 1;

            leftToPay = totalPrice - amountEntered;
            lblTotal.Text = totalPrice.ToString("c2");
            lblLeftToPay.Text = leftToPay.ToString("c2");
            lblCount.Text = countSplit.ToString();
        }

        private void btnNext_Click_1(object sender, EventArgs e)
        {
            if (leftToPay == 0)
            {
                // All payments are done, close the window
                Close();
            }
            else
            {
                if (decimal.TryParse(txtEnterAmount.Text, out decimal enteredAmount))
                {
                    if (enteredAmount > leftToPay)
                    {
                        // Adjust the entered amount to be equal to leftToPay
                        enteredAmount = leftToPay;
                    }

                    amountEntered = enteredAmount;
                    leftToPay -= amountEntered;

                    countSplit++;
                    lblCount.Text = countSplit.ToString();

                    txtEnterAmount.Text = "";

                    lblLeftToPay.Text = leftToPay.ToString("c2");

                    if (leftToPay == 0)
                    {
                        btnNext.Text = "Done";
                    }
                }
            }
        }

        private void txtEnterAmount_TextChanged_1(object sender, EventArgs e)
        {
            // No need to update the leftToPay here
            if (decimal.TryParse(txtEnterAmount.Text, out decimal enteredAmount))
            {
                if (enteredAmount > leftToPay)
                {
                    // Adjust the entered amount to be equal to leftToPay
                    txtEnterAmount.Text = leftToPay.ToString();
                    return;
                }

                amountEntered = enteredAmount;
            }
            else
            {
                amountEntered = 0;
            }
        }
    }
}
