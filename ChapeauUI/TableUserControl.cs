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
        private bool isSelected = false;
        private Table Table;
        RestaurauntView restaurauntView;

        
        public TableUserControl(Table table, RestaurauntView restaurauntView)
        {
            InitializeComponent();
            this.Table = table;
            Table_Number.Text = table.TableNumber.ToString();
            this.restaurauntView = restaurauntView;
            SetDefaultColor();
        }

        private void TableUserControl_Click(object sender, EventArgs e)
        {

            
            isSelected = !isSelected;
            if (isSelected == true)
            {
                BackColor = Color.Blue;
                restaurauntView.SetSelectedTable(Table);
            }
            if (isSelected == false)
            {
                SetDefaultColor();
                restaurauntView.SetSelectedTable(null);
            }
            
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
