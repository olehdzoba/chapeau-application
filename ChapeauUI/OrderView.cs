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
        private ChapeauLayout chapeauLayout;
        private ApplicationState applicationState = ApplicationState.GetInstance();

        private Order currentOrder = new Order();
        private OrderItem? selectedOrderItem;

        public OrderView(ChapeauLayout chapeuaLayout)
        {
            this.chapeauLayout = chapeuaLayout;
            InitializeComponent();
        }

        private void OrderView_VisibleChanged(object sender, EventArgs e)
        {
            if (!Visible) return;
            // TODO: a little stupid to check it 
            if (applicationState.CurrentTable == null)
            {
                chapeauLayout.ShowRestaurantView();
                return;
            }

            LoadMenu(MenuCardType.Lunch, MenuCategoryType.Starters);
        }

        public void LoadMenu(MenuCardType menuCard, MenuCategoryType menuCategory)
        {

            RenderCategoryButtons(menuCard);
            RenderMenuItems(menuCard, menuCategory);
        }

        public void UpdateOrderedItem(MenuItem menuItem, bool isAddingItem)
        {
            int newCount;

            if (isAddingItem) newCount = currentOrder.AddMenuItem(menuItem);
            else newCount = currentOrder.RemoveMenuItem(menuItem);

            RenderUpdatedCount(flowMenu, menuItem, newCount);
            RenderUpdatedCount(flowOrder, menuItem, newCount);

            if ((isAddingItem && newCount == 1) || (!isAddingItem && newCount == 0))
            {
                // re-render entire list only if item was deleted or new item added (for performance)
                RenderOrderedItems();
            }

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
                if (control.MenuItem.ItemId == orderItem.MenuItem.ItemId)
                {
                    control.RemoveSelection();
                    break;
                }
            }
        }

        private void RenderCategoryButtons(MenuCardType menuCard)
        {
            List<MenuCategoryType> menuCategories = MenuService.GetCardCategories(menuCard);

            tableCategories.ColumnStyles.Clear();
            tableCategories.Controls.Clear();

            for (int i = 0; i < menuCategories.Count; i++)
            {
                MenuCategoryType menuCategory = menuCategories[i];

                Button categoryButton = new Button();
                categoryButton.Text = menuCategory.ToDisplayString();
                categoryButton.Dock = DockStyle.Fill;

                categoryButton.Click += (s, e) => LoadMenu(menuCard, menuCategory);

                tableCategories.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f / menuCategories.Count));
                tableCategories.Controls.Add(categoryButton, i, 0);
            }
        }

        private void RenderMenuItems(MenuCardType menuCard, MenuCategoryType menuCategory)
        {
            List<MenuItem> menuItems = MenuService.GetByCardAndCategory(menuCard, menuCategory);

            lblCategory.Text = menuCategory.ToLongDisplayString();

            flowMenu.Controls.Clear();

            foreach (MenuItem menuItem in menuItems)
            {
                int initialCount = currentOrder.CountMenuItems(menuItem);

                MenuItemControl menuItemControl = new MenuItemControl(this, menuItem, initialCount, "", false);
                flowMenu.Controls.Add(menuItemControl);
            }
        }

        private void RenderOrderedItems()
        {
            flowOrder.Controls.Clear();
            btnComment.Enabled = false;

            foreach (OrderItem orderItem in currentOrder.OrderItems)
            {
                MenuItemControl orderedItem = new MenuItemControl(this, orderItem.MenuItem, orderItem.Count, orderItem.Comment, true);
                flowOrder.Controls.Add(orderedItem);
            }
        }

        private void RenderUpdatedCount(FlowLayoutPanel parentFlow, MenuItem menuItem, int newCount)
        {
            foreach (MenuItemControl control in parentFlow.Controls)
            {
                if (control.MenuItem.ItemId == menuItem.ItemId)
                {
                    control.SetUpdatedCount(newCount);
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
                MessageBox.Show("Order contains items. Please discard the order instead!");
            }
            else
            {
                chapeauLayout.ShowRestaurantView();
            }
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
            if (currentOrder.OrderItems.Count == 0)
            {
                RedirectBack();
                return;
            }

            ConfirmationDialog confirmation = new ConfirmationDialog("Do you want to discard the order?");
            confirmation.ShowDialog(this);

            if (confirmation.Result == DialogResult.OK)
            {
                ClearOrder();
                RedirectBack();
            }
        }

        private void btnPlace_Click(object sender, EventArgs e)
        {
            currentOrder.PlacementTime = DateTime.Now;
            currentOrder.EmployeeNumber = applicationState.EmployeeAccount.EmployeeNumber;
            currentOrder.TableId = applicationState.CurrentTable.TableId;

            OrderService.SaveOrder(currentOrder);

            MessageBox.Show("Order has been placed!");

            ClearOrder();
            RedirectBack();
        }
    }
}
