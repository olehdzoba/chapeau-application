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


        public TableUserControl(RestaurauntView restaurauntView, Table table)
        {
            InitializeComponent();
            this.table = table;
            this.restaurauntView = restaurauntView;
            Table_Number.Text = table.TableNumber.ToString();
            SetBackColor();
        }

        private void TableUserControl_Click(object sender, EventArgs e)
        {
            isSelected = !isSelected;
            if (isSelected)
            {

                restaurauntView.DeselectAllTables();
                BackColor = Color.Blue;
                restaurauntView.SetSelectedTable(table);
                restaurauntView.TableStatusCheck();
            }
            else
            {
                SetBackColor();
                restaurauntView.SetSelectedTable(null);
            }
        }

        public void TableServingDisplay(int readyOrders, int preparingOrders)
        {
            if (preparingOrders == 0 && readyOrders >= 1)
            {
                RunLbl.Text = $"Bring {readyOrders} orders";
            }
            if (readyOrders == 0)
            {
                RunLbl.Hide();
            }
            BorderStyle = BorderStyle.Fixed3D;
            RunLbl.Text = $"Bring {readyOrders} orders.\n{preparingOrders} orders preparing";
        }

        public void SetBackColor()
        {
            if (table.Status == TableStatus.Free)
            {
                BackColor = Color.Green;
            }
           else
            {
                BackColor = Color.Red;
            }
        }
    }
}
