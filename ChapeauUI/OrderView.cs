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
        private ChapeauLayout layout;
        private ApplicationState global = ApplicationState.GetInstance();

        private Order currentOrder = new Order();
        private OrderItem? selectedOrderItem;

        public OrderView(ChapeauLayout layout)
        {
            this.layout = layout;
            InitializeComponent();

            // TODO: implement onvisibility change
            //orderView.LoadMenu(MenuCardType.Lunch, MenuCategoryType.Starters);
        }

        public void LoadMenu(MenuCardType menuCard, MenuCategoryType menuCategory)
        {
            RenderCategoryButtons(menuCard);
            RenderMenuItems(menuCard, menuCategory);
        }

        public void UpdateOrderedItem(MenuItem menuItem, bool isAddingItem)
        {
            if (isAddingItem)
            {
                int newCount = OrderService.IncreaseOrderItem(currentOrder, menuItem);
                if (newCount == 1)
                {
                    RenderOrderedItems();
                    RenderUpdatedCount(flowMenu, menuItem, newCount);
                }
                else
                {
                    RenderUpdatedCount(flowMenu, menuItem, newCount);
                    RenderUpdatedCount(flowOrder, menuItem, newCount);
                }
            }
            else
            {
                int newCount = OrderService.DescreaseOrderItem(currentOrder, menuItem);
                if (newCount == 0)
                {
                    RenderOrderedItems();
                    RenderUpdatedCount(flowMenu, menuItem, newCount);
                }
                else
                {
                    RenderUpdatedCount(flowMenu, menuItem, newCount);
                    RenderUpdatedCount(flowOrder, menuItem, newCount);
                }
            }

            //RenderUpdatedCount(flowMenu, menuItem, newCount);
            UpdateTotalPrice();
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

        private void RenderUpdatedCount(FlowLayoutPanel parentFlow, MenuItem menuItem, int newCount)
        {
            foreach (Control control in parentFlow.Controls)
            {
                if (control is not MenuItemControl) continue;

                if (((MenuItem)control.Tag).ItemId == menuItem.ItemId)
                {
                    ((MenuItemControl)control).SetUpdatedCount(newCount);
                    break;
                }
            }
        }

        private void SetTableNumber(int tableNumber)
        {
            lblTable.Text = $"Table {tableNumber}";
        }
        private void UpdateTotalPrice()
        {
            lblTotal.Text = currentOrder.TotalPrice.ToString("c2");
        }

        private void ClearOrder()
        {
            currentOrder.OrderItems.Clear();
            flowOrder.Controls.Clear();
        }


        private void RedirectBack()
        {
            if (currentOrder.OrderItems.Count > 0)
            {
                MessageBox.Show("Order contains a few items. Please discard the order instead!");
            }
            else
            {
                layout.ShowRestaurantView();
            }
        }

        // ====================================================
        // == Event Handlers
        // ====================================================

        private void OrderView_VisibleChanged(object sender, EventArgs e)
        {
            if (global.CurrentTable != null) SetTableNumber(global.CurrentTable.TableNumber);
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

        private void btnComment_Click(object sender, EventArgs e)
        {
            if (selectedOrderItem == null) return;

            PromptDialog prompt = new PromptDialog($"Adding comment to: {selectedOrderItem.MenuItem.ShortName}", selectedOrderItem.Comment);
            prompt.ShowDialog(this);

            if (prompt.Result == DialogResult.Cancel) return;

            selectedOrderItem.Comment = prompt.Value;

            selectedOrderItem = null;
            btnComment.Enabled = false;

            RenderOrderedItems();
        }

        private void btnDiscard_Click(object sender, EventArgs e)
        {
            if (currentOrder.OrderItems.Count > 0)
            {
                ConfirmationDialog confirmation = new ConfirmationDialog("Do you want to discard the order?");
                confirmation.ShowDialog(this);

                if (confirmation.Result == DialogResult.OK)
                {
                    ClearOrder();
                    RedirectBack();
                }
            }
            else
            {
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

            ClearOrder();
            RedirectBack();
        }

        
    }
}
