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
            this.panel1 = new System.Windows.Forms.Panel();
            this.panel2 = new System.Windows.Forms.Panel();
            this.label13 = new System.Windows.Forms.Label();
            this.lblTIP = new System.Windows.Forms.Label();
            this.btnSplitPayment = new System.Windows.Forms.Button();
            this.btnChangeAsTIP = new System.Windows.Forms.Button();
            this.lblChange = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.txtBoxCash = new System.Windows.Forms.TextBox();
            this.txtBoxTIP = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.listBill = new System.Windows.Forms.ListView();
            this.clmnDish = new System.Windows.Forms.ColumnHeader();
            this.clmnQuantity = new System.Windows.Forms.ColumnHeader();
            this.clmnPrice = new System.Windows.Forms.ColumnHeader();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.cmbPaymentMethod = new System.Windows.Forms.ComboBox();
            this.btnPay = new System.Windows.Forms.Button();
            this.btnFeedback = new System.Windows.Forms.Button();
            this.panel4 = new System.Windows.Forms.Panel();
            this.label7 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.lblBling = new System.Windows.Forms.Label();
            this.btnBack2 = new System.Windows.Forms.Button();
            this.panel2.SuspendLayout();
            this.panel4.SuspendLayout();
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
            this.panel2.Controls.Add(this.label13);
            this.panel2.Controls.Add(this.lblTIP);
            this.panel2.Controls.Add(this.btnSplitPayment);
            this.panel2.Controls.Add(this.btnChangeAsTIP);
            this.panel2.Controls.Add(this.lblChange);
            this.panel2.Controls.Add(this.label11);
            this.panel2.Controls.Add(this.label10);
            this.panel2.Controls.Add(this.label9);
            this.panel2.Controls.Add(this.label8);
            this.panel2.Controls.Add(this.txtBoxCash);
            this.panel2.Controls.Add(this.txtBoxTIP);
            this.panel2.Controls.Add(this.label3);
            this.panel2.Controls.Add(this.listBill);
            this.panel2.Controls.Add(this.label1);
            this.panel2.Controls.Add(this.label2);
            this.panel2.Controls.Add(this.cmbPaymentMethod);
            this.panel2.Controls.Add(this.btnPay);
            this.panel2.Controls.Add(this.btnFeedback);
            this.panel2.Controls.Add(this.panel4);
            this.panel2.Location = new System.Drawing.Point(0, 47);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(982, 468);
            this.panel2.TabIndex = 0;
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Font = new System.Drawing.Font("Segoe UI", 6F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point);
            this.label13.Location = new System.Drawing.Point(16, 295);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(18, 11);
            this.label13.TabIndex = 21;
            this.label13.Text = "TIP:";
            // 
            // lblTIP
            // 
            this.lblTIP.AutoSize = true;
            this.lblTIP.Font = new System.Drawing.Font("Segoe UI", 6F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point);
            this.lblTIP.Location = new System.Drawing.Point(903, 295);
            this.lblTIP.Name = "lblTIP";
            this.lblTIP.Size = new System.Drawing.Size(13, 11);
            this.lblTIP.TabIndex = 20;
            this.lblTIP.Text = "[0]";
            // 
            // btnSplitPayment
            // 
            this.btnSplitPayment.Location = new System.Drawing.Point(669, 141);
            this.btnSplitPayment.Name = "btnSplitPayment";
            this.btnSplitPayment.Size = new System.Drawing.Size(128, 46);
            this.btnSplitPayment.TabIndex = 19;
            this.btnSplitPayment.Text = "Split Payment";
            this.btnSplitPayment.UseVisualStyleBackColor = true;
            // 
            // btnChangeAsTIP
            // 
            this.btnChangeAsTIP.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.btnChangeAsTIP.Location = new System.Drawing.Point(288, 383);
            this.btnChangeAsTIP.Name = "btnChangeAsTIP";
            this.btnChangeAsTIP.Size = new System.Drawing.Size(261, 82);
            this.btnChangeAsTIP.TabIndex = 18;
            this.btnChangeAsTIP.Text = "Change as TIP";
            this.btnChangeAsTIP.UseVisualStyleBackColor = true;
            this.btnChangeAsTIP.Click += new System.EventHandler(this.btnChangeAsTIP_Click);
            // 
            // lblChange
            // 
            this.lblChange.AutoSize = true;
            this.lblChange.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblChange.Location = new System.Drawing.Point(775, 108);
            this.lblChange.Name = "lblChange";
            this.lblChange.Size = new System.Drawing.Size(22, 15);
            this.lblChange.TabIndex = 17;
            this.lblChange.Text = "[0]";
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Location = new System.Drawing.Point(669, 108);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(98, 15);
            this.label11.TabIndex = 16;
            this.label11.Text = "Change Amount:";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(840, 60);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(36, 15);
            this.label10.TabIndex = 15;
            this.label10.Text = "Cash:";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(683, 123);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(0, 15);
            this.label9.TabIndex = 14;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(840, 12);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(26, 15);
            this.label8.TabIndex = 13;
            this.label8.Text = "TIP:";
            // 
            // txtBoxCash
            // 
            this.txtBoxCash.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtBoxCash.Location = new System.Drawing.Point(889, 58);
            this.txtBoxCash.Name = "txtBoxCash";
            this.txtBoxCash.Size = new System.Drawing.Size(78, 23);
            this.txtBoxCash.TabIndex = 11;
            this.txtBoxCash.TextChanged += new System.EventHandler(this.txtBoxCash_TextChanged);
            // 
            // txtBoxTIP
            // 
            this.txtBoxTIP.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtBoxTIP.Location = new System.Drawing.Point(889, 10);
            this.txtBoxTIP.Name = "txtBoxTIP";
            this.txtBoxTIP.Size = new System.Drawing.Size(78, 23);
            this.txtBoxTIP.TabIndex = 10;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.label3.Location = new System.Drawing.Point(903, 277);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(22, 15);
            this.label3.TabIndex = 9;
            this.label3.Text = "[0]";
            // 
            // listBill
            // 
            this.listBill.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.clmnDish,
            this.clmnQuantity,
            this.clmnPrice});
            this.listBill.Location = new System.Drawing.Point(12, 10);
            this.listBill.MultiSelect = false;
            this.listBill.Name = "listBill";
            this.listBill.Size = new System.Drawing.Size(651, 264);
            this.listBill.TabIndex = 0;
            this.listBill.UseCompatibleStateImageBehavior = false;
            this.listBill.View = System.Windows.Forms.View.Details;
            // 
            // clmnDish
            // 
            this.clmnDish.Text = "Dish";
            this.clmnDish.Width = 420;
            // 
            // clmnQuantity
            // 
            this.clmnQuantity.Text = "Quantity";
            this.clmnQuantity.Width = 100;
            // 
            // clmnPrice
            // 
            this.clmnPrice.Text = "Price";
            this.clmnPrice.Width = 100;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.label1.Location = new System.Drawing.Point(12, 277);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(83, 15);
            this.label1.TabIndex = 3;
            this.label1.Text = "Total amount:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.label2.Location = new System.Drawing.Point(669, 7);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(128, 21);
            this.label2.TabIndex = 8;
            this.label2.Text = "Payment Method";
            // 
            // cmbPaymentMethod
            // 
            this.cmbPaymentMethod.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.cmbPaymentMethod.FormattingEnabled = true;
            this.cmbPaymentMethod.Items.AddRange(new object[] {
            "Card",
            "Cash"});
            this.cmbPaymentMethod.Location = new System.Drawing.Point(669, 39);
            this.cmbPaymentMethod.Name = "cmbPaymentMethod";
            this.cmbPaymentMethod.Size = new System.Drawing.Size(163, 45);
            this.cmbPaymentMethod.TabIndex = 7;
            this.cmbPaymentMethod.SelectedIndexChanged += new System.EventHandler(this.cmbPaymentMethod_SelectedIndexChanged);
            // 
            // btnPay
            // 
            this.btnPay.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.btnPay.Location = new System.Drawing.Point(632, 383);
            this.btnPay.Name = "btnPay";
            this.btnPay.Size = new System.Drawing.Size(333, 82);
            this.btnPay.TabIndex = 6;
            this.btnPay.Text = "PAY";
            this.btnPay.UseVisualStyleBackColor = true;
            this.btnPay.Click += new System.EventHandler(this.btnPay_Click);
            // 
            // btnFeedback
            // 
            this.btnFeedback.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.btnFeedback.Location = new System.Drawing.Point(10, 383);
            this.btnFeedback.Name = "btnFeedback";
            this.btnFeedback.Size = new System.Drawing.Size(261, 82);
            this.btnFeedback.TabIndex = 5;
            this.btnFeedback.Text = "Feedback";
            this.btnFeedback.UseVisualStyleBackColor = true;
            this.btnFeedback.Click += new System.EventHandler(this.btnFeedback_Click);
            // 
            // panel4
            // 
            this.panel4.Controls.Add(this.label7);
            this.panel4.Controls.Add(this.label6);
            this.panel4.Controls.Add(this.label5);
            this.panel4.Controls.Add(this.label4);
            this.panel4.Location = new System.Drawing.Point(10, 320);
            this.panel4.Name = "panel4";
            this.panel4.Size = new System.Drawing.Size(955, 57);
            this.panel4.TabIndex = 4;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(893, 35);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(21, 15);
            this.label7.TabIndex = 11;
            this.label7.Text = "[0]";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(893, 9);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(21, 15);
            this.label6.TabIndex = 10;
            this.label6.Text = "[0]";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(6, 35);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(73, 15);
            this.label5.TabIndex = 9;
            this.label5.Text = "Alcohol VAT:";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(6, 9);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(59, 15);
            this.label4.TabIndex = 8;
            this.label4.Text = "Food VAT:";
            // 
            // lblBling
            // 
            this.lblBling.AutoSize = true;
            this.lblBling.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblBling.Location = new System.Drawing.Point(452, 0);
            this.lblBling.Name = "lblBling";
            this.lblBling.Size = new System.Drawing.Size(71, 30);
            this.lblBling.TabIndex = 9;
            this.lblBling.Text = "Billing";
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
            // BillingView
            // 
            this.Controls.Add(this.btnBack2);
            this.Controls.Add(this.lblBling);
            this.Controls.Add(this.panel2);
            this.Name = "BillingView";
            this.Size = new System.Drawing.Size(983, 518);
            this.Load += new System.EventHandler(this.BillingView_Load);
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.panel4.ResumeLayout(false);
            this.panel4.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }





        #endregion

        private Panel panel1;
        private Panel panel2;
        private Button btnFeedback;
        private Panel panel4;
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
        private Button btnSplitPayment;
        private Label lblTIP;
        private Label label13;
    }
}


