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

namespace ChapeauUI
{
    public partial class PayingTheBill : UserControl
    {
        //fixed :D
        private ChapeauLayout layout;
       
        public PayingTheBill(ChapeauLayout layout)
        {
            this.layout = layout;
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        int amount = 0; //declare

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            if (int.TryParse(textBox1.Text, out int enteredAmount))
            {
                amount = enteredAmount; // Assign the entered value to the amount variable
            }

            textBox1.Text = amount.ToString();

        }

        int tip = 0; // Declare 

        private void textBox2_TextChanged(object sender, EventArgs e)
        {
            if (int.TryParse(textBox2.Text, out int enteredTip))
            {
                tip = enteredTip; 
            }

        }

        int split = 0; // Declare
        private void textBox3_TextChanged(object sender, EventArgs e)
        {
            if (int.TryParse(textBox3.Text, out int enteredSplit))
            {
                split = enteredSplit;
            }

        }
    }
}
