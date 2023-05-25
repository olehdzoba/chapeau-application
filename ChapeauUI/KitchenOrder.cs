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
    public partial class KitchenOrder : UserControl
    {
        public KitchenOrder(Order order)
        {
            InitializeComponent();
            LoadOrder(order);
        }

        public void LoadOrder(Order order)
        {
            flowOrder.Controls.Clear();

            order = OrderService.GetOrderWithItems(order.Id);
            //order.OrderItems = orderSErved.GetOrderItems(order.id);

            MenuCategory? currentCategory = null;

            foreach (OrderItem orderItem in order.OrderItems)
            {
                if (currentCategory == null || orderItem.MenuItem.MenuCategory != currentCategory)
                {
                    // Create a new control for a new category
                    MenuCategorySeperation menuCategorySeperation = new MenuCategorySeperation(orderItem.MenuItem.MenuCategory);
                    flowOrder.Controls.Add(menuCategorySeperation);
                    currentCategory = orderItem.MenuItem.MenuCategory;
                }

                KitchenOrderMenuItem kitchenOrderMenuItem = new KitchenOrderMenuItem(orderItem);

                flowOrder.Controls.Add(kitchenOrderMenuItem);
            }
        }
    }
}
