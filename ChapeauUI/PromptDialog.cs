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
    public partial class PromptDialog : Form
    {
        public DialogResult Result { get; private set; }

        public string Value { get; private set; }

        public PromptDialog(string title, string initialValue = "")
        {
            InitializeComponent();

            Value = initialValue;
            lblTitle.Text = title;
            textBoxPrompt.Text = initialValue;
        }

        private void PromptDialog_Shown(object sender, EventArgs e)
        {
            textBoxPrompt.SelectAll();
            textBoxPrompt.Focus();
        }

        private void btnConfirm_Click(object sender, EventArgs e)
        {
            Result = DialogResult.OK;
            Value = textBoxPrompt.Text;
            Close();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            Result = DialogResult.Cancel;
            Close();
        }
    }
}
