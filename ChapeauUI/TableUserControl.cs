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
        public bool IsSelected = false;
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
            SetDefaultColor();
        }

        private void TableUserControl_Click(object sender, EventArgs e)
        {

            //BorderStyle = BorderStyle.Fixed3D; // this is weird can be set as default in designer
            //MessageBox.Show("Button is clicked");
            IsSelected = !IsSelected;
            if (IsSelected == true)
            {
                BackColor = Color.Blue;
            }
            if (IsSelected == false)
            {
                SetDefaultColor();
            }
            restaurauntView.SetSelectedTable(table);
        }

        private void SetDefaultColor()
        {
            if (Table.Status == TableStatus.Free)
            {
                BackColor = Color.Green;
            }
            if (Table.Status == TableStatus.Occupied)
            {
                BackColor = Color.Red;
            }
        }
    }
}
