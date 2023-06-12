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
    public partial class RestaurauntView : UserControl
    {
        private ApplicationState global;
        private ChapeauLayout layout;
        public TableService tableService = new TableService();
        private Table selectedTable;
        public List<TableUserControl> Tables = new List<TableUserControl>();
        private TableViewMenu menu;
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
        }

        private void RestaurauntView_Load(object sender, EventArgs e)
        {
            NameLbl.Text = global.EmployeeAccount.FullName;
            RenderTables();
        }

        private void RenderTables()
        {
            flowLayoutTables.Controls.Clear();
            List<Table> tables = tableService.GetTables();
            foreach (Table table in tables)
            {

                TableUserControl tv = new TableUserControl(table, this);
                flowLayoutTables.Controls.Add(tv);
                Tables.Add(tv);
                CheckRunning(tv);
            }
        }

        private void CheckRunning(TableUserControl tv)
        {
            List<Order> allOrders = OrderService.GetOpenOrdersForTable(tv.table);
            int runCount = 0;

            foreach (Order order in allOrders)
            {
                foreach (OrderItem item in order.OrderItems)
                {
                    if (item.Status == OrderItemStatus.Ready)
                    {
                        runCount++;

                    }

                }
            }
            tv.HighLightTable(runCount);
        }

        public void SetSelectedTable(Table table)
        {
            selectedTable = table;
            global.CurrentTable = selectedTable;

        }

        public void DeselectAllTables()
        {
            foreach (TableUserControl table in Tables)
            {
                table.SetDefaultColor();
            }

        }

        public void StatusCheck()
        {
            if (selectedTable.Status == TableStatus.Free)
            {
                Freebtn.Enabled = false;
                Occupybtn.Enabled = true;
                Freebtn.Refresh();
            }
            else if (selectedTable.Status == TableStatus.Occupied)
            {
                Occupybtn.Enabled = false;
                Freebtn.Enabled = true;
                Occupybtn.Refresh();
            }
            else
            {
                return;
            }
        }

        private void Freebtn_Click(object sender, EventArgs e)
        {
            if (selectedTable == null)
            {
                return;
            }

            tableService.ChangeTableStatus(selectedTable, TableStatus.Free);
            RenderTables();
        }

        private void Occupybtn_Click(object sender, EventArgs e)
        {
            if (selectedTable == null)
            {
                return;
            }

            tableService.ChangeTableStatus(selectedTable, TableStatus.Occupied);
            RenderTables();
        }

        private void Statusbtn_Click(object sender, EventArgs e)
        {
            if (selectedTable == null)
            {
                return;
            }
            layout.ShowView(layout.GetTableStaus());
        }

        private void Checkoutbtn_Click(object sender, EventArgs e)
        {
            if (selectedTable == null)
            {
                return;
            }

            BillingView billingView = layout.GetBillingView();
            billingView.CurrentTable = selectedTable; // Assign the selectedTable to the CurrentTable property
            billingView.LoadOrdersForTable(); // Call LoadOrdersForTable without passing the table parameter
            layout.ShowView(billingView);
        }

    }
}
