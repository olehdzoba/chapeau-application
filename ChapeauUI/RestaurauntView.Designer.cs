namespace ChapeauUI
{
    partial class RestaurauntView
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

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            LogoutBtn = new Button();
            NameLbl = new Label();
            pictureBox1 = new PictureBox();
            pictureBox2 = new PictureBox();
            label1 = new Label();
            label2 = new Label();
            flowLayoutTables = new FlowLayoutPanel();
            Freebtn = new Button();
            Occupybtn = new Button();
            Checkoutbtn = new Button();
            Statusbtn = new Button();
            TakeOrderBtn = new Button();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            SuspendLayout();
            // 
            // LogoutBtn
            // 
            LogoutBtn.Location = new Point(943, 5);
            LogoutBtn.Margin = new Padding(3, 4, 3, 4);
            LogoutBtn.Name = "LogoutBtn";
            LogoutBtn.Size = new Size(89, 40);
            LogoutBtn.TabIndex = 10;
            LogoutBtn.Text = "Log out";
            LogoutBtn.UseVisualStyleBackColor = true;
            LogoutBtn.Click += LogoutBtn_Click;
            // 
            // NameLbl
            // 
            NameLbl.AutoSize = true;
            NameLbl.Font = new Font("Segoe UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point);
            NameLbl.Location = new Point(741, 5);
            NameLbl.Name = "NameLbl";
            NameLbl.Size = new Size(221, 37);
            NameLbl.TabIndex = 11;
            NameLbl.Text = "[EmployeeName]";
            // 
            // pictureBox1
            // 
            pictureBox1.BackColor = Color.Green;
            pictureBox1.Location = new Point(458, 480);
            pictureBox1.Margin = new Padding(3, 4, 3, 4);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(38, 36);
            pictureBox1.TabIndex = 12;
            pictureBox1.TabStop = false;
            // 
            // pictureBox2
            // 
            pictureBox2.BackColor = Color.Red;
            pictureBox2.Location = new Point(576, 480);
            pictureBox2.Margin = new Padding(3, 4, 3, 4);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(38, 36);
            pictureBox2.TabIndex = 13;
            pictureBox2.TabStop = false;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(463, 520);
            label1.Name = "label1";
            label1.Size = new Size(37, 20);
            label1.TabIndex = 15;
            label1.Text = "Free";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(560, 520);
            label2.Name = "label2";
            label2.Size = new Size(72, 20);
            label2.TabIndex = 16;
            label2.Text = "Occupied";
            // 
            // flowLayoutTables
            // 
            flowLayoutTables.Location = new Point(85, 128);
            flowLayoutTables.Margin = new Padding(3, 4, 3, 4);
            flowLayoutTables.Name = "flowLayoutTables";
            flowLayoutTables.Size = new Size(965, 344);
            flowLayoutTables.TabIndex = 18;
            // 
            // Freebtn
            // 
            Freebtn.Location = new Point(458, 589);
            Freebtn.Margin = new Padding(3, 4, 3, 4);
            Freebtn.Name = "Freebtn";
            Freebtn.Size = new Size(95, 60);
            Freebtn.TabIndex = 19;
            Freebtn.Text = "Free";
            Freebtn.UseVisualStyleBackColor = true;
            Freebtn.Click += Freebtn_Click;
            // 
            // Occupybtn
            // 
            Occupybtn.Location = new Point(560, 589);
            Occupybtn.Margin = new Padding(3, 4, 3, 4);
            Occupybtn.Name = "Occupybtn";
            Occupybtn.Size = new Size(95, 60);
            Occupybtn.TabIndex = 20;
            Occupybtn.Text = "Occupy";
            Occupybtn.UseVisualStyleBackColor = true;
            Occupybtn.Click += Occupybtn_Click;
            // 
            // Checkoutbtn
            // 
            Checkoutbtn.Location = new Point(357, 589);
            Checkoutbtn.Margin = new Padding(3, 4, 3, 4);
            Checkoutbtn.Name = "Checkoutbtn";
            Checkoutbtn.Size = new Size(95, 60);
            Checkoutbtn.TabIndex = 21;
            Checkoutbtn.Text = "Checkout";
            Checkoutbtn.UseVisualStyleBackColor = true;
            Checkoutbtn.Click += Checkoutbtn_Click;
            // 
            // Statusbtn
            // 
            Statusbtn.Location = new Point(662, 589);
            Statusbtn.Margin = new Padding(3, 4, 3, 4);
            Statusbtn.Name = "Statusbtn";
            Statusbtn.Size = new Size(95, 60);
            Statusbtn.TabIndex = 22;
            Statusbtn.Text = "Table status";
            Statusbtn.UseVisualStyleBackColor = true;
            Statusbtn.Click += Statusbtn_Click;
            // 
            // TakeOrderBtn
            // 
            TakeOrderBtn.Location = new Point(255, 589);
            TakeOrderBtn.Margin = new Padding(3, 4, 3, 4);
            TakeOrderBtn.Name = "TakeOrderBtn";
            TakeOrderBtn.Size = new Size(95, 60);
            TakeOrderBtn.TabIndex = 23;
            TakeOrderBtn.Text = "Take order";
            TakeOrderBtn.UseVisualStyleBackColor = true;
            TakeOrderBtn.Click += TakeOrderBtn_Click;
            // 
            // RestaurauntView
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(TakeOrderBtn);
            Controls.Add(Statusbtn);
            Controls.Add(Checkoutbtn);
            Controls.Add(Occupybtn);
            Controls.Add(Freebtn);
            Controls.Add(flowLayoutTables);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(pictureBox2);
            Controls.Add(pictureBox1);
            Controls.Add(NameLbl);
            Controls.Add(LogoutBtn);
            Margin = new Padding(3, 4, 3, 4);
            Name = "RestaurauntView";
            Size = new Size(1112, 849);
            VisibleChanged += RestaurauntView_VisibleChanged;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Button LogoutBtn;
        private Label NameLbl;
        private PictureBox pictureBox1;
        private PictureBox pictureBox2;
        private Label label1;
        private Label label2;
        private FlowLayoutPanel flowLayoutTables;
        private Button Freebtn;
        private Button Occupybtn;
        private Button Checkoutbtn;
        private Button Statusbtn;
        private Button TakeOrderBtn;
    }
}
