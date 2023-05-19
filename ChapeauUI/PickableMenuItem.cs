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
    public partial class PickableMenuItem : UserControl
    {
        private OrderView? orderView;

        public int Count { get; private set; }

        public PickableMenuItem(MenuItem menuItem, OrderView orderView)
        {
            InitializeComponent();
            this.orderView = orderView;

            Count = 0;

            lblItemName.Text = menuItem.Name;
            lblPrice.Text = menuItem.Price.ToString("f2");
            lblCount.Text = Count.ToString();

            Tag = menuItem;
        }

        public void Unsubscribe()
        {
            this.orderView = null;
        }

        private void btnRemove_Click(object sender, EventArgs e)
        {
            if (Count - 1 < 0) return;
            Count -= 1;
            if (orderView != null) orderView.UpdateOrderedItem(this);
            lblCount.Text = Count.ToString();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            Count += 1;
            if (orderView != null) orderView.UpdateOrderedItem(this);
            lblCount.Text = Count.ToString();
        }

    }
}
