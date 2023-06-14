using ChapeauDAL;

using ChapeauModel;

using ChapeauService;

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.Intrinsics.X86;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace ChapeauUI
{
    public partial class BillingView : UserControl
    {
        decimal totalPrice = 0;
        private ChapeauLayout layout;
        private Bill currentBill;
        private SplitPart splitPartForm;
        private int billIdCounter = 1;
        public Table CurrentTable { get; set; }
        public BillingView(ChapeauLayout layout)
        {
            this.layout = layout;
            InitializeComponent();
            txtBoxCash.Enabled = false;
            btnChangeAsTIP.Enabled = false;
            btnSplit.Enabled = false;
        }

        private void BillingView_Load(object sender, EventArgs e)
        {
            LoadOrdersForTable();
        }

        public void LoadOrdersForTable()
        {
            ApplicationState global = ApplicationState.GetInstance();
            var tableOrders = OrderService.GetOpenOrdersForTable(CurrentTable);
            
            currentBill = new Bill();

            foreach (Order order in tableOrders)
            {
                currentBill.AddOrder(order);
            }

            DisplayOrderItems();

            totalPrice = currentBill.CalculateTotalPrice();

            decimal totalFoodNonAlcoholPrice = currentBill.CalculateTotalByItemType(MenuItemType.Food) +
                                               currentBill.CalculateTotalByItemType(MenuItemType.NonAlcoholicDrink);
            decimal totalAlcoholPrice = currentBill.CalculateTotalByItemType(MenuItemType.AlcoholicDrink);

            lblTotal.Text = totalPrice.ToString("c2");
            lblFoodNonVat.Text = (totalFoodNonAlcoholPrice * 0.09m).ToString("c2");
            lblAlcoholVat.Text = (totalAlcoholPrice * 0.25m).ToString("c2");

            lblBiling.Text = "Table: " + CurrentTable.TableNumber.ToString();

            listBill.Invalidate();

            listBill.Invalidate();
        }



        private void RedirectBack()
        {
            layout.ShowView(layout.GetRestaurauntView());
        }



        private void DisplayOrderItems()
        {
            listBill.Items.Clear();
            if (currentBill.FinalOrder == null)
            {
                return;
            }
            if (currentBill.FinalOrder.OrderItems.Count == 0)
            {
                return;
            }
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
            if (cmbPaymentMethod.SelectedItem == null)
                return;

            if (cmbPaymentMethod.SelectedItem.ToString() == "Card")
            {
                btnSplit.Enabled = true; // Enable the button
                txtBoxCash.Enabled = false;
                btnChangeAsTIP.Enabled = false;
                lblRestWithCard.Visible = true;
                lblPRWCtext.Visible = true;
            }
            else
            {
                btnSplit.Enabled = false; // Disable the button
                txtBoxCash.Enabled = cmbPaymentMethod.SelectedItem.ToString() == "Cash";
                btnChangeAsTIP.Enabled = cmbPaymentMethod.SelectedItem.ToString() == "Cash";
                lblRestWithCard.Visible = cmbPaymentMethod.SelectedItem.ToString() != "Cash";
                lblPRWCtext.Visible = cmbPaymentMethod.SelectedItem.ToString() != "Cash";
            }
        }


        private void txtBoxCash_TextChanged(object sender, EventArgs e)
        {
            if (cmbPaymentMethod.SelectedItem != null && cmbPaymentMethod.SelectedItem.ToString() == "Cash")
            {
                decimal cashAmount;

                if (decimal.TryParse(txtBoxCash.Text, out cashAmount))
                {
                    decimal leftToPay = totalPrice - cashAmount;

                    if (leftToPay > 0)
                    {
                        lblRestWithCard.Text = leftToPay.ToString("c2");
                        lblChange.Text = "-";
                        btnChangeAsTIP.Enabled = false;
                        lblRestWithCard.Visible = true;
                        lblPRWCtext.Visible = true;
                        btnSplit.Enabled = false;
                    }
                    else
                    {
                        lblRestWithCard.Text = "-";
                        decimal changeAmount = Math.Abs(leftToPay);
                        lblChange.Text = changeAmount.ToString("c2");
                        lblRestWithCard.Visible = false;
                        lblPRWCtext.Visible = false;
                        btnChangeAsTIP.Enabled = true;
                        btnSplit.Enabled = false;
                    }
                }
                else
                {
                    lblRestWithCard.Text = "-";
                    lblChange.Text = "-";
                    lblRestWithCard.Visible = false;
                    lblPRWCtext.Visible = false;
                    btnChangeAsTIP.Enabled = true;
                    btnSplit.Enabled = false;
                }
            }
        }



        private void btnChangeAsTIP_Click_1(object sender, EventArgs e)
        {
            decimal changeAmount;

            if (decimal.TryParse(lblChange.Text, out changeAmount))
            {
                decimal currentTipAmount;

                if (decimal.TryParse(txtBoxTIP.Text, out currentTipAmount))
                {
                    decimal updatedTipAmount = currentTipAmount + changeAmount;
                    txtBoxTIP.Text = updatedTipAmount.ToString("0.00");
                }
                else
                {
                    txtBoxTIP.Text = lblChange.Text;
                }

                lblChange.Text = "-";
            }
        }




        private void btnFeedback_Click(object sender, EventArgs e)
        {
            PromptDialog promptDialog = new PromptDialog("Feedback");
            DialogResult result = promptDialog.ShowDialog();

            if (result == DialogResult.OK && !string.IsNullOrEmpty(promptDialog.Value))
            {
                MessageBox.Show("Thank you for your feedback!", "Feedback Submitted", MessageBoxButtons.OK, MessageBoxIcon.Information);
                // You can access the entered feedback using promptDialog.Value
            }
        }

        private void btnSplit_Click(object sender, EventArgs e)
        {
            decimal totalPrice = currentBill.CalculateTotalPrice();

            if (splitPartForm == null || splitPartForm.IsDisposed)
            {
                splitPartForm = new SplitPart(totalPrice);
                splitPartForm.FormClosed += SplitPartForm_FormClosed;
            }

            splitPartForm.ShowDialog();
        }

        private void SplitPartForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            //i ChatGPT'd this part im not sure but it odes not work without it 
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            RedirectBack();
        }



        private void btnPay_Click(object sender, EventArgs e)
        {

            if (cmbPaymentMethod.SelectedItem != null)
            {
                currentBill.Type = cmbPaymentMethod.SelectedIndex switch

                {
                    0 => PaymentType.Card,
                    1 => PaymentType.Cash,
                    _ => PaymentType.Cash
                };
                if (currentBill.Type == PaymentType.Cash && txtBoxCash.Text == String.Empty)
                { 
                    return;
                }
                decimal tipAmount = 0;
                decimal.TryParse(txtBoxTIP.Text, out tipAmount);

                currentBill.TipAmount = tipAmount;

                OrderDao orderDao = new OrderDao();
                bool resCheckout = orderDao.SaveBill(currentBill);
                if (resCheckout)
                {
                    MessageBox.Show("Payment successful!", "Payment", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("Payment unsuccessful...", "Error", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                // Reset the currentBill object and other related data
                currentBill = new Bill();
                listBill.Items.Clear();
                lblTotal.Text = "$0.00";
                lblFoodNonVat.Text = "$0.00";
                lblAlcoholVat.Text = "$0.00";
                txtBoxCash.Text = "";
                lblRestWithCard.Text = "-";
                lblChange.Text = "-";
                cmbPaymentMethod.SelectedIndex = -1;

            }
            else
            {
                MessageBox.Show("Payment unsuccessful...", "Error", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
    }
}

