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
        }

        private void TableUserControl_Click(object sender, EventArgs e)
        {

        }
    }
}
