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
            decimal totalFoodPrice = currentBill.CalculateTotalByItemType(MenuItemType.Food);
            decimal totalNonAlcoholPrice = currentBill.CalculateTotalByItemType(MenuItemType.NonAlcoholicDrink);
            decimal totalAlcoholPrice = currentBill.CalculateTotalByItemType(MenuItemType.AlcoholicDrink);

            label3.Text = totalPrice.ToString("c2");
            label6.Text = (totalFoodPrice * 0.09m).ToString("c2");
            label7.Text = (totalNonAlcoholPrice * 0.09m).ToString("c2");
            label8.Text = (totalAlcoholPrice * 0.25m).ToString("c2");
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



        private decimal CalculateTotalPrice() // i tried using the one in Order but that shit fdont work, its apparently 'read only'
        {
            // USE BILL AUTO PROPERITES LIKE: HighVat, LowVat, TotalPrice

            //foreach (Order order in tableOrders)
            //{
            //    foreach (OrderItem orderItem in order.OrderItems)
            //    {
            //        decimal itemTotal = orderItem.MenuItem.Price;
            //        total += itemTotal;
            //    }
            //}
            //foreach (Order order in tableOrders)
            //{
            //    foreach (OrderItem orderItem in order.OrderItems)
            //    {
            //        MenuItem menuItem = orderItem.MenuItem;

            //        if (menuItem.Type == MenuItemType.Food)
            //        {
            //            totalFoodPrice += menuItem.Price;
            //        }
            //        else if (menuItem.Type == MenuItemType.AlcoholicDrink)
            //        {
            //            totalAlcoholPrice += menuItem.Price;
            //        }
            //        else if (menuItem.Type == MenuItemType.NonAlcoholicDrink)
            //        {
            //            totalNonAlcoholPrice += menuItem.Price;
            //        }
            //    }
            //}

            //totalFoodVAT = totalFoodPrice * (decimal)(foodVAT) + (totalNonAlcoholPrice * (decimal)(foodVAT));
            //totalAlcoholVAT = totalAlcoholPrice * (decimal)(alcoholVAT);


            return total;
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
            }


        }

        private void btnPay_Click(object sender, EventArgs e)
        {

            {
                decimal tipAmount = decimal.Parse(txtBoxTIP.Text);

                // Calculate the total price paid with TIp
                decimal totalPricePayed = totalPrice + tipAmount;
            }

        }

        private void txtBoxCash_TextChanged(object sender, EventArgs e)
        {
            if (cmbPaymentMethod.SelectedItem.ToString() == "Cash")
            {
                // Get the entered cash amount
                decimal cashAmount;
                if (decimal.TryParse(txtBoxCash.Text, out cashAmount))
                {
                    // Calculate the change
                    decimal change = cashAmount - totalPrice;

                    // Update the lblChange label with the calculated change
                    if (change > 0)
                    {
                        lblChange.Text = change.ToString("c2");
                    }
                    else
                    {
                        lblChange.Text = ""; // Clear the label if the change is not positive
                    }
                }
            }
        }

        private void btnChangeAsTIP_Click(object sender, EventArgs e)
        {

            {
                txtBoxTIP.Text = lblChange.Text;

                //lblTIP.Text = lblChange.Text;

                lblChange.Text = string.Empty;

                txtBoxCash.Text = string.Empty;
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


    }
}
