using ChapeauModel;
using ChapeauModel.Enumerations;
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
using static ChapeauUI.KitchenBarView;
using Timer = System.Windows.Forms.Timer;

namespace ChapeauUI
{
    public partial class OrderCardControl : UserControl
    {
        private KitchenBarView kitchenBarView;
        private Timer orderTimer = new Timer();

        public Order Order { get; private set; }

        public OrderCardControl(KitchenBarView kitchenBarView, Order order)
        {
            InitializeComponent();
            Order = order;
            this.kitchenBarView = kitchenBarView;
        }

        private void OrderCardControl_Load(object sender, EventArgs e)
        {
            StartOrderTimer();

            if (Order.IsCompleted)
            {
                btnStart.Hide();
                btnReadyToServe.Hide();
            }
            
            SetOrderTable();
            RenderOrderCard();

            Disposed += (s, e) => StopOrderTimer();
        }

        private void StartOrderTimer()
        {
            orderTimer.Interval = 60000; // waiting time display only minutes
            orderTimer.Tick += (s, e) => DisplayWaitingTime();
            orderTimer.Start();
        }

        private void StopOrderTimer()
        {
            orderTimer.Stop();
            orderTimer.Dispose();
        }

        private void RenderOrderCard()
        {
            UpdateCardStatus();
            UpdateCardButtons();
            DisplayWaitingTime();

            flowOrderItems.Controls.Clear();

            foreach (OrderItem orderItem in Order.OrderItems)
            {
                OrderItemControl orderItemControl = new OrderItemControl(orderItem);
                flowOrderItems.Controls.Add(orderItemControl);
            }
        }

        private async void SetOrderTable()
        {
            int tableNumber = await TableService.GetTableNumberById(Order.TableId);
            lblTableNumber.Text = $"Table {tableNumber}";
            lblTableNumber.Show();
        }

        private void UpdateCardStatus()
        {
            if (Order.IsPreparing)
            {
                flowOrder.BackColor = Color.Yellow;
                lblOrderStatus.Text = "Order (Preparing)";
            }
            else if (Order.IsCompleted)
            {
                flowOrder.BackColor = SystemColors.Control;
                lblOrderStatus.Text = "Order (Completed)";
            }
            else
            {
                flowOrder.BackColor = SystemColors.Control;
                lblOrderStatus.Text = "Order (Running)";
            }
        }

        private void DisplayWaitingTime()
        {
            if (Order.IsCompleted)
            {
                lblWaitingTime.Text = $"Placed at {Order.PlacementTime:HH:mm}";
            }
            else
            {
                TimeSpan waitingTime = DateTime.Now - Order.PlacementTime;
                lblWaitingTime.Text = $"Placed {waitingTime.TotalMinutes:f0} minutes ago";
            }
        }

        private void UpdateCardButtons()
        {
            if (Order.IsPreparing)
            {
                btnStart.Enabled = false;
                btnReadyToServe.Enabled = true;
            }
            else
            {
                btnStart.Enabled = true;
                btnReadyToServe.Enabled = false;
            }
        }

        private void BtnStart_Click(object sender, EventArgs e)
        {
            // first update local model then the database
            Order.SetStatus(OrderItemStatus.Preparing);
            OrderService.UpdateOrderStatus(Order, OrderItemStatus.Preparing);

            // re-render to display that order is being prepared
            RenderOrderCard();
        }

        private void BtnReadyToServe_Click(object sender, EventArgs e)
        {
            // first update local model then the database
            Order.SetStatus(OrderItemStatus.Ready);
            OrderService.UpdateOrderStatus(Order, OrderItemStatus.Ready);

            // once order is ready it is removed so no need to re-render
            kitchenBarView.TriggerOrderReady(Order);
        }
    }
}
