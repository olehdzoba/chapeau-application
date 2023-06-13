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
using static ChapeauUI.KitchenAndBarView;
using Timer = System.Windows.Forms.Timer;

namespace ChapeauUI
{
    public partial class KitchenAndBarOrderControl : UserControl
    {
        public Order order;
        private ViewMode currentViewMode;
        private bool isPreparingOrder; // Store the status information
        private Timer timer;
        public event Action<Order> OrderReady;


        public bool IsCompletedOrderView { get; set; }

        public KitchenAndBarOrderControl(Order order, ViewMode currentViewMode, bool isCompletedOrderView)
        {
            InitializeComponent();
            this.order = order;
            this.currentViewMode = currentViewMode;
            this.IsCompletedOrderView = isCompletedOrderView;
            LoadOrder();

            timer = new Timer();
            timer.Interval = 1000; // 1 second
            timer.Tick += Timer_Tick;
            timer.Start();

            DisplayWaitingTime(); // Show initial waiting time

            //Add event handlers for button clicks
            btnStart.Click += BtnStart_Click;
            btnReadyToServe.Click += BtnReadyToServe_Click;

            // Set the initial button states
            UpdateButtonStates();

            // Set the visibility of buttons based on the IsCompletedOrderView property
            btnStart.Visible = !IsCompletedOrderView;
            btnReadyToServe.Visible = !IsCompletedOrderView;
        }



        private void LoadOrder()
        {
            LoadOrderItems();
            SetOrderInfo();
            UpdateOrderStatusVisuals(); // Update the visuals based on the stored status
        }

        private void LoadOrderItems()
        {
            flowOrderItems.Controls.Clear();
            isPreparingOrder = false; // Reset the status information

            foreach (OrderItem orderItem in order.OrderItems)
            {
                if (ShouldDisplayOrderItem(orderItem))
                {
                    OrderItemControl kitchenOrderMenuItem = new OrderItemControl(orderItem);
                    flowOrderItems.Controls.Add(kitchenOrderMenuItem);

                    if (orderItem.Status == OrderItemStatus.Preparing)
                        isPreparingOrder = true;
                }
            }
        }

        private void SetOrderInfo()
        {
            EmployeeService employeeService = new EmployeeService();
            Employee employee = employeeService.GetEmployeeByID(order.EmployeeNumber); //getting employee object from employeeNumber of the order

            lblOrderNumber.Text = "Order " + order.Number.ToString();
            lblTableInfo.Text = "Table " + order.TableId.ToString() + " : " + employee.FirstName + " " + order.PlacementTime.ToString("HH:mm");
            // Set buttons visible
            btnStart.Visible = true;
            btnReadyToServe.Visible = true;
        }

        private bool ShouldDisplayOrderItem(OrderItem orderItem)
        {
            if (currentViewMode == ViewMode.Kitchen)
            {
                return orderItem.MenuItem.Type == MenuItemType.Food && order.OrderItems.Any(oi => oi.MenuItem.Type == MenuItemType.Food);
            }
            else if (currentViewMode == ViewMode.Bar)
            {
                return orderItem.MenuItem.Type != MenuItemType.Food && order.OrderItems.Any(oi => oi.MenuItem.Type != MenuItemType.Food);
            }

            return false;
        }


        private void BtnStart_Click(object sender, EventArgs e)
        {
            UpdateOrderItemsStatus(OrderItemStatus.Preparing);
            isPreparingOrder = true; // Update the status information
            UpdateOrderStatusVisuals(); // Update the visuals based on the updated status
            UpdateButtonStates();
        }

        private void BtnReadyToServe_Click(object sender, EventArgs e)
        {
            UpdateOrderItemsStatus(OrderItemStatus.Ready);
            isPreparingOrder = false; // Update the status information
            UpdateOrderStatusVisuals(); // Update the visuals based on the updated status
            UpdateButtonStates();
            OrderReady?.Invoke(order);
        }

        private void UpdateOrderItemsStatus(OrderItemStatus status)
        {
            foreach (OrderItem orderItem in order.OrderItems)
            {
                if (ShouldDisplayOrderItem(orderItem)) // Check if the order item should be updated based on the current view mode
                {
                    orderItem.Status = status;
                    // Update the order item status in the database
                    OrderService.UpdateOrderItemsStatus(orderItem);
                }
            }

            // Reload the order items to reflect the updated statuses
            LoadOrderItems();
        }


        private void UpdateOrderStatusVisuals()
        {
            if (isPreparingOrder)
            {
                flowOrder.BackColor = Color.Yellow;
                lblOrderNumber.Text = lblOrderNumber.Text.TrimEnd(')') + " (Preparing)";
            }
            else
            {
                flowOrder.BackColor = SystemColors.Control;
                lblOrderNumber.Text = lblOrderNumber.Text.Replace(" (Preparing)", "");
            }
        }

        private void DisplayWaitingTime()
        {
            if (!IsCompletedOrderView)
            {
                TimeSpan waitingTime = DateTime.Now - order.PlacementTime;
                lblWaitingTime.Text = string.Format(" : {0} minutes", (int)waitingTime.TotalMinutes);
            }
            else
            {
                lblWaitingTime.Text = " ";
            }

        }

        private void Timer_Tick(object sender, EventArgs e)
        {
            DisplayWaitingTime();
        }

        private void UpdateButtonStates()
        {
            if (isPreparingOrder)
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
    }
}
