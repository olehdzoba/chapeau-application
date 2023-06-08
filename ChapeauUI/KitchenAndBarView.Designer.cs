namespace ChapeauUI
{
    partial class KitchenAndBarView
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
            components = new System.ComponentModel.Container();
            pnlKitchen = new Panel();
            kitchenTableLayout = new TableLayoutPanel();
            lblKitchenView = new Label();
            lblsystemDate = new Label();
            lblSystemClock = new Label();
            lblEmployeeName = new Label();
            lblEmployeeId = new Label();
            btnLogout = new Button();
            timerClock = new System.Windows.Forms.Timer(components);
            btnRunningOrders = new Button();
            btnCompletedOrders = new Button();
            pnlKitchen.SuspendLayout();
            SuspendLayout();
            // 
            // pnlKitchen
            // 
            pnlKitchen.AutoSize = true;
            pnlKitchen.Controls.Add(kitchenTableLayout);
            pnlKitchen.Location = new Point(4, 87);
            pnlKitchen.Margin = new Padding(6, 4, 6, 4);
            pnlKitchen.Name = "pnlKitchen";
            pnlKitchen.Size = new Size(1811, 951);
            pnlKitchen.TabIndex = 0;
            // 
            // kitchenTableLayout
            // 
            kitchenTableLayout.AutoSize = true;
            kitchenTableLayout.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            kitchenTableLayout.ColumnCount = 5;
            kitchenTableLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
            kitchenTableLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
            kitchenTableLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
            kitchenTableLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
            kitchenTableLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
            kitchenTableLayout.Dock = DockStyle.Fill;
            kitchenTableLayout.Location = new Point(0, 0);
            kitchenTableLayout.Margin = new Padding(6);
            kitchenTableLayout.Name = "kitchenTableLayout";
            kitchenTableLayout.RowCount = 1;
            kitchenTableLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            kitchenTableLayout.Size = new Size(1811, 951);
            kitchenTableLayout.TabIndex = 0;
            // 
            // lblKitchenView
            // 
            lblKitchenView.AutoSize = true;
            lblKitchenView.Font = new Font("Segoe UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point);
            lblKitchenView.Location = new Point(721, 13);
            lblKitchenView.Margin = new Padding(6, 0, 6, 0);
            lblKitchenView.Name = "lblKitchenView";
            lblKitchenView.Size = new Size(412, 57);
            lblKitchenView.TabIndex = 1;
            lblKitchenView.Text = "[KitchenAndBarView]";
            // 
            // lblsystemDate
            // 
            lblsystemDate.AutoSize = true;
            lblsystemDate.Location = new Point(1242, 47);
            lblsystemDate.Margin = new Padding(6, 0, 6, 0);
            lblsystemDate.Name = "lblsystemDate";
            lblsystemDate.Size = new Size(154, 32);
            lblsystemDate.TabIndex = 2;
            lblsystemDate.Text = "[SystemDate]";
            // 
            // lblSystemClock
            // 
            lblSystemClock.AutoSize = true;
            lblSystemClock.Location = new Point(1242, 13);
            lblSystemClock.Margin = new Padding(6, 0, 6, 0);
            lblSystemClock.Name = "lblSystemClock";
            lblSystemClock.Size = new Size(162, 32);
            lblSystemClock.TabIndex = 3;
            lblSystemClock.Text = "[SystemClock]";
            // 
            // lblEmployeeName
            // 
            lblEmployeeName.AutoSize = true;
            lblEmployeeName.Location = new Point(1447, 13);
            lblEmployeeName.Margin = new Padding(6, 0, 6, 0);
            lblEmployeeName.Name = "lblEmployeeName";
            lblEmployeeName.Size = new Size(197, 32);
            lblEmployeeName.TabIndex = 4;
            lblEmployeeName.Text = "[EmployeeName]";
            // 
            // lblEmployeeId
            // 
            lblEmployeeId.AutoSize = true;
            lblEmployeeId.Location = new Point(1447, 47);
            lblEmployeeId.Margin = new Padding(6, 0, 6, 0);
            lblEmployeeId.Name = "lblEmployeeId";
            lblEmployeeId.Size = new Size(153, 32);
            lblEmployeeId.TabIndex = 5;
            lblEmployeeId.Text = "[EmployeeId]";
            // 
            // btnLogout
            // 
            btnLogout.Location = new Point(1664, 9);
            btnLogout.Margin = new Padding(6);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new Size(150, 64);
            btnLogout.TabIndex = 6;
            btnLogout.Text = "Logout";
            btnLogout.UseVisualStyleBackColor = true;
            // 
            // btnRunningOrders
            // 
            btnRunningOrders.Location = new Point(6, 13);
            btnRunningOrders.Margin = new Padding(6);
            btnRunningOrders.Name = "btnRunningOrders";
            btnRunningOrders.Size = new Size(182, 49);
            btnRunningOrders.TabIndex = 7;
            btnRunningOrders.Text = "Running Orders";
            btnRunningOrders.UseVisualStyleBackColor = true;
            btnRunningOrders.Click += btnRunningOrders_Click;
            // 
            // btnCompletedOrders
            // 
            btnCompletedOrders.Location = new Point(199, 13);
            btnCompletedOrders.Margin = new Padding(6);
            btnCompletedOrders.Name = "btnCompletedOrders";
            btnCompletedOrders.Size = new Size(210, 49);
            btnCompletedOrders.TabIndex = 8;
            btnCompletedOrders.Text = "Completed Orders";
            btnCompletedOrders.UseVisualStyleBackColor = true;
            btnCompletedOrders.Click += btnCompletedOrders_Click;
            // 
            // KitchenAndBarView
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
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
            Margin = new Padding(6);
            Name = "KitchenAndBarView";
            Size = new Size(1822, 1105);
            pnlKitchen.ResumeLayout(false);
            pnlKitchen.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel pnlKitchen;
        private TableLayoutPanel kitchenTableLayout;
        private Label lblsystemDate;
        private Label lblSystemClock;
        private Label lblEmployeeName;
        private Label lblEmployeeId;
        private Button btnLogout;
        private System.Windows.Forms.Timer timerClock;
        private Button btnRunningOrders;
        private Button btnCompletedOrders;
        public Label lblKitchenView;
    }
}
