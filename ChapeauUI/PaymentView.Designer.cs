namespace ChapeauUI
{
    partial class PaymentView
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
            this.lblBiling = new System.Windows.Forms.Label();
            this.btnBack = new System.Windows.Forms.Button();
            this.btnFeedback = new System.Windows.Forms.Button();
            this.btnPay = new System.Windows.Forms.Button();
            this.cmbPaymentMethod = new System.Windows.Forms.ComboBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.listBill = new System.Windows.Forms.ListView();
            this.clmnDish = new System.Windows.Forms.ColumnHeader();
            this.clmnQuantity = new System.Windows.Forms.ColumnHeader();
            this.clmnPrice = new System.Windows.Forms.ColumnHeader();
            this.lblTotal = new System.Windows.Forms.Label();
            this.txtBoxTIP = new System.Windows.Forms.TextBox();
            this.txtBoxCash = new System.Windows.Forms.TextBox();
            this.label8 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.lblChange = new System.Windows.Forms.Label();
            this.btnChangeAsTIP = new System.Windows.Forms.Button();
            this.label4 = new System.Windows.Forms.Label();
            this.lblAlcoholVat = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.lblFoodNonVat = new System.Windows.Forms.Label();
            this.lblPRWCtext = new System.Windows.Forms.Label();
            this.lblRestWithCard = new System.Windows.Forms.Label();
            this.btnSplit = new System.Windows.Forms.Button();
            this.panel2 = new System.Windows.Forms.Panel();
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
            // lblBiling
            // 
            this.lblBiling.AutoSize = true;
            this.lblBiling.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblBiling.Location = new System.Drawing.Point(452, 0);
            this.lblBiling.Name = "lblBiling";
            this.lblBiling.Size = new System.Drawing.Size(71, 30);
            this.lblBiling.TabIndex = 9;
            this.lblBiling.Text = "Billing";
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
            // btnFeedback
            // 
            this.btnFeedback.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.btnFeedback.Location = new System.Drawing.Point(49, 484);
            this.btnFeedback.Name = "btnFeedback";
            this.btnFeedback.Size = new System.Drawing.Size(241, 82);
            this.btnFeedback.TabIndex = 5;
            this.btnFeedback.Text = "Feedback";
            this.btnFeedback.UseVisualStyleBackColor = true;
            this.btnFeedback.Click += new System.EventHandler(this.btnFeedback_Click);
            // 
            // btnPay
            // 
            this.btnPay.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.btnPay.Location = new System.Drawing.Point(772, 484);
            this.btnPay.Name = "btnPay";
            this.btnPay.Size = new System.Drawing.Size(246, 82);
            this.btnPay.TabIndex = 6;
            this.btnPay.Text = "PAY";
            this.btnPay.UseVisualStyleBackColor = true;
            this.btnPay.Click += new System.EventHandler(this.btnPay_Click);
            // 
            // cmbPaymentMethod
            // 
            this.cmbPaymentMethod.Font = new System.Drawing.Font("Segoe UI", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.cmbPaymentMethod.FormattingEnabled = true;
            this.cmbPaymentMethod.Items.AddRange(new object[] {
            "Card",
            "Cash"});
            this.cmbPaymentMethod.Location = new System.Drawing.Point(799, 90);
            this.cmbPaymentMethod.Name = "cmbPaymentMethod";
            this.cmbPaymentMethod.Size = new System.Drawing.Size(195, 38);
            this.cmbPaymentMethod.TabIndex = 7;
            this.cmbPaymentMethod.SelectedIndexChanged += new System.EventHandler(this.cmbPaymentMethod_SelectedIndexChanged);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.label2.Location = new System.Drawing.Point(798, 29);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(128, 21);
            this.label2.TabIndex = 8;
            this.label2.Text = "Payment Method";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.label1.Location = new System.Drawing.Point(23, 379);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(83, 15);
            this.label1.TabIndex = 3;
            this.label1.Text = "Total amount:";
            // 
            // listBill
            // 
            this.listBill.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.clmnDish,
            this.clmnQuantity,
            this.clmnPrice});
            this.listBill.Location = new System.Drawing.Point(23, 10);
            this.listBill.MultiSelect = false;
            this.listBill.Name = "listBill";
            this.listBill.Size = new System.Drawing.Size(749, 359);
            this.listBill.TabIndex = 0;
            this.listBill.UseCompatibleStateImageBehavior = false;
            this.listBill.View = System.Windows.Forms.View.Details;
            // 
            // clmnDish
            // 
            this.clmnDish.Text = "Dish";
            this.clmnDish.Width = 500;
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
            // lblTotal
            // 
            this.lblTotal.AutoSize = true;
            this.lblTotal.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblTotal.Location = new System.Drawing.Point(651, 379);
            this.lblTotal.Name = "lblTotal";
            this.lblTotal.Size = new System.Drawing.Size(22, 15);
            this.lblTotal.TabIndex = 9;
            this.lblTotal.Text = "[0]";
            // 
            // txtBoxTIP
            // 
            this.txtBoxTIP.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtBoxTIP.Location = new System.Drawing.Point(884, 182);
            this.txtBoxTIP.Name = "txtBoxTIP";
            this.txtBoxTIP.Size = new System.Drawing.Size(110, 23);
            this.txtBoxTIP.TabIndex = 10;
            // 
            // txtBoxCash
            // 
            this.txtBoxCash.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtBoxCash.Location = new System.Drawing.Point(884, 224);
            this.txtBoxCash.Name = "txtBoxCash";
            this.txtBoxCash.Size = new System.Drawing.Size(110, 23);
            this.txtBoxCash.TabIndex = 11;
            this.txtBoxCash.TextChanged += new System.EventHandler(this.txtBoxCash_TextChanged);
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(798, 184);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(26, 15);
            this.label8.TabIndex = 13;
            this.label8.Text = "TIP:";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(683, 123);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(0, 15);
            this.label9.TabIndex = 14;
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(799, 226);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(36, 15);
            this.label10.TabIndex = 15;
            this.label10.Text = "Cash:";
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Location = new System.Drawing.Point(798, 344);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(96, 15);
            this.label11.TabIndex = 16;
            this.label11.Text = "Change amount:";
            // 
            // lblChange
            // 
            this.lblChange.AutoSize = true;
            this.lblChange.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblChange.Location = new System.Drawing.Point(964, 344);
            this.lblChange.Name = "lblChange";
            this.lblChange.Size = new System.Drawing.Size(22, 15);
            this.lblChange.TabIndex = 17;
            this.lblChange.Text = "[0]";
            // 
            // btnChangeAsTIP
            // 
            this.btnChangeAsTIP.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.btnChangeAsTIP.Location = new System.Drawing.Point(296, 484);
            this.btnChangeAsTIP.Name = "btnChangeAsTIP";
            this.btnChangeAsTIP.Size = new System.Drawing.Size(238, 82);
            this.btnChangeAsTIP.TabIndex = 18;
            this.btnChangeAsTIP.Text = "Change as TIP";
            this.btnChangeAsTIP.UseVisualStyleBackColor = true;
            this.btnChangeAsTIP.Click += new System.EventHandler(this.btnChangeAsTIP_Click_1);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(23, 411);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(59, 15);
            this.label4.TabIndex = 8;
            this.label4.Text = "Food VAT:";
            // 
            // lblAlcoholVat
            // 
            this.lblAlcoholVat.AutoSize = true;
            this.lblAlcoholVat.Location = new System.Drawing.Point(651, 441);
            this.lblAlcoholVat.Name = "lblAlcoholVat";
            this.lblAlcoholVat.Size = new System.Drawing.Size(21, 15);
            this.lblAlcoholVat.TabIndex = 11;
            this.lblAlcoholVat.Text = "[0]";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(23, 441);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(73, 15);
            this.label5.TabIndex = 9;
            this.label5.Text = "Alcohol VAT:";
            // 
            // lblFoodNonVat
            // 
            this.lblFoodNonVat.AutoSize = true;
            this.lblFoodNonVat.Location = new System.Drawing.Point(651, 411);
            this.lblFoodNonVat.Name = "lblFoodNonVat";
            this.lblFoodNonVat.Size = new System.Drawing.Size(21, 15);
            this.lblFoodNonVat.TabIndex = 10;
            this.lblFoodNonVat.Text = "[0]";
            // 
            // lblPRWCtext
            // 
            this.lblPRWCtext.AutoSize = true;
            this.lblPRWCtext.Location = new System.Drawing.Point(798, 304);
            this.lblPRWCtext.Name = "lblPRWCtext";
            this.lblPRWCtext.Size = new System.Drawing.Size(103, 15);
            this.lblPRWCtext.TabIndex = 19;
            this.lblPRWCtext.Text = "Pay rest with card:";
            // 
            // lblRestWithCard
            // 
            this.lblRestWithCard.AutoSize = true;
            this.lblRestWithCard.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblRestWithCard.Location = new System.Drawing.Point(964, 304);
            this.lblRestWithCard.Name = "lblRestWithCard";
            this.lblRestWithCard.Size = new System.Drawing.Size(22, 15);
            this.lblRestWithCard.TabIndex = 20;
            this.lblRestWithCard.Text = "[0]";
            // 
            // btnSplit
            // 
            this.btnSplit.Font = new System.Drawing.Font("Segoe UI", 20.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.btnSplit.Location = new System.Drawing.Point(540, 484);
            this.btnSplit.Name = "btnSplit";
            this.btnSplit.Size = new System.Drawing.Size(226, 82);
            this.btnSplit.TabIndex = 21;
            this.btnSplit.Text = "Split";
            this.btnSplit.UseVisualStyleBackColor = true;
            this.btnSplit.Click += new System.EventHandler(this.btnSplit_Click);
            // 
            // panel2
            // 
            this.panel2.AutoSize = true;
            this.panel2.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.panel2.Controls.Add(this.btnSplit);
            this.panel2.Controls.Add(this.lblRestWithCard);
            this.panel2.Controls.Add(this.lblPRWCtext);
            this.panel2.Controls.Add(this.lblFoodNonVat);
            this.panel2.Controls.Add(this.label5);
            this.panel2.Controls.Add(this.lblAlcoholVat);
            this.panel2.Controls.Add(this.label4);
            this.panel2.Controls.Add(this.btnChangeAsTIP);
            this.panel2.Controls.Add(this.lblChange);
            this.panel2.Controls.Add(this.label11);
            this.panel2.Controls.Add(this.label10);
            this.panel2.Controls.Add(this.label9);
            this.panel2.Controls.Add(this.label8);
            this.panel2.Controls.Add(this.txtBoxCash);
            this.panel2.Controls.Add(this.txtBoxTIP);
            this.panel2.Controls.Add(this.lblTotal);
            this.panel2.Controls.Add(this.listBill);
            this.panel2.Controls.Add(this.label1);
            this.panel2.Controls.Add(this.label2);
            this.panel2.Controls.Add(this.cmbPaymentMethod);
            this.panel2.Controls.Add(this.btnPay);
            this.panel2.Controls.Add(this.btnFeedback);
            this.panel2.Location = new System.Drawing.Point(0, 47);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(1021, 569);
            this.panel2.TabIndex = 0;
            // 
            // PaymentView
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.AutoSize = true;
            this.Controls.Add(this.btnBack);
            this.Controls.Add(this.lblBiling);
            this.Controls.Add(this.panel2);
            this.MinimumSize = new System.Drawing.Size(1150, 700);
            this.Name = "PaymentView";
            this.Size = new System.Drawing.Size(1150, 750);
            this.Load += new System.EventHandler(this.BillingView_Load);
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }





        #endregion

        private Panel panel1;
        private Label lblBiling;
        private Button btnBack;
        private Button btnFeedback;
        private Button btnPay;
        private ComboBox cmbPaymentMethod;
        private Label label2;
        private Label label1;
        private ListView listBill;
        private ColumnHeader clmnDish;
        private ColumnHeader clmnQuantity;
        private ColumnHeader clmnPrice;
        private Label lblTotal;
        private TextBox txtBoxTIP;
        private TextBox txtBoxCash;
        private Label label8;
        private Label label9;
        private Label label10;
        private Label label11;
        private Label lblChange;
        private Button btnChangeAsTIP;
        private Label label4;
        private Label lblAlcoholVat;
        private Label label5;
        private Label lblFoodNonVat;
        private Label lblPRWCtext;
        private Label lblRestWithCard;
        private Button btnSplit;
        private Panel panel2;
    }
}


