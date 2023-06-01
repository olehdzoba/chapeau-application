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
            panel4 = new Panel();
            label7 = new Label();
            label6 = new Label();
            label5 = new Label();
            label4 = new Label();
            lblBling = new Label();
            btnBack2 = new Button();
            panel2.SuspendLayout();
            panel4.SuspendLayout();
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
            panel2.Controls.Add(label3);
            panel2.Controls.Add(listBill);
            panel2.Controls.Add(label1);
            panel2.Controls.Add(label2);
            panel2.Controls.Add(cmbPaymentMethod);
            panel2.Controls.Add(btnPay);
            panel2.Controls.Add(btnFeedback);
            panel2.Controls.Add(panel4);
            panel2.Location = new Point(0, 47);
            panel2.Name = "panel2";
            panel2.Size = new Size(982, 468);
            panel2.TabIndex = 0;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
            label3.Location = new Point(929, 282);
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
            listBill.Size = new Size(959, 264);
            listBill.TabIndex = 0;
            listBill.UseCompatibleStateImageBehavior = false;
            listBill.View = View.Details;
            // 
            // clmnDish
            // 
            clmnDish.Text = "Dish";
            clmnDish.Width = 750;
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
            label1.Location = new Point(15, 282);
            label1.Name = "label1";
            label1.Size = new Size(107, 20);
            label1.TabIndex = 3;
            label1.Text = "Total amount:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point);
            label2.Location = new Point(323, 384);
            label2.Name = "label2";
            label2.Size = new Size(162, 28);
            label2.TabIndex = 8;
            label2.Text = "Payment Method";
            // 
            // cmbPaymentMethod
            // 
            cmbPaymentMethod.Font = new Font("Segoe UI", 20F, FontStyle.Regular, GraphicsUnit.Point);
            cmbPaymentMethod.FormattingEnabled = true;
            cmbPaymentMethod.Items.AddRange(new object[] { "Card", "Cash" });
            cmbPaymentMethod.Location = new Point(323, 408);
            cmbPaymentMethod.Name = "cmbPaymentMethod";
            cmbPaymentMethod.Size = new Size(223, 53);
            cmbPaymentMethod.TabIndex = 7;
            // 
            // btnPay
            // 
            btnPay.Font = new Font("Segoe UI", 20F, FontStyle.Regular, GraphicsUnit.Point);
            btnPay.Location = new Point(634, 371);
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
            btnFeedback.Location = new Point(12, 371);
            btnFeedback.Name = "btnFeedback";
            btnFeedback.Size = new Size(261, 82);
            btnFeedback.TabIndex = 5;
            btnFeedback.Text = "Feedback";
            btnFeedback.UseVisualStyleBackColor = true;
            // 
            // panel4
            // 
            panel4.Controls.Add(label7);
            panel4.Controls.Add(label6);
            panel4.Controls.Add(label5);
            panel4.Controls.Add(label4);
            panel4.Location = new Point(12, 308);
            panel4.Name = "panel4";
            panel4.Size = new Size(955, 57);
            panel4.TabIndex = 4;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(917, 35);
            label7.Name = "label7";
            label7.Size = new Size(27, 20);
            label7.TabIndex = 11;
            label7.Text = "[0]";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(917, 9);
            label6.Name = "label6";
            label6.Size = new Size(27, 20);
            label6.TabIndex = 10;
            label6.Text = "[0]";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(6, 35);
            label5.Name = "label5";
            label5.Size = new Size(92, 20);
            label5.TabIndex = 9;
            label5.Text = "Alcohol VAT:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(6, 9);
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
            btnBack2.Click += btnBack2_Click;
            // 
            // BillingView
            // 
            Controls.Add(btnBack2);
            Controls.Add(lblBling);
            Controls.Add(panel2);
            Name = "BillingView";
            Size = new Size(983, 518);
            Load += BillingView_Load;
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            panel4.ResumeLayout(false);
            panel4.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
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
    }
}


