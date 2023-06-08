namespace ChapeauUI
{
    partial class BillingView
    {
        /// <summary> 
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code 
        public void InitializeComponent()
        {
            panel1 = new Panel();
            panel2 = new Panel();
            btnChangeAsTIP = new Button();
            lblChange = new Label();
            label11 = new Label();
            label10 = new Label();
            label9 = new Label();
            label8 = new Label();
            txtBoxCash = new TextBox();
            txtBoxTIP = new TextBox();
            label3 = new Label();
            listBill = new ListView();
            clmnDish = new ColumnHeader();
            clmnQuantity = new ColumnHeader();
            clmnPrice = new ColumnHeader();
            label1 = new Label();
            label2 = new Label();
            cmbPaymentMethod = new ComboBox();
            btnPay = new Button();
            btnFeedback = new Button();
            label7 = new Label();
            label6 = new Label();
            label5 = new Label();
            label4 = new Label();
            lblBling = new Label();
            btnBack2 = new Button();
            label12 = new Label();
            label13 = new Label();
            button1 = new Button();
            panel2.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(200, 100);
            panel1.TabIndex = 0;
            // 
            // panel2
            // 
            panel2.Controls.Add(button1);
            panel2.Controls.Add(label13);
            panel2.Controls.Add(label12);
            panel2.Controls.Add(label6);
            panel2.Controls.Add(label5);
            panel2.Controls.Add(label7);
            panel2.Controls.Add(label4);
            panel2.Controls.Add(btnChangeAsTIP);
            panel2.Controls.Add(lblChange);
            panel2.Controls.Add(label11);
            panel2.Controls.Add(label10);
            panel2.Controls.Add(label9);
            panel2.Controls.Add(label8);
            panel2.Controls.Add(txtBoxCash);
            panel2.Controls.Add(txtBoxTIP);
            panel2.Controls.Add(label3);
            panel2.Controls.Add(listBill);
            panel2.Controls.Add(label1);
            panel2.Controls.Add(label2);
            panel2.Controls.Add(cmbPaymentMethod);
            panel2.Controls.Add(btnPay);
            panel2.Controls.Add(btnFeedback);
            panel2.Location = new Point(0, 47);
            panel2.Name = "panel2";
            panel2.Size = new Size(1121, 644);
            panel2.TabIndex = 0;
            // 
            // btnChangeAsTIP
            // 
            btnChangeAsTIP.Font = new Font("Segoe UI", 20F, FontStyle.Regular, GraphicsUnit.Point);
            btnChangeAsTIP.Location = new Point(282, 547);
            btnChangeAsTIP.Name = "btnChangeAsTIP";
            btnChangeAsTIP.Size = new Size(261, 82);
            btnChangeAsTIP.TabIndex = 18;
            btnChangeAsTIP.Text = "Change as TIP";
            btnChangeAsTIP.UseVisualStyleBackColor = true;
            btnChangeAsTIP.Click += btnChangeAsTIP_Click;
            // 
            // lblChange
            // 
            lblChange.AutoSize = true;
            lblChange.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
            lblChange.Location = new Point(870, 295);
            lblChange.Name = "lblChange";
            lblChange.Size = new Size(30, 20);
            lblChange.TabIndex = 17;
            lblChange.Text = "[0]";
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Location = new Point(704, 295);
            label11.Name = "label11";
            label11.Size = new Size(117, 20);
            label11.TabIndex = 16;
            label11.Text = "Change amount:";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(705, 177);
            label10.Name = "label10";
            label10.Size = new Size(43, 20);
            label10.TabIndex = 15;
            label10.Text = "Cash:";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(683, 123);
            label9.Name = "label9";
            label9.Size = new Size(0, 20);
            label9.TabIndex = 14;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(704, 135);
            label8.Name = "label8";
            label8.Size = new Size(32, 20);
            label8.TabIndex = 13;
            label8.Text = "TIP:";
            // 
            // txtBoxCash
            // 
            txtBoxCash.BorderStyle = BorderStyle.FixedSingle;
            txtBoxCash.Location = new Point(790, 175);
            txtBoxCash.Name = "txtBoxCash";
            txtBoxCash.Size = new Size(110, 27);
            txtBoxCash.TabIndex = 11;
            txtBoxCash.TextChanged += txtBoxCash_TextChanged;
            // 
            // txtBoxTIP
            // 
            txtBoxTIP.BorderStyle = BorderStyle.FixedSingle;
            txtBoxTIP.Location = new Point(790, 133);
            txtBoxTIP.Name = "txtBoxTIP";
            txtBoxTIP.Size = new Size(110, 27);
            txtBoxTIP.TabIndex = 10;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
            label3.Location = new Point(653, 410);
            label3.Name = "label3";
            label3.Size = new Size(30, 20);
            label3.TabIndex = 9;
            label3.Text = "[0]";
            // 
            // listBill
            // 
            listBill.Columns.AddRange(new ColumnHeader[] { clmnDish, clmnQuantity, clmnPrice });
            listBill.Location = new Point(12, 10);
            listBill.MultiSelect = false;
            listBill.Name = "listBill";
            listBill.Size = new Size(671, 381);
            listBill.TabIndex = 0;
            listBill.UseCompatibleStateImageBehavior = false;
            listBill.View = View.Details;
            // 
            // clmnDish
            // 
            clmnDish.Text = "Dish";
            clmnDish.Width = 450;
            // 
            // clmnQuantity
            // 
            clmnQuantity.Text = "Quantity";
            clmnQuantity.Width = 100;
            // 
            // clmnPrice
            // 
            clmnPrice.Text = "Price";
            clmnPrice.Width = 100;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
            label1.Location = new Point(17, 409);
            label1.Name = "label1";
            label1.Size = new Size(107, 20);
            label1.TabIndex = 3;
            label1.Text = "Total amount:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point);
            label2.Location = new Point(705, 10);
            label2.Name = "label2";
            label2.Size = new Size(162, 28);
            label2.TabIndex = 8;
            label2.Text = "Payment Method";
            // 
            // cmbPaymentMethod
            // 
            cmbPaymentMethod.Font = new Font("Segoe UI", 16.2F, FontStyle.Regular, GraphicsUnit.Point);
            cmbPaymentMethod.FormattingEnabled = true;
            cmbPaymentMethod.Items.AddRange(new object[] { "Card", "Cash" });
            cmbPaymentMethod.Location = new Point(705, 41);
            cmbPaymentMethod.Name = "cmbPaymentMethod";
            cmbPaymentMethod.Size = new Size(195, 45);
            cmbPaymentMethod.TabIndex = 7;
            cmbPaymentMethod.SelectedIndexChanged += cmbPaymentMethod_SelectedIndexChanged;
            // 
            // btnPay
            // 
            btnPay.Font = new Font("Segoe UI", 20F, FontStyle.Regular, GraphicsUnit.Point);
            btnPay.Location = new Point(775, 547);
            btnPay.Name = "btnPay";
            btnPay.Size = new Size(333, 82);
            btnPay.TabIndex = 6;
            btnPay.Text = "PAY";
            btnPay.UseVisualStyleBackColor = true;
            btnPay.Click += btnPay_Click;
            // 
            // btnFeedback
            // 
            btnFeedback.Font = new Font("Segoe UI", 20F, FontStyle.Regular, GraphicsUnit.Point);
            btnFeedback.Location = new Point(6, 547);
            btnFeedback.Name = "btnFeedback";
            btnFeedback.Size = new Size(261, 82);
            btnFeedback.TabIndex = 5;
            btnFeedback.Text = "Feedback";
            btnFeedback.UseVisualStyleBackColor = true;
            btnFeedback.Click += btnFeedback_Click;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(656, 492);
            label7.Name = "label7";
            label7.Size = new Size(27, 20);
            label7.TabIndex = 11;
            label7.Text = "[0]";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(656, 448);
            label6.Name = "label6";
            label6.Size = new Size(27, 20);
            label6.TabIndex = 10;
            label6.Text = "[0]";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(15, 492);
            label5.Name = "label5";
            label5.Size = new Size(92, 20);
            label5.TabIndex = 9;
            label5.Text = "Alcohol VAT:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(17, 448);
            label4.Name = "label4";
            label4.Size = new Size(75, 20);
            label4.TabIndex = 8;
            label4.Text = "Food VAT:";
            // 
            // lblBling
            // 
            lblBling.AutoSize = true;
            lblBling.Font = new Font("Segoe UI", 16F, FontStyle.Regular, GraphicsUnit.Point);
            lblBling.Location = new Point(452, 0);
            lblBling.Name = "lblBling";
            lblBling.Size = new Size(91, 37);
            lblBling.TabIndex = 9;
            lblBling.Text = "Billing";
            // 
            // btnBack2
            // 
            btnBack2.Location = new Point(6, 9);
            btnBack2.Name = "btnBack2";
            btnBack2.Size = new Size(86, 32);
            btnBack2.TabIndex = 10;
            btnBack2.Text = "Back";
            btnBack2.UseVisualStyleBackColor = true;
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Location = new Point(704, 255);
            label12.Name = "label12";
            label12.Size = new Size(127, 20);
            label12.TabIndex = 19;
            label12.Text = "Pay rest with card:";
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
            label13.Location = new Point(870, 255);
            label13.Name = "label13";
            label13.Size = new Size(30, 20);
            label13.TabIndex = 20;
            label13.Text = "[0]";
            // 
            // button1
            // 
            button1.Location = new Point(558, 547);
            button1.Name = "button1";
            button1.Size = new Size(211, 82);
            button1.TabIndex = 21;
            button1.Text = "Split";
            button1.UseVisualStyleBackColor = true;
            // 
            // BillingView
            // 
            Controls.Add(btnBack2);
            Controls.Add(lblBling);
            Controls.Add(panel2);
            Name = "BillingView";
            Size = new Size(1121, 691);
            Load += BillingView_Load;
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }





        #endregion

        private Panel panel1;
        private Panel panel2;
        private Button btnFeedback;
        private Label lblBling;
        private Button btnPay;
        private Label label1;
        private Button btnBack2;
        private ListView listBill;
        private ColumnHeader clmnDish;
        private ColumnHeader clmnQuantity;
        private ColumnHeader clmnPrice;
        private Label label2;
        private ComboBox cmbPaymentMethod;
        private Label label5;
        private Label label4;
        private Label label3;
        private Label label7;
        private Label label6;
        private Label label8;
        private TextBox txtBoxCash;
        private TextBox txtBoxTIP;
        private Label label9;
        private Label label10;
        private Button btnChangeAsTIP;
        private Label lblChange;
        private Label label11;
        private Label label13;
        private Label label12;
        private Button button1;
    }
}


