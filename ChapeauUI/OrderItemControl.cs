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
    public partial class OrderItemControl : UserControl
    {
        public OrderItem OrderItem { get; }

        public OrderItemControl(OrderItem orderItem)
        {
            InitializeComponent();
            OrderItem = orderItem;

            if (!string.IsNullOrEmpty(orderItem.Comment))
            {
                lblMenuItemComment.Visible = true;
            }
            else
            {
                lblMenuItemComment.Visible = false;
            }

            UpdateDisplay();
        }

        private void UpdateDisplay()
        {
            lblKitchenMenuItem.Text = OrderItem.MenuItem.Name;
            lblItemAmount.Text = OrderItem.Count.ToString();
            lblMenuItemComment.Text = OrderItem.Comment;
        }

        private void lblItemAmount_Click(object sender, EventArgs e)
        {

        }
    }
}