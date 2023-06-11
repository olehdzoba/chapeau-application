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
            leftToPay = totalPrice;
            countSplit = 1;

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
                // Increment the countSplit
                countSplit++;
                lblCount.Text = countSplit.ToString();

                // Reset the entered amount textbox
                txtEnterAmount.Text = "";

                // Calculate the new leftToPay
                leftToPay = totalPrice - amountEntered;
                lblLeftToPay.Text = leftToPay.ToString("c2");

                // Update the button text if leftToPay is 0
                if (leftToPay == 0)
                {
                    btnNext.Text = "Done";
                }
            }
        }

        private void txtEnterAmount_TextChanged_1(object sender, EventArgs e)
        {
            // Update the amountEntered variable
            if (decimal.TryParse(txtEnterAmount.Text, out decimal enteredAmount))
            {
                if (enteredAmount > totalPrice)
                {
                    // Adjust the entered amount to be equal to totalPrice
                    txtEnterAmount.Text = totalPrice.ToString();
                    return;
                }

                amountEntered = enteredAmount;
            }
            else
            {
                amountEntered = 0;
            }

            // Calculate the new leftToPay
            leftToPay = totalPrice - amountEntered;
            lblLeftToPay.Text = leftToPay.ToString("c2");

            // Update the button text if leftToPay is 0
            if (leftToPay == 0)
            {
                btnNext.Text = "Done";
            }
        }

        private void btnPayRest_Click(object sender, EventArgs e)
        {
            leftToPay = 0;
            lblLeftToPay.Text = leftToPay.ToString("c2");
            btnNext.Text = "Done";
        }
    }
    
}
