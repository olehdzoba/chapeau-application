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
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace ChapeauUI
{
    public partial class KitchenView : UserControl
    {
        private ChapeauLayout layout;

        public KitchenView(ChapeauLayout layout)
        {
            this.layout = layout;
            InitializeComponent();
            LoadOrders();
        }

        public void LoadOrders()
        {
            kitchenTableLayout.Controls.Clear();
            List<Order> orders = OrderService.GetLatestFive();

            for (int i = 0; i < Math.Min(orders.Count, 5); i++)
            {
                Order order = orders[i];
                //KitchenOrderControl kitchenOrder = new KitchenOrderControl(order);
                //kitchenTableLayout.Controls.Add(kitchenOrder, i, 0);
            }
        }
    }
}
