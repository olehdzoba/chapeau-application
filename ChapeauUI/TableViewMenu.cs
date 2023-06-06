using ChapeauModel;
using ChapeauService;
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
    public partial class TableViewMenu : UserControl
    {
        private ChapeauLayout layout;
        public TableService tableService = new TableService();
        private Table selectedTable;
        private ApplicationState global;
        public TableViewMenu(ChapeauLayout layout)
        {
            InitializeComponent();
            this.layout = layout;
            ApplicationState global = ApplicationState.GetInstance();
            this.global = global;
        }
    }
}
