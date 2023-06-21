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
        public OrderItem OrderItem { get; private set; }

        public OrderItemControl(OrderItem orderItem)
        {
            InitializeComponent();
            OrderItem = orderItem;

            UpdateDisplay();
        }

        private void UpdateDisplay()
        {
            if (!string.IsNullOrEmpty(OrderItem.Comment))
            {
                lblMenuItemComment.Visible = true;
            }
            else
            {
                lblMenuItemComment.Visible = false;
            }
            
            lblKitchenMenuItem.Text = OrderItem.MenuItem.Name;
            lblItemAmount.Text = OrderItem.Count.ToString();
            lblMenuItemComment.Text = OrderItem.Comment;
        }
    }
}