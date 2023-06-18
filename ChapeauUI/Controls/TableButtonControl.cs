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
            SetTableNumber();
            SetBackColor();
            SetRunningOrders();
            StartRefreshing();

            // to ensure that there are no memory leaks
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
            // we don't want to refresh labels if they are hidden (performance optimization)
            if (!restaurauntView.IsActiveView) return;

            if (Table.Status == TableStatus.Free)
            {
                ReadyLbl.Hide();
                PreparingLbl.Hide();
                Openlbl.Hide();
                // no need to fetch for free tables
                return;
            }
            else
            {
                ReadyLbl.Show();
                PreparingLbl.Show();
                Openlbl.Show();
            }

            // making async requests to improve performance
            int readyOrders = await OrderService.CountOrderItemsByStatus(Table, OrderItemStatus.Ready);
            int preparingOrders = await OrderService.CountOrderItemsByStatus(Table, OrderItemStatus.Preparing);
            int openOrders = await OrderService.CountOrderItemsByStatus(Table, OrderItemStatus.Opened);

            if (readyOrders > 0) ReadyLbl.Text = $"{readyOrders} ready";
            if (preparingOrders > 0) PreparingLbl.Text = $"{preparingOrders} preparing";
            if (openOrders > 0) Openlbl.Text = $"{openOrders} open";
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

            if (IsSelected)
            {
                restaurauntView.SetSelectedTable(Table);
            }
            else
            {
                restaurauntView.SetSelectedTable(null);
            }
        }
    }
}
