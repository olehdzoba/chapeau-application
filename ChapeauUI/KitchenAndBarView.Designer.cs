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
            btnRight = new Button();
            btnLeft = new Button();
            lblPageNumber = new Label();
            pnlKitchen.SuspendLayout();
            SuspendLayout();
            // 
            // pnlKitchen
            // 
            pnlKitchen.AutoSize = true;
            pnlKitchen.Controls.Add(kitchenTableLayout);
            pnlKitchen.Location = new Point(2, 41);
            pnlKitchen.Margin = new Padding(3, 2, 3, 2);
            pnlKitchen.Name = "pnlKitchen";
            pnlKitchen.Size = new Size(975, 446);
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
            kitchenTableLayout.Name = "kitchenTableLayout";
            kitchenTableLayout.RowCount = 1;
            kitchenTableLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            kitchenTableLayout.Size = new Size(975, 446);
            kitchenTableLayout.TabIndex = 0;
            // 
            // lblKitchenView
            // 
            lblKitchenView.AutoSize = true;
            lblKitchenView.Font = new Font("Segoe UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point);
            lblKitchenView.Location = new Point(388, 6);
            lblKitchenView.Name = "lblKitchenView";
            lblKitchenView.Size = new Size(206, 30);
            lblKitchenView.TabIndex = 1;
            lblKitchenView.Text = "[KitchenAndBarView]";
            // 
            // lblsystemDate
            // 
            lblsystemDate.AutoSize = true;
            lblsystemDate.Location = new Point(669, 22);
            lblsystemDate.Name = "lblsystemDate";
            lblsystemDate.Size = new Size(77, 15);
            lblsystemDate.TabIndex = 2;
            lblsystemDate.Text = "[SystemDate]";
            // 
            // lblSystemClock
            // 
            lblSystemClock.AutoSize = true;
            lblSystemClock.Location = new Point(669, 6);
            lblSystemClock.Name = "lblSystemClock";
            lblSystemClock.Size = new Size(83, 15);
            lblSystemClock.TabIndex = 3;
            lblSystemClock.Text = "[SystemClock]";
            // 
            // lblEmployeeName
            // 
            lblEmployeeName.AutoSize = true;
            lblEmployeeName.Location = new Point(779, 6);
            lblEmployeeName.Name = "lblEmployeeName";
            lblEmployeeName.Size = new Size(99, 15);
            lblEmployeeName.TabIndex = 4;
            lblEmployeeName.Text = "[EmployeeName]";
            // 
            // lblEmployeeId
            // 
            lblEmployeeId.AutoSize = true;
            lblEmployeeId.Location = new Point(779, 22);
            lblEmployeeId.Name = "lblEmployeeId";
            lblEmployeeId.Size = new Size(77, 15);
            lblEmployeeId.TabIndex = 5;
            lblEmployeeId.Text = "[EmployeeId]";
            // 
            // btnLogout
            // 
            btnLogout.Location = new Point(896, 4);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new Size(81, 30);
            btnLogout.TabIndex = 6;
            btnLogout.Text = "Logout";
            btnLogout.UseVisualStyleBackColor = true;
            // 
            // btnRunningOrders
            // 
            btnRunningOrders.Location = new Point(3, 6);
            btnRunningOrders.Name = "btnRunningOrders";
            btnRunningOrders.Size = new Size(98, 23);
            btnRunningOrders.TabIndex = 7;
            btnRunningOrders.Text = "Running Orders";
            btnRunningOrders.UseVisualStyleBackColor = true;
            // 
            // btnCompletedOrders
            // 
            btnCompletedOrders.Location = new Point(107, 6);
            btnCompletedOrders.Name = "btnCompletedOrders";
            btnCompletedOrders.Size = new Size(113, 23);
            btnCompletedOrders.TabIndex = 8;
            btnCompletedOrders.Text = "Completed Orders";
            btnCompletedOrders.UseVisualStyleBackColor = true;
            // 
            // btnRight
            // 
            btnRight.Location = new Point(508, 491);
            btnRight.Name = "btnRight";
            btnRight.Size = new Size(36, 23);
            btnRight.TabIndex = 10;
            btnRight.Text = ">";
            btnRight.UseVisualStyleBackColor = true;
            // 
            // btnLeft
            // 
            btnLeft.Location = new Point(441, 491);
            btnLeft.Name = "btnLeft";
            btnLeft.Size = new Size(36, 23);
            btnLeft.TabIndex = 11;
            btnLeft.Text = "<";
            btnLeft.UseVisualStyleBackColor = true;
            // 
            // lblPageNumber
            // 
            lblPageNumber.AutoSize = true;
            lblPageNumber.BackColor = Color.White;
            lblPageNumber.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point);
            lblPageNumber.Location = new Point(483, 491);
            lblPageNumber.Name = "lblPageNumber";
            lblPageNumber.Size = new Size(19, 21);
            lblPageNumber.TabIndex = 12;
            lblPageNumber.Text = "1";
            lblPageNumber.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // KitchenAndBarView
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(lblPageNumber);
            Controls.Add(btnLeft);
            Controls.Add(btnRight);
            Controls.Add(btnCompletedOrders);
            Controls.Add(btnRunningOrders);
            Controls.Add(btnLogout);
            Controls.Add(lblEmployeeId);
            Controls.Add(lblEmployeeName);
            Controls.Add(lblSystemClock);
            Controls.Add(lblsystemDate);
            Controls.Add(lblKitchenView);
            Controls.Add(pnlKitchen);
            Name = "KitchenAndBarView";
            Size = new Size(981, 518);
            pnlKitchen.ResumeLayout(false);
            pnlKitchen.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel pnlKitchen;
        private TableLayoutPanel kitchenTableLayout;
        private Label lblKitchenView;
        private Label lblsystemDate;
        private Label lblSystemClock;
        private Label lblEmployeeName;
        private Label lblEmployeeId;
        private Button btnLogout;
        private System.Windows.Forms.Timer timerClock;
        private Button btnRunningOrders;
        private Button btnCompletedOrders;
        private Button btnRight;
        private Button btnLeft;
        private Label lblPageNumber;
    }
}
