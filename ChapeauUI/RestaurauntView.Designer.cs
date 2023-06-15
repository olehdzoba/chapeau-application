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
            flowLayoutTables = new FlowLayoutPanel();
            Freebtn = new Button();
            Occupybtn = new Button();
            Checkoutbtn = new Button();
            Statusbtn = new Button();
            TakeOrderBtn = new Button();
            SuspendLayout();
            // 
            // LogoutBtn
            // 
            LogoutBtn.Location = new Point(975, 17);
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
            NameLbl.Location = new Point(40, 14);
            NameLbl.Name = "NameLbl";
            NameLbl.Size = new Size(221, 37);
            NameLbl.TabIndex = 11;
            NameLbl.Text = "[EmployeeName]";
            // 
            // flowLayoutTables
            // 
            flowLayoutTables.Location = new Point(40, 82);
            flowLayoutTables.Margin = new Padding(3, 4, 3, 4);
            flowLayoutTables.Name = "flowLayoutTables";
            flowLayoutTables.Size = new Size(1024, 470);
            flowLayoutTables.TabIndex = 18;
            // 
            // Freebtn
            // 
            Freebtn.Location = new Point(481, 588);
            Freebtn.Margin = new Padding(3, 4, 3, 4);
            Freebtn.Name = "Freebtn";
            Freebtn.Size = new Size(140, 60);
            Freebtn.TabIndex = 19;
            Freebtn.Text = "Free";
            Freebtn.UseVisualStyleBackColor = true;
            Freebtn.Click += Freebtn_Click;
            // 
            // Occupybtn
            // 
            Occupybtn.Location = new Point(627, 588);
            Occupybtn.Margin = new Padding(3, 4, 3, 4);
            Occupybtn.Name = "Occupybtn";
            Occupybtn.Size = new Size(140, 60);
            Occupybtn.TabIndex = 20;
            Occupybtn.Text = "Occupy";
            Occupybtn.UseVisualStyleBackColor = true;
            Occupybtn.Click += Occupybtn_Click;
            // 
            // Checkoutbtn
            // 
            Checkoutbtn.Location = new Point(335, 588);
            Checkoutbtn.Margin = new Padding(3, 4, 3, 4);
            Checkoutbtn.Name = "Checkoutbtn";
            Checkoutbtn.Size = new Size(140, 60);
            Checkoutbtn.TabIndex = 21;
            Checkoutbtn.Text = "Checkout";
            Checkoutbtn.UseVisualStyleBackColor = true;
            Checkoutbtn.Click += Checkoutbtn_Click;
            // 
            // Statusbtn
            // 
            Statusbtn.Location = new Point(773, 588);
            Statusbtn.Margin = new Padding(3, 4, 3, 4);
            Statusbtn.Name = "Statusbtn";
            Statusbtn.Size = new Size(140, 60);
            Statusbtn.TabIndex = 22;
            Statusbtn.Text = "Table status";
            Statusbtn.UseVisualStyleBackColor = true;
            Statusbtn.Click += Statusbtn_Click;
            // 
            // TakeOrderBtn
            // 
            TakeOrderBtn.Location = new Point(189, 588);
            TakeOrderBtn.Margin = new Padding(3, 4, 3, 4);
            TakeOrderBtn.Name = "TakeOrderBtn";
            TakeOrderBtn.Size = new Size(140, 60);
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
            Controls.Add(NameLbl);
            Controls.Add(LogoutBtn);
            Margin = new Padding(3, 4, 3, 4);
            Name = "RestaurauntView";
            Size = new Size(1112, 691);
            VisibleChanged += RestaurauntView_VisibleChanged;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Button LogoutBtn;
        private Label NameLbl;
        private FlowLayoutPanel flowLayoutTables;
        private Button Freebtn;
        private Button Occupybtn;
        private Button Checkoutbtn;
        private Button Statusbtn;
        private Button TakeOrderBtn;
    }
}
