namespace ChapeauUI
{
    partial class KitchenBarView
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
            pnlKitchen = new Panel();
            lblNoOrders = new Label();
            flowLayoutOrders = new FlowLayoutPanel();
            lblKitchenView = new Label();
            lblsystemDate = new Label();
            lblSystemClock = new Label();
            lblEmployeeName = new Label();
            lblEmployeeId = new Label();
            btnLogout = new Button();
            btnRunningOrders = new Button();
            btnCompletedOrders = new Button();
            pnlKitchen.SuspendLayout();
            SuspendLayout();
            // 
            // pnlKitchen
            // 
            pnlKitchen.AutoSize = true;
            pnlKitchen.Controls.Add(lblNoOrders);
            pnlKitchen.Controls.Add(flowLayoutOrders);
            pnlKitchen.Location = new Point(2, 54);
            pnlKitchen.Margin = new Padding(4, 2, 4, 2);
            pnlKitchen.Name = "pnlKitchen";
            pnlKitchen.Size = new Size(1106, 634);
            pnlKitchen.TabIndex = 0;
            // 
            // lblNoOrders
            // 
            lblNoOrders.AutoSize = true;
            lblNoOrders.Location = new Point(0, 0);
            lblNoOrders.Name = "lblNoOrders";
            lblNoOrders.Size = new Size(85, 20);
            lblNoOrders.TabIndex = 0;
            lblNoOrders.Text = "[No orders]";
            lblNoOrders.Visible = false;
            // 
            // flowLayoutOrders
            // 
            flowLayoutOrders.AutoScroll = true;
            flowLayoutOrders.Location = new Point(1, 4);
            flowLayoutOrders.Margin = new Padding(2);
            flowLayoutOrders.Name = "flowLayoutOrders";
            flowLayoutOrders.Size = new Size(1103, 624);
            flowLayoutOrders.TabIndex = 0;
            flowLayoutOrders.WrapContents = false;
            // 
            // lblKitchenView
            // 
            lblKitchenView.AutoSize = true;
            lblKitchenView.Font = new Font("Segoe UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point);
            lblKitchenView.Location = new Point(292, 5);
            lblKitchenView.Margin = new Padding(4, 0, 4, 0);
            lblKitchenView.Name = "lblKitchenView";
            lblKitchenView.Size = new Size(265, 37);
            lblKitchenView.TabIndex = 1;
            lblKitchenView.Text = "[KitchenAndBarView]";
            // 
            // lblsystemDate
            // 
            lblsystemDate.AutoSize = true;
            lblsystemDate.Location = new Point(723, 26);
            lblsystemDate.Margin = new Padding(4, 0, 4, 0);
            lblsystemDate.Name = "lblsystemDate";
            lblsystemDate.Size = new Size(98, 20);
            lblsystemDate.TabIndex = 2;
            lblsystemDate.Text = "[SystemDate]";
            // 
            // lblSystemClock
            // 
            lblSystemClock.AutoSize = true;
            lblSystemClock.Location = new Point(723, 5);
            lblSystemClock.Margin = new Padding(4, 0, 4, 0);
            lblSystemClock.Name = "lblSystemClock";
            lblSystemClock.Size = new Size(102, 20);
            lblSystemClock.TabIndex = 3;
            lblSystemClock.Text = "[SystemClock]";
            // 
            // lblEmployeeName
            // 
            lblEmployeeName.AutoSize = true;
            lblEmployeeName.Location = new Point(849, 5);
            lblEmployeeName.Margin = new Padding(4, 0, 4, 0);
            lblEmployeeName.Name = "lblEmployeeName";
            lblEmployeeName.Size = new Size(125, 20);
            lblEmployeeName.TabIndex = 4;
            lblEmployeeName.Text = "[EmployeeName]";
            // 
            // lblEmployeeId
            // 
            lblEmployeeId.AutoSize = true;
            lblEmployeeId.Location = new Point(849, 26);
            lblEmployeeId.Margin = new Padding(4, 0, 4, 0);
            lblEmployeeId.Name = "lblEmployeeId";
            lblEmployeeId.Size = new Size(98, 20);
            lblEmployeeId.TabIndex = 5;
            lblEmployeeId.Text = "[EmployeeId]";
            // 
            // btnLogout
            // 
            btnLogout.Location = new Point(1016, 8);
            btnLogout.Margin = new Padding(4);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new Size(92, 40);
            btnLogout.TabIndex = 6;
            btnLogout.Text = "Logout";
            btnLogout.UseVisualStyleBackColor = true;
            btnLogout.Click += btnLogout_Click;
            // 
            // btnRunningOrders
            // 
            btnRunningOrders.Location = new Point(4, 8);
            btnRunningOrders.Margin = new Padding(4);
            btnRunningOrders.Name = "btnRunningOrders";
            btnRunningOrders.Size = new Size(112, 31);
            btnRunningOrders.TabIndex = 7;
            btnRunningOrders.Text = "Running Orders";
            btnRunningOrders.UseVisualStyleBackColor = true;
            btnRunningOrders.Click += btnRunningOrders_Click;
            // 
            // btnCompletedOrders
            // 
            btnCompletedOrders.Location = new Point(122, 8);
            btnCompletedOrders.Margin = new Padding(4);
            btnCompletedOrders.Name = "btnCompletedOrders";
            btnCompletedOrders.Size = new Size(129, 31);
            btnCompletedOrders.TabIndex = 8;
            btnCompletedOrders.Text = "Completed Orders";
            btnCompletedOrders.UseVisualStyleBackColor = true;
            btnCompletedOrders.Click += btnCompletedOrders_Click;
            // 
            // KitchenBarView
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(btnCompletedOrders);
            Controls.Add(btnRunningOrders);
            Controls.Add(btnLogout);
            Controls.Add(lblEmployeeId);
            Controls.Add(lblEmployeeName);
            Controls.Add(lblSystemClock);
            Controls.Add(lblsystemDate);
            Controls.Add(lblKitchenView);
            Controls.Add(pnlKitchen);
            Margin = new Padding(4);
            Name = "KitchenBarView";
            Size = new Size(1121, 691);
            Load += KitchenBarView_Load;
            VisibleChanged += KitchenBarView_VisibleChanged;
            pnlKitchen.ResumeLayout(false);
            pnlKitchen.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel pnlKitchen;
        private Label lblsystemDate;
        private Label lblSystemClock;
        private Label lblEmployeeName;
        private Label lblEmployeeId;
        private Button btnLogout;
        private Button btnRunningOrders;
        private Button btnCompletedOrders;
        public Label lblKitchenView;
        private FlowLayoutPanel flowLayoutOrders;
        private Label lblNoOrders;
    }
}
