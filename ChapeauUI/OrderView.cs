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
        private ChapeauLayout layout;
        private List<MenuItem> orderedItems = new List<MenuItem>();
        private Dictionary<MenuItem, string> orderComments = new Dictionary<MenuItem, string>();

        public OrderView(ChapeauLayout layout)
        {
            InitializeComponent();
            this.layout = layout;
        }

        public void LoadMenu(MenuCard menuCard)
        {
            flowMenu.Controls.Clear();

            List<MenuItem> menuItems = MenuItemsService.GetByMenu(menuCard);

            MenuCategory? currentCategory = null;

            foreach (MenuItem item in menuItems)
            {
                if (currentCategory == null || item.MenuCategory != currentCategory)
                {
                    // create a new control for a new category
                    MenuCategoryControl menuCategorySeperation = new MenuCategoryControl(item.MenuCategory);
                    flowMenu.Controls.Add(menuCategorySeperation);
                    currentCategory = item.MenuCategory;
                }

                MenuItemControl pickableMenuItem = new MenuItemControl(item, this);
                flowMenu.Controls.Add(pickableMenuItem);
            }
        }

        public void UpdateOrderedItem(MenuItemControl pickableItem, bool addingItem)
        {
            if (addingItem) orderedItems.Add((MenuItem)pickableItem.Tag);
            else orderedItems.Remove((MenuItem)pickableItem.Tag);

            RenderOrderedItems();
            UpdateTotalPrice();
        }

        private void RenderOrderedItems()
        {
            listOrdered.Items.Clear();
            btnComment.Enabled = false;

            foreach (MenuItem item in orderedItems.Distinct())
            {
                int count = orderedItems.Count(ordered => item == ordered);

                string comment = orderComments.ContainsKey(item) ? orderComments[item] : "";
                if (comment.Length > 0) MessageBox.Show(comment);

                ListViewItem li = new ListViewItem(new string[]
                {
                    item.Name,
                    count.ToString()
                });

                li.Tag = item;

                listOrdered.Items.Add(li);
            }
        }

        private void UpdateTotalPrice()
        {
            decimal totalPrice = 0;

            foreach (MenuItem item in orderedItems)
            {
                totalPrice += item.Price;
            }

            lblTotal.Text = totalPrice.ToString("c2");
        }

        private void RedirectBack()
        {
            layout.ShowView(layout.GetRestaurauntView());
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

        private void listOrdered_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listOrdered.SelectedItems.Count > 0)
            {
                btnComment.Enabled = true;
            }
            else
            {
                btnComment.Enabled = false;
            }
        }

        private void btnComment_Click(object sender, EventArgs e)
        {
            MenuItem menuItem = (MenuItem)listOrdered.SelectedItems[0].Tag;

            string initialPrompt = "";
            if (orderComments.ContainsKey(menuItem))
            {
                initialPrompt = orderComments[menuItem];
            }

            string userComment = Microsoft.VisualBasic.Interaction.InputBox($"Adding comment to: {menuItem.Name}", "Prompt", initialPrompt);
            orderComments[menuItem] = userComment;

            RenderOrderedItems();
        }
    }
}
