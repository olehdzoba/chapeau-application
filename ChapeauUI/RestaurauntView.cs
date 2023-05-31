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
        private ChapeauLayout layout;
        public TableService tableService = new TableService();
        private Table selectedTable;
        public RestaurauntView(ChapeauLayout layout)
        {
            this.layout = layout;
            InitializeComponent();
        }

        private void LogoutBtn_Click(object sender, EventArgs e)
        {
            layout.ShowView(layout.GetLoginView());
        }

        private void RestaurauntView_Load(object sender, EventArgs e)
        {
            flowLayoutTables.Controls.Clear();
            RenderTables();
        }

        private void RenderTables()
        {
            List<Table> tables = tableService.GetTables();
            foreach (Table table in tables)
            {
                flowLayoutTables.Controls.Add(new TableUserControl(table, this));
            }
        }

        public void SetSelectedTable(Table table)
        {
            selectedTable = table;
        }

        private void Freebtn_Click(object sender, EventArgs e)
        {
            tableService.ChangeTableStatus(selectedTable, TableStatus.Free);
            flowLayoutTables.Controls.Clear();
            RenderTables();
        }

        private void Occupybtn_Click(object sender, EventArgs e)
        {
            tableService.ChangeTableStatus(selectedTable, TableStatus.Occupied);
            flowLayoutTables.Controls.Clear();
            RenderTables();
        }
    }
}
