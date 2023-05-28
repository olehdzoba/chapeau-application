using ChapeauModel;
using ChapeauService;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Design;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ChapeauUI
{
    public partial class OrderView : UserControl
    {
        private ApplicationState global;
        private ChapeauLayout layout;

        private Order currentOrder = new Order();
        private OrderItem? selectedOrderItem;

        private MenuCardType currentMenuCard;
        private MenuCategoryType currentMenuCategory;

        public OrderView(ChapeauLayout layout)
        {
            InitializeComponent();
            this.layout = layout;

            ApplicationState global = ApplicationState.GetInstance();
            this.global = global;

            // TODO: mocking; remove later;
            global.CurrentTable = new Table()
            {
                TableId = 1,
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
            OrderItem? existingItem = currentOrder.OrderItems.Find(ordered => ordered.MenuItem.ItemId == menuItem.ItemId);
            int newCount;

            if (existingItem == null)
            {
                if (!isAddingItem) return;
                AddNewOrderItem(currentOrder, menuItem);
                newCount = 1;

                RenderOrderedItems();
            }
            else
            {
                UpdateExistingItem(existingItem, isAddingItem, currentOrder);
                newCount = existingItem.Count;

                if (newCount == 0) RenderOrderedItems();
            }

            if (existingItem != null && newCount != 0) RenderUpdatedCount(menuItem, newCount);
            UpdateTotalPrice();
        }

        private void AddNewOrderItem(Order currentOrder, MenuItem menuItem)
        {
            OrderItem ordered = new OrderItem()
            {
                MenuItem = menuItem,
                Status = OrderItemStatus.Opened,
                Count = 1,
                Comment = ""
            };

            currentOrder.OrderItems.Add(ordered);
        }

        private void UpdateExistingItem(OrderItem existingItem, bool isAddingItem, Order currentOrder)
        {
            if (isAddingItem) existingItem.Count++;
            else
            {
                existingItem.Count--;
                if (existingItem.Count == 0) currentOrder.OrderItems.Remove(existingItem);
            }
        }

        public void TriggerSelectItem(MenuItem menuItem)
        {
            btnComment.Enabled = true;

            OrderItem foundOrderItem = currentOrder.OrderItems.Find(ordered => ordered.MenuItem.ItemId == menuItem.ItemId);

            if (selectedOrderItem != null && selectedOrderItem != foundOrderItem) DeselectOrderedItem(selectedOrderItem);
            
            selectedOrderItem = foundOrderItem;
        }

        private void DeselectOrderedItem(OrderItem orderItem)
        {
            foreach (MenuItemControl control in flowOrder.Controls)
            {
                if (((MenuItem)control.Tag).ItemId == orderItem.MenuItem.ItemId)
                {
                    control.Deselect();
                    break;
                }
            }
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
            // TODO: create a dedicated function to update count only
            List<MenuItem> menuItems = MenuItemService.GetByCardAndCategory(menuCard, menuCategory);

            flowMenu.Controls.Clear();

            MenuCategoryControl menuCategoryControl = new MenuCategoryControl(menuCategory);
            flowMenu.Controls.Add(menuCategoryControl);

            foreach (MenuItem menuItem in menuItems)
            {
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

        private void RenderUpdatedCount(MenuItem menuItem, int newCount)
        {
            foreach (Control control in flowMenu.Controls)
            {
                if (control is not MenuItemControl) continue;

                if (((MenuItem)control.Tag).ItemId ==  menuItem.ItemId)
                {
                    ((MenuItemControl)control).SetUpdatedCount(newCount);
                    break;
                }
            }

            foreach (Control control in flowOrder.Controls)
            {
                if (control is not MenuItemControl) continue;

                if (((MenuItem)control.Tag).ItemId == menuItem.ItemId)
                {
                    ((MenuItemControl)control).SetUpdatedCount(newCount);
                    break;
                }
            }
        }

        private void UpdateTotalPrice()
        {
            lblTotal.Text = currentOrder.TotalPrice.ToString("c2");
        }

        private void RedirectBack()
        {
            if (currentOrder.OrderItems.Count > 0)
            {
                ConfirmationDialog confirmation = new ConfirmationDialog("Order contains a few items. If you continue, the order will be discarded. Proceed?");
                confirmation.ShowDialog();

                if (confirmation.Result == DialogResult.OK)
                {
                    currentOrder.OrderItems.Clear();
                    layout.ShowView(layout.GetRestaurauntView());
                }
            } else
            {
                layout.ShowView(layout.GetRestaurauntView());
            }
        }

        // ====================================================
        // == Event Handlers
        // ====================================================

        private void btnComment_Click(object sender, EventArgs e)
        {
            if (selectedOrderItem == null) return;

            PromptDialog prompt = new PromptDialog($"Adding comment to: {selectedOrderItem.MenuItem.ShortName}", selectedOrderItem.Comment);
            prompt.ShowDialog();

            if (prompt.Result == DialogResult.Cancel) return;

            selectedOrderItem.Comment = prompt.Value;

            selectedOrderItem = null;
            btnComment.Enabled = false;

            RenderOrderedItems();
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

        private void btnBack_Click(object sender, EventArgs e)
        {
            RedirectBack();
        }

        private void btnDiscard_Click(object sender, EventArgs e)
        {
            ConfirmationDialog confirmation = new ConfirmationDialog("Order contains a few items. If you continue, the order will be discarded. Proceed?");
            confirmation.ShowDialog();

            if (confirmation.Result == DialogResult.OK)
            {
                currentOrder.OrderItems.Clear();
                RedirectBack();
            }
        }

        private void btnPlace_Click(object sender, EventArgs e)
        {
            currentOrder.Number = OrderService.GetLastOrderNumber() + 1;
            currentOrder.PlacementTime = DateTime.Now;
            currentOrder.EmployeeNumber = global.EmployeeAccount.ID;
            currentOrder.TableId = global.CurrentTable.TableId;

            OrderService.PlaceOrder(currentOrder);

            MessageBox.Show("Order has been placed!");
            currentOrder.OrderItems.Clear();
            RedirectBack();
        }
    }
}
