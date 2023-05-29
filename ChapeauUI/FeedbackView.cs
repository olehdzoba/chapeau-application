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
    public partial class FeedbackView : UserControl
    {
        private ChapeauLayout layout;
        public FeedbackView(PaymentView paymentView)
        {
            this.layout = layout;
            InitializeComponent();
        }

        private void RedirectBack()
        {
            layout.ShowView(layout.GetRestaurauntView());
            // redirect to restaurant view
        }
        private void btnDone_Click(object sender, EventArgs e)
        {
            RedirectBack();
        }
    }
}
