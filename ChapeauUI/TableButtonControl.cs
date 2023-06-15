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

namespace ChapeauUI
{
    public partial class TableButtonControl : UserControl
    {
        private RestaurauntView restaurauntView;
        private Table buttonTable;

        public bool IsSelected { get; private set; } = false;

        public Table Table
        {
            get { return buttonTable; }
        }

        public TableButtonControl(RestaurauntView restaurauntView, Table buttonTable)
        {
            InitializeComponent();
            this.restaurauntView = restaurauntView;
            this.buttonTable = buttonTable;
        }

        private void TableButtonControl_Load(object sender, EventArgs e)
        {
            SetTableNumber();
            SetBackColor();
            SetRunningOrders();
        }

        public void RemoveSelection()
        {
            IsSelected = false;
            SetBackColor();
        }

        private void SetTableNumber()
        {
            Table_Number.Text = buttonTable.TableNumber.ToString();
        }

        private void SetBackColor()
        {
            if (IsSelected)
                BackColor = Color.Blue;
            else if (buttonTable.Status == TableStatus.Free)
                BackColor = Color.Green;
            else
                BackColor = Color.Red;
        }

        private void SetRunningOrders()
        {
            int readyOrders = OrderService.CountOrderItemsByStatus(Table, OrderItemStatus.Ready);
            int preparingOrders = OrderService.CountOrderItemsByStatus(Table, OrderItemStatus.Preparing);

            if (readyOrders > 0)
            {
                ReadyLbl.Text = $"Bring {readyOrders} orders";
                ReadyLbl.Show();
            }
            else ReadyLbl.Hide();

            if (preparingOrders > 0)
            {
                PreparingLbl.Text = $"{preparingOrders} running.";
                PreparingLbl.Show();
            }
            else PreparingLbl.Hide();
        }

        private void TableButtonControl_Click(object sender, EventArgs e)
        {
            restaurauntView.DeselectAllTables();

            IsSelected = true;
            SetBackColor();

            if (IsSelected)
            {
                restaurauntView.SetSelectedTable(buttonTable);
            }
            else
            {
                restaurauntView.SetSelectedTable(null);
            }
        }
    }
}
