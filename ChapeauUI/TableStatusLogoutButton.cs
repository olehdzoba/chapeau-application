using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ChapeauUI
{
    public partial class TableStatusLogoutButton : UserControl
    {
        private ChapeauLayout layout;
        public TableStatusLogoutButton(ChapeauLayout layout)
        {
            this.layout = layout;
            InitializeComponent();
        }

        private void TableStatusLogoutButton_Click(object sender, EventArgs e)
        {
            layout.ShowView(layout.GetRestaurauntView());
        }
    }
}
