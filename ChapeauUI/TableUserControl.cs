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

            if (Table.Status == TableStatus.Free)
            {
                BackColor = Color.Green;
            }
            if (Table.Status == TableStatus.Occupied)
            {
                BackColor = Color.Red;
            }
        }

        private void TableUserControl_Click(object sender, EventArgs e)
        {
            
            BorderStyle = BorderStyle.Fixed3D; // this is weird can be set as default in designer
            MessageBox.Show("Button is clicked");
            //bool IsSelected = !IsSelected;
            // if isSelecte = true -> color blue (highlight)
            // if isSelected = false -> color default (free -> green, occupied -> red)


            // change to set selection status (of table)
            restaurauntView.SetSelectedTable(table);
        }
    }
}
