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
            this.label15 = new System.Windows.Forms.Label();
            this.label14 = new System.Windows.Forms.Label();
            this.btnSplit = new System.Windows.Forms.Button();
            this.lblRestWithCard = new System.Windows.Forms.Label();
            this.lblPRWCtext = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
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
            this.lblBling = new System.Windows.Forms.Label();
            this.btnBack = new System.Windows.Forms.Button();
            this.panel2.SuspendLayout();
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
            this.panel2.Controls.Add(this.label15);
            this.panel2.Controls.Add(this.label14);
            this.panel2.Controls.Add(this.btnSplit);
            this.panel2.Controls.Add(this.lblRestWithCard);
            this.panel2.Controls.Add(this.lblPRWCtext);
            this.panel2.Controls.Add(this.label6);
            this.panel2.Controls.Add(this.label5);
            this.panel2.Controls.Add(this.label7);
            this.panel2.Controls.Add(this.label4);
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
            this.panel2.Location = new System.Drawing.Point(0, 47);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(1121, 644);
            this.panel2.TabIndex = 0;
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.Location = new System.Drawing.Point(656, 513);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(21, 15);
            this.label15.TabIndex = 23;
            this.label15.Text = "[0]";
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.Location = new System.Drawing.Point(17, 513);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(89, 15);
            this.label14.TabIndex = 22;
            this.label14.Text = "Amount payed:";
            // 
            // btnSplit
            // 
            this.btnSplit.Font = new System.Drawing.Font("Segoe UI", 20.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.btnSplit.Location = new System.Drawing.Point(558, 547);
            this.btnSplit.Name = "btnSplit";
            this.btnSplit.Size = new System.Drawing.Size(249, 82);
            this.btnSplit.TabIndex = 21;
            this.btnSplit.Text = "Split";
            this.btnSplit.UseVisualStyleBackColor = true;
            this.btnSplit.Click += new System.EventHandler(this.btnSplit_Click);
            // 
            // lblRestWithCard
            // 
            this.lblRestWithCard.AutoSize = true;
            this.lblRestWithCard.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblRestWithCard.Location = new System.Drawing.Point(870, 255);
            this.lblRestWithCard.Name = "lblRestWithCard";
            this.lblRestWithCard.Size = new System.Drawing.Size(22, 15);
            this.lblRestWithCard.TabIndex = 20;
            this.lblRestWithCard.Text = "[0]";
            // 
            // lblPRWCtext
            // 
            this.lblPRWCtext.AutoSize = true;
            this.lblPRWCtext.Location = new System.Drawing.Point(704, 255);
            this.lblPRWCtext.Name = "lblPRWCtext";
            this.lblPRWCtext.Size = new System.Drawing.Size(103, 15);
            this.lblPRWCtext.TabIndex = 19;
            this.lblPRWCtext.Text = "Pay rest with card:";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(656, 448);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(21, 15);
            this.label6.TabIndex = 10;
            this.label6.Text = "[0]";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(17, 478);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(73, 15);
            this.label5.TabIndex = 9;
            this.label5.Text = "Alcohol VAT:";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(656, 478);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(21, 15);
            this.label7.TabIndex = 11;
            this.label7.Text = "[0]";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(17, 448);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(59, 15);
            this.label4.TabIndex = 8;
            this.label4.Text = "Food VAT:";
            // 
            // btnChangeAsTIP
            // 
            this.btnChangeAsTIP.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.btnChangeAsTIP.Location = new System.Drawing.Point(282, 547);
            this.btnChangeAsTIP.Name = "btnChangeAsTIP";
            this.btnChangeAsTIP.Size = new System.Drawing.Size(261, 82);
            this.btnChangeAsTIP.TabIndex = 18;
            this.btnChangeAsTIP.Text = "Change as TIP";
            this.btnChangeAsTIP.UseVisualStyleBackColor = true;
            this.btnChangeAsTIP.Click += new System.EventHandler(this.btnChangeAsTIP_Click_1);
            // 
            // lblChange
            // 
            this.lblChange.AutoSize = true;
            this.lblChange.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblChange.Location = new System.Drawing.Point(870, 295);
            this.lblChange.Name = "lblChange";
            this.lblChange.Size = new System.Drawing.Size(22, 15);
            this.lblChange.TabIndex = 17;
            this.lblChange.Text = "[0]";
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Location = new System.Drawing.Point(704, 295);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(96, 15);
            this.label11.TabIndex = 16;
            this.label11.Text = "Change amount:";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(705, 177);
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
            this.label8.Location = new System.Drawing.Point(704, 135);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(26, 15);
            this.label8.TabIndex = 13;
            this.label8.Text = "TIP:";
            // 
            // txtBoxCash
            // 
            this.txtBoxCash.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtBoxCash.Location = new System.Drawing.Point(790, 175);
            this.txtBoxCash.Name = "txtBoxCash";
            this.txtBoxCash.Size = new System.Drawing.Size(110, 23);
            this.txtBoxCash.TabIndex = 11;
            this.txtBoxCash.TextChanged += new System.EventHandler(this.txtBoxCash_TextChanged);
            // 
            // txtBoxTIP
            // 
            this.txtBoxTIP.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtBoxTIP.Location = new System.Drawing.Point(790, 133);
            this.txtBoxTIP.Name = "txtBoxTIP";
            this.txtBoxTIP.Size = new System.Drawing.Size(110, 23);
            this.txtBoxTIP.TabIndex = 10;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.label3.Location = new System.Drawing.Point(656, 409);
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
            this.listBill.Size = new System.Drawing.Size(671, 381);
            this.listBill.TabIndex = 0;
            this.listBill.UseCompatibleStateImageBehavior = false;
            this.listBill.View = System.Windows.Forms.View.Details;
            // 
            // clmnDish
            // 
            this.clmnDish.Text = "Dish";
            this.clmnDish.Width = 450;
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
            this.label1.Location = new System.Drawing.Point(17, 409);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(83, 15);
            this.label1.TabIndex = 3;
            this.label1.Text = "Total amount:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.label2.Location = new System.Drawing.Point(705, 10);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(128, 21);
            this.label2.TabIndex = 8;
            this.label2.Text = "Payment Method";
            // 
            // cmbPaymentMethod
            // 
            this.cmbPaymentMethod.Font = new System.Drawing.Font("Segoe UI", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.cmbPaymentMethod.FormattingEnabled = true;
            this.cmbPaymentMethod.Items.AddRange(new object[] {
            "Card",
            "Cash"});
            this.cmbPaymentMethod.Location = new System.Drawing.Point(705, 41);
            this.cmbPaymentMethod.Name = "cmbPaymentMethod";
            this.cmbPaymentMethod.Size = new System.Drawing.Size(195, 38);
            this.cmbPaymentMethod.TabIndex = 7;
            this.cmbPaymentMethod.SelectedIndexChanged += new System.EventHandler(this.cmbPaymentMethod_SelectedIndexChanged);
            // 
            // btnPay
            // 
            this.btnPay.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.btnPay.Location = new System.Drawing.Point(824, 547);
            this.btnPay.Name = "btnPay";
            this.btnPay.Size = new System.Drawing.Size(276, 82);
            this.btnPay.TabIndex = 6;
            this.btnPay.Text = "PAY";
            this.btnPay.UseVisualStyleBackColor = true;
            // 
            // btnFeedback
            // 
            this.btnFeedback.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.btnFeedback.Location = new System.Drawing.Point(6, 547);
            this.btnFeedback.Name = "btnFeedback";
            this.btnFeedback.Size = new System.Drawing.Size(261, 82);
            this.btnFeedback.TabIndex = 5;
            this.btnFeedback.Text = "Feedback";
            this.btnFeedback.UseVisualStyleBackColor = true;
            this.btnFeedback.Click += new System.EventHandler(this.btnFeedback_Click);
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
            // btnBack
            // 
            this.btnBack.Location = new System.Drawing.Point(6, 9);
            this.btnBack.Name = "btnBack";
            this.btnBack.Size = new System.Drawing.Size(86, 32);
            this.btnBack.TabIndex = 10;
            this.btnBack.Text = "Back";
            this.btnBack.UseVisualStyleBackColor = true;
            this.btnBack.Click += new System.EventHandler(this.btnBack_Click);
            // 
            // BillingView
            // 
            this.Controls.Add(this.btnBack);
            this.Controls.Add(this.lblBling);
            this.Controls.Add(this.panel2);
            this.Name = "BillingView";
            this.Size = new System.Drawing.Size(1121, 691);
            this.Load += new System.EventHandler(this.BillingView_Load);
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }





        #endregion

        private Panel panel1;
        private Panel panel2;
        private Button btnFeedback;
        private Label lblBling;
        private Button btnPay;
        private Label label1;
        private Button btnBack;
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
        private Label lblRestWithCard;
        private Label lblPRWCtext;
        private Button btnSplit;
        private Label label14;
        private Label label15;
    }
}


