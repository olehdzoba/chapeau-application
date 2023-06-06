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
        private Table Table;
        RestaurauntView restaurauntView;
        private ApplicationState global;

        public TableUserControl(Table table, RestaurauntView restaurauntView)
        {
            InitializeComponent();
            this.Table = table;
            Table_Number.Text = table.TableNumber.ToString();
            this.restaurauntView = restaurauntView;
            ApplicationState global = ApplicationState.GetInstance();
            this.global = global;
            SetDefaultColor();
        }

        private void TableUserControl_Click(object sender, EventArgs e)
        {
           
            SetDefaultColor();
            isSelected = !isSelected;
            if (isSelected == false)
            {
                SetDefaultColor();
                restaurauntView.SetSelectedTable(null);
            }
            if (isSelected == true)
            {
                BackColor = Color.Blue;
                restaurauntView.SetSelectedTable(Table);
            }

            //if(this.Table != global.CurrentTable)
            //{
            //   isSelected = false;
            //}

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
