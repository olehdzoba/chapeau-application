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
        public TableUserControl(Table table, RestaurauntView restaurauntView = null)
        {
            InitializeComponent();
            this.table = table;
            this.restaurauntView = restaurauntView;
            Table_Number.Text = table.TableNumber.ToString();
        }
    }
}
