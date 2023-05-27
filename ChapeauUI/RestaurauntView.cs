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
    public partial class RestaurauntView : UserControl
    {
        private ChapeauLayout layout;

        public RestaurauntView(ChapeauLayout layout)
        {
            this.layout = layout;
            InitializeComponent();
        }

        private void LogoutBtn_Click(object sender, EventArgs e)
        {
            layout.ShowView(layout.GetLoginView());
        }
    }
}
