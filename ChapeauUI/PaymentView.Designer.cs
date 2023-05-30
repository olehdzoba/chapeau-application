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
            this.panel2 = new System.Windows.Forms.Panel();
            this.label2 = new System.Windows.Forms.Label();
            this.cmbPaymentMethod = new System.Windows.Forms.ComboBox();
            this.btnCash = new System.Windows.Forms.Button();
            this.button1 = new System.Windows.Forms.Button();
            this.panel4 = new System.Windows.Forms.Panel();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.txtxBoxAlcVAT = new System.Windows.Forms.TextBox();
            this.txtBoxFoodVAT = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.textBox2 = new System.Windows.Forms.TextBox();
            this.boxTotal = new System.Windows.Forms.TextBox();
            this.panel3 = new System.Windows.Forms.Panel();
            this.listBill = new System.Windows.Forms.ListView();
            this.columnHeader1 = new System.Windows.Forms.ColumnHeader();
            this.columnHeader2 = new System.Windows.Forms.ColumnHeader();
            this.columnHeader3 = new System.Windows.Forms.ColumnHeader();
            this.lblBling = new System.Windows.Forms.Label();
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
            this.panel2.Controls.Add(this.label2);
            this.panel2.Controls.Add(this.cmbPaymentMethod);
            this.panel2.Controls.Add(this.btnCash);
            this.panel2.Controls.Add(this.button1);
            this.panel2.Controls.Add(this.panel4);
            this.panel2.Controls.Add(this.panel3);
            this.panel2.Location = new System.Drawing.Point(0, 47);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(982, 468);
            this.panel2.TabIndex = 0;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.label2.Location = new System.Drawing.Point(323, 384);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(128, 21);
            this.label2.TabIndex = 8;
            this.label2.Text = "Payment Method";
            // 
            // cmbPaymentMethod
            // 
            this.cmbPaymentMethod.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.cmbPaymentMethod.FormattingEnabled = true;
            this.cmbPaymentMethod.Location = new System.Drawing.Point(323, 408);
            this.cmbPaymentMethod.Name = "cmbPaymentMethod";
            this.cmbPaymentMethod.Size = new System.Drawing.Size(223, 45);
            this.cmbPaymentMethod.TabIndex = 7;
            // 
            // btnCash
            // 
            this.btnCash.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.btnCash.Location = new System.Drawing.Point(585, 371);
            this.btnCash.Name = "btnCash";
            this.btnCash.Size = new System.Drawing.Size(333, 82);
            this.btnCash.TabIndex = 6;
            this.btnCash.Text = "Cash";
            this.btnCash.UseVisualStyleBackColor = true;
            this.btnCash.Click += new System.EventHandler(this.btnCash_Click);
            // 
            // button1
            // 
            this.button1.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.button1.Location = new System.Drawing.Point(12, 371);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(261, 82);
            this.button1.TabIndex = 5;
            this.button1.Text = "Feedback";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // panel4
            // 
            this.panel4.Controls.Add(this.label5);
            this.panel4.Controls.Add(this.label4);
            this.panel4.Controls.Add(this.txtxBoxAlcVAT);
            this.panel4.Controls.Add(this.txtBoxFoodVAT);
            this.panel4.Controls.Add(this.label3);
            this.panel4.Controls.Add(this.label1);
            this.panel4.Controls.Add(this.textBox2);
            this.panel4.Controls.Add(this.boxTotal);
            this.panel4.Location = new System.Drawing.Point(6, 4);
            this.panel4.Name = "panel4";
            this.panel4.Size = new System.Drawing.Size(270, 351);
            this.panel4.TabIndex = 4;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(109, 317);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(68, 15);
            this.label5.TabIndex = 9;
            this.label5.Text = "alcohol VAT";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(122, 238);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(54, 15);
            this.label4.TabIndex = 8;
            this.label4.Text = "food VAT";
            // 
            // txtxBoxAlcVAT
            // 
            this.txtxBoxAlcVAT.Location = new System.Drawing.Point(20, 276);
            this.txtxBoxAlcVAT.Name = "txtxBoxAlcVAT";
            this.txtxBoxAlcVAT.Size = new System.Drawing.Size(157, 23);
            this.txtxBoxAlcVAT.TabIndex = 7;
            this.txtxBoxAlcVAT.TextChanged += new System.EventHandler(this.txtxBoxAlcVAT_TextChanged);
            // 
            // txtBoxFoodVAT
            // 
            this.txtBoxFoodVAT.Location = new System.Drawing.Point(20, 198);
            this.txtBoxFoodVAT.Name = "txtBoxFoodVAT";
            this.txtBoxFoodVAT.Size = new System.Drawing.Size(157, 23);
            this.txtBoxFoodVAT.TabIndex = 6;
            this.txtBoxFoodVAT.TextChanged += new System.EventHandler(this.txtBoxFoodVAT_TextChanged);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(147, 148);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(30, 15);
            this.label3.TabIndex = 5;
            this.label3.Text = "Split";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(100, 48);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(77, 15);
            this.label1.TabIndex = 3;
            this.label1.Text = "Total amount";
            // 
            // textBox2
            // 
            this.textBox2.Location = new System.Drawing.Point(20, 108);
            this.textBox2.Name = "textBox2";
            this.textBox2.Size = new System.Drawing.Size(157, 23);
            this.textBox2.TabIndex = 1;
            this.textBox2.TextChanged += new System.EventHandler(this.textBox2_TextChanged_1);
            // 
            // boxTotal
            // 
            this.boxTotal.Location = new System.Drawing.Point(20, 12);
            this.boxTotal.Name = "boxTotal";
            this.boxTotal.Size = new System.Drawing.Size(157, 23);
            this.boxTotal.TabIndex = 0;
            // 
            // panel3
            // 
            this.panel3.Controls.Add(this.listBill);
            this.panel3.Location = new System.Drawing.Point(282, 4);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(692, 351);
            this.panel3.TabIndex = 3;
            // 
            // listBill
            // 
            this.listBill.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.columnHeader1,
            this.columnHeader2,
            this.columnHeader3});
            this.listBill.Location = new System.Drawing.Point(4, 3);
            this.listBill.MultiSelect = false;
            this.listBill.Name = "listBill";
            this.listBill.Size = new System.Drawing.Size(682, 341);
            this.listBill.TabIndex = 0;
            this.listBill.UseCompatibleStateImageBehavior = false;
            this.listBill.View = System.Windows.Forms.View.Details;
            // 
            // columnHeader1
            // 
            this.columnHeader1.Text = "Dish";
            this.columnHeader1.Width = 450;
            // 
            // columnHeader2
            // 
            this.columnHeader2.Text = "Quantity";
            this.columnHeader2.Width = 100;
            // 
            // columnHeader3
            // 
            this.columnHeader3.Text = "Price";
            this.columnHeader3.Width = 100;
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
            this.btnBack2.Click += new System.EventHandler(this.btnBack2_Click);
            // 
            // PaymentView
            // 
            this.Controls.Add(this.btnBack2);
            this.Controls.Add(this.lblBling);
            this.Controls.Add(this.panel2);
            this.Name = "PaymentView";
            this.Size = new System.Drawing.Size(981, 518);
            this.Load += new System.EventHandler(this.PaymentView_Load);
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.panel4.ResumeLayout(false);
            this.panel4.PerformLayout();
            this.panel3.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }





        #endregion

        private Panel panel1;
        private Panel panel2;
        private TextBox boxTotal;
        private Button button1;
        private Panel panel4;
        private Panel panel3;
        private Label lblBling;
        private Button btnCash;
        private Label label1;
        private Button btnBack2;
        private Label label3;
        private TextBox textBox2;
        private ListView listBill;
        private ColumnHeader columnHeader1;
        private ColumnHeader columnHeader2;
        private ColumnHeader columnHeader3;
        private Label label2;
        private ComboBox cmbPaymentMethod;
        private Label label5;
        private Label label4;
        private TextBox txtxBoxAlcVAT;
        private TextBox txtBoxFoodVAT;
    }
}


