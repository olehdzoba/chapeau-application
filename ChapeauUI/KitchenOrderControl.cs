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
            flowOrderItems.Controls.Clear();

            order = OrderService.GetOneOrder(order.Id);

            foreach (OrderItem orderItem in order.OrderItems)
            {
                OrderItemControl kitchenOrderMenuItem = new OrderItemControl(orderItem);
                flowOrderItems.Controls.Add(kitchenOrderMenuItem);
            }

            lblOrderNumber.Text = order.Number.ToString(); //yeeey works
            lblTableInfo.Text = "Table #" + order.TableId.ToString() + " " + "Employee #" + order.EmployeeNumber + " " + order.PlacementTime.ToString("HH:mm");
            // Set buttons visible
            btnStart.Visible = true;
            btnReadyToServe.Visible = true;
        }

    }
}
