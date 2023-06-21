using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ChapeauModel;
using ChapeauService;
using Timer = System.Windows.Forms.Timer;

namespace ChapeauUI
{
    public partial class TableButtonControl : UserControl
    {
        private RestaurauntView restaurauntView;
        private Timer refreshTimer = new Timer();

        public bool IsSelected { get; private set; } = false;

        public Table Table { get; private set; }

        public TableButtonControl(RestaurauntView restaurauntView, Table buttonTable)
        {
            InitializeComponent();
            this.restaurauntView = restaurauntView;
            Table = buttonTable;
        }

        private void TableButtonControl_Load(object sender, EventArgs e)
        {
            SetRunningOrders();
            SetTableNumber();
            SetBackColor();
            StartRefreshing();

            // component is re-created multiple times so should be disposed to avoid memory leaks
            Disposed += (s, e) => StopRefreshing();
        }

        private void StartRefreshing()
        {
            refreshTimer.Start();
            refreshTimer.Interval = 5000;
            refreshTimer.Tick += (s, e) => SetRunningOrders();
        }

        private void StopRefreshing()
        {
            refreshTimer.Stop();
            refreshTimer.Dispose();
            refreshTimer = null;
        }

        private async void SetRunningOrders()
        {
            // we don't want to refresh order counts if they are hidden (performance optimization)
            if (!restaurauntView.IsActiveView) return;

            if (Table.Status == TableStatus.Free)
            {
                ReadyLbl.Hide();
                PreparingLbl.Hide();
                Openedlbl.Hide();
                // no need to fetch for free tables
                return;
            }
            else
            {
                ReadyLbl.Show();
                PreparingLbl.Show();
                Openedlbl.Show();
            }

            // making async requests to improve performance
            int readyOrders = await OrderService.CountOrderItemsByStatus(Table, OrderItemStatus.Ready);
            int preparingOrders = await OrderService.CountOrderItemsByStatus(Table, OrderItemStatus.Preparing);
            int openedOrders = await OrderService.CountOrderItemsByStatus(Table, OrderItemStatus.Opened);

            ReadyLbl.Text = $"{readyOrders} ready";
            PreparingLbl.Text = $"{preparingOrders} preparing";
            Openedlbl.Text = $"{openedOrders} opened";
        }

        public void RemoveSelection()
        {
            IsSelected = false;
            SetBackColor();
        }

        private void SetTableNumber()
        {
            Table_Number.Text = Table.TableNumber.ToString();
        }

        private void SetBackColor()
        {
            if (IsSelected)
                BackColor = Color.Blue;
            else if (Table.Status == TableStatus.Free)
                BackColor = Color.Green;
            else
                BackColor = Color.Red;
        }

        private void TableButtonControl_Click(object sender, EventArgs e)
        {
            restaurauntView.DeselectAllTables();

            IsSelected = true;
            SetBackColor();

            restaurauntView.SetSelectedTable(Table);
        }
    }
}
