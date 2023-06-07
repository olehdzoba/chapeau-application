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
            }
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
            // iteracte over all tables
            /*
             * foreach (TableUserControl table in talbes) {
             *  table.SetDefaultColor();
             * }
             * */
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
            layout.ShowView(layout.GetTableStaus());
        }

        private void Checkoutbtn_Click(object sender, EventArgs e)
        {
            layout.ShowView(layout.GetPaymentView());
        }
    }
}
