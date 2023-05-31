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

namespace ChapeauUI
{
    public partial class TableUserControl : UserControl
    {
        public Table table;
        public RestaurauntView restaurauntView;

        //public TableUserControl(Table table)
        //{
        //    this.table = table;
        //}

        //constructor передаю стол и рестарант вью как объект
        private Table table;
        RestaurauntView restaurauntView;

        public Table Table
        {
            get { return table; }
        }

        public TableUserControl(Table table, RestaurauntView restaurauntView)
        {
            InitializeComponent();
            this.table = table;
            Table_Number.Text = table.TableNumber.ToString();
            this.restaurauntView = restaurauntView;

            if(Table.Status == TableStatus.Free)
            {
                BackColor = Color.Green;
            }
            if (Table.Status == TableStatus.Reserved)
            {
                BackColor = Color.Yellow;
            }
            if (Table.Status == TableStatus.Occupied)
            {
                BackColor = Color.Red;
            }
        }

        private void TableUserControl_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Button is clicked");
            restaurauntView.SetSelectedTable(table);
        }
    }
}
