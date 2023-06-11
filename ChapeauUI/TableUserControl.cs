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
    public partial class TableUserControl : UserControl
    {
        private bool isSelected = false;
        public Table table;
        RestaurauntView restaurauntView;
        TableViewMenu tableViewMenu;
        private ChapeauLayout layout;
        public TableUserControl(Table table, RestaurauntView restaurauntView)
        {
            InitializeComponent();
            this.table = table;
            this.restaurauntView = restaurauntView;
            Table_Number.Text = table.TableNumber.ToString();
            SetDefaultColor();
        }

        private void TableUserControl_Click(object sender, EventArgs e)
        {
            isSelected = !isSelected;
            if (isSelected)
            {

                restaurauntView.DeselectAllTables();
                BackColor = Color.Blue;
                restaurauntView.SetSelectedTable(table);
                restaurauntView.StatusCheck();
            }
            else
            {
                SetDefaultColor();
                restaurauntView.SetSelectedTable(null);
            }
        }

        public void HighLightTable(int ordersAmount)
        {
            RunLbl.Text = $"Run {ordersAmount} orders";
            if (ordersAmount == 0)
            {
                RunLbl.Hide();
            }
            BorderStyle = BorderStyle.Fixed3D;

        }

        public void SetDefaultColor()
        {
            if (table.Status == TableStatus.Free)
            {
                BackColor = Color.Green;
            }
            if (table.Status == TableStatus.Occupied)
            {
                BackColor = Color.Red;
            }
        }
    }
}
