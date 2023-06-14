using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics.Eventing.Reader;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ChapeauModel;
using ChapeauService;

namespace ChapeauUI
{
    public partial class RestaurauntView : UserControl
    {
        private ApplicationState applicationState = ApplicationState.GetInstance();
        private ChapeauLayout chapeaLayout;

        private Table selectedTable;
        private List<TableButtonControl> tableButtonControls = new List<TableButtonControl>();

        public RestaurauntView(ChapeauLayout chapeaLayout)
        {
            InitializeComponent();
            this.chapeaLayout = chapeaLayout;
        }

        public void SetSelectedTable(Table table)
        {
            selectedTable = table;
            applicationState.CurrentTable = selectedTable;
        }

        public void DeselectAllTables()
        {
            foreach (TableButtonControl tableButtonControl in tableButtonControls)
            {
                tableButtonControl.RemoveSelection();
            }
        }

        public void UpdateMenuButtons()
        {
            if (selectedTable.Status == TableStatus.Free)
            {
                Freebtn.Enabled = false;
                Occupybtn.Enabled = true;
                Checkoutbtn.Enabled = false;
                Statusbtn.Enabled = false;
                TakeOrderBtn.Enabled = false;
            }
            if (selectedTable.Status == TableStatus.Occupied)
            {
                Occupybtn.Enabled = false;
                Freebtn.Enabled = true;
                Checkoutbtn.Enabled = true;
                Statusbtn.Enabled = true;
                TakeOrderBtn.Enabled = true;
            }
        }
       
        private void DisableAllButtons()
        {
            if (selectedTable == null)
            {
                Occupybtn.Enabled = false;
                Freebtn.Enabled = false;
                Statusbtn.Enabled = false;
                Checkoutbtn.Enabled = false;
                TakeOrderBtn.Enabled = false;
            }
        }

        private void RestaurauntView_VisibleChanged(object sender, EventArgs e)
        {
            if (!Visible) return;
            SetEmployeeFullname();
            DisableAllButtons();
            RenderTables();
        }

        private void SetEmployeeFullname()
        {
            NameLbl.Text = applicationState.EmployeeAccount.FullName;
        }

        private void RenderTables()
        {
            flowLayoutTables.Controls.Clear();
            List<Table> tables = TableService.GetTables();

            foreach (Table table in tables)
            {
                TableButtonControl tableButtonControl = new TableButtonControl(this, table);
                flowLayoutTables.Controls.Add(tableButtonControl);
                tableButtonControls.Add(tableButtonControl);
                CheckReadyOrders(tableButtonControl);
            }
        }

        private void CheckReadyOrders(TableButtonControl tableButtonControl)
        {
            if (applicationState.CurrentTable == null) return;

            List<Order> openOrders = OrderService.GetOpenOrdersForTable(tableButtonControl.Table);

            int readyOrders = 0;
            int preparingOrders = 0;

            foreach (Order order in openOrders)
            {
                foreach (OrderItem item in order.OrderItems)
                {
                    if (item.Status == OrderItemStatus.Ready)
                    {
                        readyOrders++;
                    }
                    if (item.Status == OrderItemStatus.Preparing)
                    {
                        preparingOrders++;
                    }
                }
            }

            tableButtonControl.DisplayOrderStatus(readyOrders, preparingOrders);
        }

        private void Freebtn_Click(object sender, EventArgs e)
        {
            TableService.ChangeTableStatus(selectedTable, TableStatus.Free);
            RenderTables();
        }

        private void Occupybtn_Click(object sender, EventArgs e)
        {

            TableService.ChangeTableStatus(selectedTable, TableStatus.Occupied);
            RenderTables();
        }

        private void Statusbtn_Click(object sender, EventArgs e)
        {
            chapeaLayout.ShowTableStatusView();
        }

        private void Checkoutbtn_Click(object sender, EventArgs e)
        {
            chapeaLayout.ShowBillingView();
        }

        private void TakeOrderBtn_Click(object sender, EventArgs e)
        {
            chapeaLayout.ShowOrderView();
        }

        private void LogoutBtn_Click(object sender, EventArgs e)
        {
            chapeaLayout.Logout();
        }

    }
}
