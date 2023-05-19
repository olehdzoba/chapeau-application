using ChapeauModel;
using ChapeauService;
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
    public partial class OrderView : UserControl
    {
        private List<OrderedItem> orderedItems = new List<OrderedItem>();

        public OrderView()
        {
            InitializeComponent();
        }

        public void LoadMenu(MenuCard menuCard)
        {
            foreach (PickableMenuItem pickableMenuItem in flowMenu.Controls)
            {
                pickableMenuItem.Unsubscribe();
            }

            flowMenu.Controls.Clear();

            List<MenuItem> menuItems = MenuItemsService.GetByMenu(menuCard);

            foreach (MenuItem item in menuItems)
            {
                PickableMenuItem pickableMenuItem = new PickableMenuItem(item, this);
                flowMenu.Controls.Add(pickableMenuItem);
            }
        }

        public void UpdateOrderedItem(PickableMenuItem pickableItem)
        {

            OrderedItem? orderedItem = orderedItems.Find(item => item.ItemId == ((MenuItem)pickableItem.Tag).ItemId);

            if (orderedItem != null)
            {
                orderedItem.Count = pickableItem.Count;
            }
            else
            {
                MenuItem menuItem = (MenuItem)pickableItem.Tag;

                orderedItem = new OrderedItem()
                {
                    ItemId = menuItem.ItemId,
                    Name = menuItem.Name,
                    Count = 1,
                };
                orderedItems.Add(orderedItem);
            }

            RefreshOrderedItems();
        }

        private void RefreshOrderedItems()
        {
            listOrdered.Items.Clear();

            foreach (OrderedItem item in orderedItems)
            {
                ListViewItem li = new ListViewItem(new string[]
                {
                    item.Name,
                    item.Count.ToString()
                });

                li.Tag = item;
                listOrdered.Items.Add(li);
            }
        }

        private void RedirectBack()
        {
            // redirect to restaurant view
        }

        private void btnLunch_Click(object sender, EventArgs e)
        {
            LoadMenu(MenuCard.Lunch);
        }

        private void btnDinner_Click(object sender, EventArgs e)
        {
            LoadMenu(MenuCard.Dinner);
        }

        private void btnDrinks_Click(object sender, EventArgs e)
        {
            LoadMenu(MenuCard.Drinks);
        }

        private void btnDiscard_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Are you sure you want to discard the order?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                // ...
            }

            RedirectBack();
        }

        private void btnPlace_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Order has been placed!");
            RedirectBack();
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            RedirectBack();
        }
    }
}
