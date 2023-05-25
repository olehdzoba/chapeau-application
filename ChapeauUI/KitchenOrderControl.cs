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
    public partial class KitchenOrderControl : UserControl
    {
        public KitchenOrderControl(Order order)
        {
            InitializeComponent();
            LoadOrder(order);
        }

        public void LoadOrder(Order order)
        {
            flowOrder.Controls.Clear();

            order = OrderService.GetOrderWithItems(order.Id);
            //order.OrderItems = orderSErved.GetOrderItems(order.id);

            MenuCategoryType? currentCategory = null;

            foreach (OrderItem orderItem in order.OrderItems)
            {
                if (currentCategory == null || orderItem.MenuItem.MenuCategoryType != currentCategory)
                {
                    // Create a new control for a new category
                    MenuCategoryControl menuCategorySeperation = new MenuCategoryControl(orderItem.MenuItem.MenuCategoryType);
                    flowOrder.Controls.Add(menuCategorySeperation);
                    currentCategory = orderItem.MenuItem.MenuCategoryType;
                }

                OrderItemControl kitchenOrderMenuItem = new OrderItemControl(orderItem);

                flowOrder.Controls.Add(kitchenOrderMenuItem);
            }
        }
    }
}
