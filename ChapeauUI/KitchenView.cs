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
        public KitchenView()
        {
            InitializeComponent();
            LoadOrders();
        }

        public void LoadOrders()
        {
            kitchenTableLayout.Controls.Clear();
            List<Order> orders = OrderService.GetLatestFive();

            MessageBox.Show(orders.Count.ToString());

            for (int i = 0; i < Math.Min(orders.Count, 5); i++)
            {

                MessageBox.Show(i.ToString());
                Order order = orders[i];
                KitchenOrderControl kitchenOrder = new KitchenOrderControl(order);

                //kitchenTableLayout.Controls.Add(new Label() { Text = $"Item: {i}"}, i, 0);
                kitchenTableLayout.Controls.Add(kitchenOrder, i, 0);
                //kitchenTableLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f / Math.Min(orders.Count, 5)));
            }
        }
    }
}
