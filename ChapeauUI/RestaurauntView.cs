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
        private ApplicationState global;
        private ChapeauLayout layout;
        private Table selectedTable;
        private List<TableUserControl> tableControls = new List<TableUserControl>();

        public RestaurauntView(ChapeauLayout layout)
        {
            this.layout = layout;
            ApplicationState global = ApplicationState.GetInstance();
            this.global = global;
            InitializeComponent();
        }

        private void LogoutBtn_Click(object sender, EventArgs e)
        {
            layout.ShowView(layout.GetLoginView());
            global.CurrentTable = null;
            global.EmployeeAccount = null;
        }

        private void DisableAllButtons()
        {
            if(selectedTable == null)
            {
                Occupybtn.Enabled = false;
                Freebtn.Enabled = false;
                Statusbtn.Enabled = false;
                Checkoutbtn.Enabled = false;
                TakeOrderBtn.Enabled = false;
            }
        }

        private void RestaurauntView_Load(object sender, EventArgs e)
        {
            NameLbl.Text = global.EmployeeAccount.FullName;
            RenderTables();
            DisableAllButtons();
        }

        private void RenderTables()
        {
            flowLayoutTables.Controls.Clear();
            List<Table> tables = TableService.GetTables();
            foreach (Table table in tables)
            {

                TableUserControl tableUserControl = new TableUserControl(this, table);
                flowLayoutTables.Controls.Add(tableUserControl);
                tableControls.Add(tableUserControl);
                CheckReadyOrders(tableUserControl);
            }
        }

        private void CheckReadyOrders(TableUserControl tableUserControl)
        {
            List<Order> allOrders = OrderService.GetOpenOrdersForTable(tableUserControl.table);
            int readyOrders = 0;
            int preparingOrders = 0;

            foreach (Order order in allOrders)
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
            tableUserControl.TableServingDisplay(readyOrders, preparingOrders);
        }

        public void SetSelectedTable(Table table)
        {
            selectedTable = table;
            global.CurrentTable = selectedTable;
        }

        public void DeselectAllTables()
        {
            foreach (TableUserControl table in tableControls)
            {
                table.SetBackColor();
            }

        }

        public void TableStatusCheck()
        {
            if (selectedTable.Status == TableStatus.Free)
            {
                Freebtn.Enabled = false;
                Occupybtn.Enabled = true;
                Checkoutbtn.Enabled = false;
                Statusbtn.Enabled = false;
                TakeOrderBtn.Enabled = false;
                Freebtn.Refresh();
            }
            if (selectedTable.Status == TableStatus.Occupied)
            {
                Occupybtn.Enabled = false;
                Freebtn.Enabled = true;
                Checkoutbtn.Enabled = true;
                Statusbtn.Enabled = true;
                TakeOrderBtn.Enabled = true;
                Occupybtn.Refresh();
            }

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
            
            layout.ShowView(layout.GetTableStaus());
        }

        private void Checkoutbtn_Click(object sender, EventArgs e)
        {
            layout.ShowView(layout.GetBillingView());
        }

        private void TakeOrderBtn_Click(object sender, EventArgs e)
        {
            layout.ShowView(layout.GetOrderView());
        }
    }
}
