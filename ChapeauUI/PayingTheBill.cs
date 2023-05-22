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
        //no idea why this pops up here
        private void InitializeComponent()
        {
            this.panel1 = new System.Windows.Forms.Panel();
            this.panel2 = new System.Windows.Forms.Panel();
            this.button1 = new System.Windows.Forms.Button();
            this.panel4 = new System.Windows.Forms.Panel();
            this.textBox3 = new System.Windows.Forms.TextBox();
            this.textBox2 = new System.Windows.Forms.TextBox();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.panel3 = new System.Windows.Forms.Panel();
            this.lblBling = new System.Windows.Forms.Label();
            this.btnCash = new System.Windows.Forms.Button();
            this.btnCard = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.lstBilling = new System.Windows.Forms.ListBox();
            this.btnBack2 = new System.Windows.Forms.Button();
            this.panel2.SuspendLayout();
            this.panel4.SuspendLayout();
            this.panel3.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(200, 100);
            this.panel1.TabIndex = 0;
            // 
            // panel2
            // 
            this.panel2.Controls.Add(this.btnCard);
            this.panel2.Controls.Add(this.btnCash);
            this.panel2.Controls.Add(this.button1);
            this.panel2.Controls.Add(this.panel4);
            this.panel2.Controls.Add(this.panel3);
            this.panel2.Location = new System.Drawing.Point(0, 47);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(982, 468);
            this.panel2.TabIndex = 0;
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(12, 371);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(261, 82);
            this.button1.TabIndex = 5;
            this.button1.Text = "Print Bill";
            this.button1.UseVisualStyleBackColor = true;
            // 
            // panel4
            // 
            this.panel4.Controls.Add(this.label3);
            this.panel4.Controls.Add(this.label2);
            this.panel4.Controls.Add(this.label1);
            this.panel4.Controls.Add(this.textBox3);
            this.panel4.Controls.Add(this.textBox2);
            this.panel4.Controls.Add(this.textBox1);
            this.panel4.Location = new System.Drawing.Point(6, 4);
            this.panel4.Name = "panel4";
            this.panel4.Size = new System.Drawing.Size(270, 351);
            this.panel4.TabIndex = 4;
            // 
            // textBox3
            // 
            this.textBox3.Location = new System.Drawing.Point(20, 266);
            this.textBox3.Name = "textBox3";
            this.textBox3.Size = new System.Drawing.Size(157, 23);
            this.textBox3.TabIndex = 2;
            // 
            // textBox2
            // 
            this.textBox2.Location = new System.Drawing.Point(20, 133);
            this.textBox2.Name = "textBox2";
            this.textBox2.Size = new System.Drawing.Size(157, 23);
            this.textBox2.TabIndex = 1;
            // 
            // textBox1
            // 
            this.textBox1.Location = new System.Drawing.Point(20, 12);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(157, 23);
            this.textBox1.TabIndex = 0;
            // 
            // panel3
            // 
            this.panel3.Controls.Add(this.lstBilling);
            this.panel3.Location = new System.Drawing.Point(282, 4);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(692, 351);
            this.panel3.TabIndex = 3;
            // 
            // lblBling
            // 
            this.lblBling.AutoSize = true;
            this.lblBling.Font = new System.Drawing.Font("Segoe UI", 24F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblBling.Location = new System.Drawing.Point(443, 0);
            this.lblBling.Name = "lblBling";
            this.lblBling.Size = new System.Drawing.Size(107, 45);
            this.lblBling.TabIndex = 9;
            this.lblBling.Text = "Billing";
            // 
            // btnCash
            // 
            this.btnCash.Location = new System.Drawing.Point(286, 371);
            this.btnCash.Name = "btnCash";
            this.btnCash.Size = new System.Drawing.Size(333, 82);
            this.btnCash.TabIndex = 6;
            this.btnCash.Text = "Cash";
            this.btnCash.UseVisualStyleBackColor = true;
            // 
            // btnCard
            // 
            this.btnCard.Location = new System.Drawing.Point(635, 371);
            this.btnCard.Name = "btnCard";
            this.btnCard.Size = new System.Drawing.Size(323, 82);
            this.btnCard.TabIndex = 7;
            this.btnCard.Text = "Card";
            this.btnCard.UseVisualStyleBackColor = true;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(128, 51);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(49, 15);
            this.label1.TabIndex = 3;
            this.label1.Text = "amount";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(148, 180);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(23, 15);
            this.label2.TabIndex = 4;
            this.label2.Text = "TIP";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(142, 307);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(29, 15);
            this.label3.TabIndex = 5;
            this.label3.Text = "split";
            // 
            // lstBilling
            // 
            this.lstBilling.FormattingEnabled = true;
            this.lstBilling.ItemHeight = 15;
            this.lstBilling.Location = new System.Drawing.Point(7, 8);
            this.lstBilling.Name = "lstBilling";
            this.lstBilling.Size = new System.Drawing.Size(681, 334);
            this.lstBilling.TabIndex = 0;
            // 
            // btnBack2
            // 
            this.btnBack2.Location = new System.Drawing.Point(6, 9);
            this.btnBack2.Name = "btnBack2";
            this.btnBack2.Size = new System.Drawing.Size(86, 32);
            this.btnBack2.TabIndex = 10;
            this.btnBack2.Text = "Back";
            this.btnBack2.UseVisualStyleBackColor = true;
            // 
            // PayingTheBill
            // 
            this.Controls.Add(this.btnBack2);
            this.Controls.Add(this.lblBling);
            this.Controls.Add(this.panel2);
            this.Name = "PayingTheBill";
            this.Size = new System.Drawing.Size(981, 518);
            this.panel2.ResumeLayout(false);
            this.panel4.ResumeLayout(false);
            this.panel4.PerformLayout();
            this.panel3.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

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
