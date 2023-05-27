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

        private Order currentOrder = new Order();

        private MenuCardType currentMenuCard;
        private MenuCategoryType currentMenuCategory;

        public OrderView(ChapeauLayout layout)
        {
            InitializeComponent();
            this.layout = layout;

            ApplicationState global = ApplicationState.GetInstance();
            // TODO: mocking; remove later;
            global.CurrentTable = new Table()
            {
                TableNumber = 1,
                Status = TableStatus.Occupied,
            };

            global.EmployeeAccount = new Employee()
            {
                ID = 233 // should be employee number
            };

            lblTable.Text = $"Table {global.CurrentTable.TableNumber}";
        }

        public void LoadMenu(MenuCardType menuCard, MenuCategoryType menuCategory)
        {
            currentMenuCard = menuCard;
            currentMenuCategory = menuCategory;

            RenderCategoryButtons(menuCard);
            RenderMenuItems(menuCard, menuCategory);
        }

        public void UpdateOrderedItem(MenuItem menuItem, bool isAddingItem)
        {
            OrderItem? found = currentOrder.OrderItems.Find(ordered => ordered.MenuItem.ItemId == menuItem.ItemId);
             
            if (found == null)
            {
                if (!isAddingItem) return;

                OrderItem ordered = new OrderItem()
                {
                    MenuItem = menuItem,
                    Status = OrderItemStatus.Opened,
                    Count = 1,
                    Comment = "",
                };

                currentOrder.OrderItems.Add(ordered);
            } else
            {
                if (isAddingItem)
                {
                    found.Count++;
                } else
                {
                    found.Count--;
                    if (found.Count == 0)
                    {
                        currentOrder.OrderItems.Remove(found);
                    }
                }
            }
            
            RenderOrderedItems();
            RenderMenuItems(currentMenuCard, currentMenuCategory);
            UpdateTotalPrice();
        }
        
        private void RenderCategoryButtons(MenuCardType menuCard)
        {
            List<MenuCategoryType> menuCategories = MenuCategoryService.GetCardCategories(menuCard);

            flowCategoryButtons.Controls.Clear();
            
            foreach (MenuCategoryType menuCategory in menuCategories)
            {
                MenuCategoryButtonControl menuCategoryButtonControl = new MenuCategoryButtonControl(
                    this,
                    menuCard,
                    menuCategory,
                    flowCategoryButtons.Width, // parent width
                    flowCategoryButtons.Height, // parent height
                    menuCategories.Count, // categories count
                    menuCategory == menuCategories.Last() // is last
                );

                menuCategoryButtonControl.Tag = menuCategory;

                flowCategoryButtons.Controls.Add(menuCategoryButtonControl);
            }
        }

        private void RenderMenuItems(MenuCardType menuCard, MenuCategoryType menuCategory)
        {
            List<MenuItem> menuItems = MenuItemService.GetByCardAndCategory(menuCard, menuCategory);

            flowMenu.Controls.Clear();

            MenuCategoryType? currentCategory = null;

            foreach (MenuItem menuItem in menuItems)
            {
                if (currentCategory == null || menuItem.MenuCategoryType != currentCategory)
                {
                    MenuCategoryControl menuCategoryControl = new MenuCategoryControl(menuItem.MenuCategoryType);
                 
                    flowMenu.Controls.Add(menuCategoryControl);
                    currentCategory = menuItem.MenuCategoryType;
                }

                OrderItem? orderedItem = currentOrder.OrderItems.Find(ordered => ordered.MenuItem.ItemId == menuItem.ItemId);
                int initialCount = orderedItem == null ? 0 : orderedItem.Count;

                MenuItemControl menuItemControl = new MenuItemControl(menuItem, initialCount, "", flowMenu.Width, false, this);
                flowMenu.Controls.Add(menuItemControl);
            }
        }

        private void RenderOrderedItems()
        {
            flowOrder.Controls.Clear();
            btnComment.Enabled = false;

            foreach (OrderItem item in currentOrder.OrderItems)
            {
                MenuItemControl orderedItem = new MenuItemControl(item.MenuItem, item.Count, item.Comment, flowOrder.Width, true, this);
                flowOrder.Controls.Add(orderedItem);
            }
        }

        private void UpdateTotalPrice()
        {
            decimal totalPrice = 0;

            foreach (OrderItem item in currentOrder.OrderItems)
            {
                totalPrice += item.MenuItem.Price * item.Count;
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
            LoadMenu(MenuCardType.Lunch, MenuCategoryType.Starters);
        }

        private void btnDinner_Click(object sender, EventArgs e)
        {
            LoadMenu(MenuCardType.Dinner, MenuCategoryType.Starters);
        }

        private void btnDrinks_Click(object sender, EventArgs e)
        {
            LoadMenu(MenuCardType.Drinks, MenuCategoryType.SoftDrinks);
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
            //if (listOrdered.SelectedItems.Count > 0)
            //{
            //    btnComment.Enabled = true;
            //}
            //else
            //{
            //    btnComment.Enabled = false;
            //}
        }

        private void btnComment_Click(object sender, EventArgs e)
        {
            //MenuItem menuItem = (MenuItem)listOrdered.SelectedItems[0].Tag;

            //string initialPrompt = "";
            //if (orderComments.ContainsKey(menuItem))
            //{
            //    initialPrompt = orderComments[menuItem];
            //}

            //string userComment = Microsoft.VisualBasic.Interaction.InputBox($"Adding comment to: {menuItem.Name}", "Prompt", initialPrompt);
            //orderComments[menuItem] = userComment;

            //RenderOrderedItems();
        }
    }
}
