using ChapeauModel;
using ChapeauService;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Runtime.Intrinsics.X86;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace ChapeauUI
{
    public partial class BillingView : UserControl
    {
        double foodVAT = 0.09;
        double alcoholVAT = 0.25;
        decimal total = 0;
        decimal totalPrice = 0;
        decimal totalFoodPrice = 0;
        decimal totalAlcoholPrice = 0;
        decimal totalNonAlcoholPrice = 0;
        decimal totalFoodVAT = 0;
        decimal totalAlcoholVAT = 0;
        decimal totalNonAlcoholVAT = 0;
        decimal totalPricePayed = 0;
        decimal tipAmount = 0;
        decimal cashAmount = 0;
        decimal change = 0;


        private Order currentOrder = new Order();
        private ChapeauLayout layout;
        private Bill currentBill;
        //private List<Order> tableOrders = new List<Order>();

        public BillingView(ChapeauLayout layout)
        {
            this.layout = layout;
            InitializeComponent();
            txtBoxCash.Enabled = false;
            btnChangeAsTIP.Enabled = false;

        }

        private void BillingView_Load(object sender, EventArgs e)
        {
            ApplicationState global = ApplicationState.GetInstance();

            var tableOrders = OrderService.GetOpenOrdersForTable(global.CurrentTable);
            currentBill = new Bill();

            foreach (Order order in tableOrders)
            {
                currentBill.AddOrder(order);
            };


            // Once all table orders are loaded, display order items
            DisplayOrderItems();
            

            decimal totalPrice = currentBill.CalculateTotalPrice();
            decimal totalFoodNonAlcoholPrice = currentBill.CalculateTotalByItemType(MenuItemType.Food) +
                                               currentBill.CalculateTotalByItemType(MenuItemType.NonAlcoholicDrink);
            decimal totalAlcoholPrice = currentBill.CalculateTotalByItemType(MenuItemType.AlcoholicDrink);

            label3.Text = totalPrice.ToString("c2");
            label6.Text = (totalFoodNonAlcoholPrice * 0.09m).ToString("c2");
            label7.Text = (totalAlcoholPrice * 0.09m).ToString("c2");
        }

        private void RedirectBack()
        {
            layout.ShowView(layout.GetRestaurauntView());
            // Redirect to restaurant view
        }

        private void btnBack2_Click(object sender, EventArgs e)
        {
            RedirectBack();
        }

        private void DisplayOrderItems()
        {
            listBill.Items.Clear();

            foreach (OrderItem orderItem in currentBill.FinalOrder.OrderItems)
            {
                MenuItem menuItem = orderItem.MenuItem;

                string menuItemName = menuItem.Name;

                ListViewItem item = new ListViewItem(menuItemName);
                item.SubItems.Add(orderItem.Count.ToString());
                item.SubItems.Add(menuItem.Price.ToString("c2"));

                listBill.Items.Add(item);
            }
        }


        private void cmbPaymentMethod_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbPaymentMethod.SelectedItem.ToString() == "Cash")
            {
                txtBoxCash.Enabled = true;
                btnChangeAsTIP.Enabled = true;
            }
            else if (cmbPaymentMethod.SelectedItem.ToString() == "Card")
            {
                txtBoxCash.Enabled = false;
                btnChangeAsTIP.Enabled = false;
                lblRestWithCard.Text = "";
            }
        }

        private void btnPay_Click(object sender, EventArgs e) //usefull for when i need to save bill (bill close = true)
        {

            {
                decimal tipAmount = decimal.Parse(txtBoxTIP.Text);

                // Calculate the total price paid with TIp
                decimal totalPricePayed = totalPrice + tipAmount;
            }

        }

        private void txtBoxCash_TextChanged(object sender, EventArgs e)
        {
            if (cmbPaymentMethod.SelectedItem != null && cmbPaymentMethod.SelectedItem.ToString() == "Cash")
            {
                decimal totalPrice = currentBill.CalculateTotalPrice();
                decimal cashAmount;

                if (decimal.TryParse(txtBoxCash.Text, out cashAmount))
                {
                    // Calculate the remaining amount to be paid
                    decimal leftToPay = totalPrice - cashAmount;

                    // Update the lblRestWithCard label with the calculated remaining amount
                    if (leftToPay > 0)
                    {
                        lblRestWithCard.Text = leftToPay.ToString("c2");
                    }
                    else
                    {
                        lblRestWithCard.Text = ""; // Clear the label if the remaining amount is not positive
                    }
                }
                else
                {
                    txtBoxCash.Text = ""; // Clear the text box if the entered value is not a valid number
                    lblRestWithCard.Text = ""; // Clear the label when the text box is empty
                }
            }
        }




        private void btnChangeAsTIP_Click_1(object sender, EventArgs e)
        {
            {
                txtBoxTIP.Text = lblChange.Text;

                //lblTIP.Text = lblChange.Text;

                lblChange.Text = string.Empty;


            }
        }

        //I have no clue how to save things onto the database so i can only write empty sentences here
        private void btnFeedback_Click(object sender, EventArgs e)
        {
            PromptDialog promptDialog = new PromptDialog("Bill Feedback");
            promptDialog.ShowDialog();

            if (promptDialog.Result == DialogResult.OK && !string.IsNullOrEmpty(promptDialog.Value))
            {
                MessageBox.Show("Thank you for your feedback!", "Feedback Submitted", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnSplit_Click(object sender, EventArgs e)
        {
            decimal totalPrice = currentBill.CalculateTotalPrice();

            SplitPart splitPartForm = new SplitPart(totalPrice);
            splitPartForm.ShowDialog();
        }
    }
}
