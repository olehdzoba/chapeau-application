namespace ChapeauUI
{
    partial class KitchenView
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
            pnlKitchen.SuspendLayout();
            SuspendLayout();
            // 
            // pnlKitchen
            // 
            pnlKitchen.AutoSize = true;
            pnlKitchen.Controls.Add(kitchenTableLayout);
            pnlKitchen.Location = new Point(2, 52);
            pnlKitchen.Margin = new Padding(3, 2, 3, 2);
            pnlKitchen.Name = "pnlKitchen";
            pnlKitchen.Size = new Size(975, 510);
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
            kitchenTableLayout.Size = new Size(975, 510);
            kitchenTableLayout.TabIndex = 0;
            // 
            // lblKitchenView
            // 
            lblKitchenView.AutoSize = true;
            lblKitchenView.Font = new Font("Segoe UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point);
            lblKitchenView.Location = new Point(429, 9);
            lblKitchenView.Name = "lblKitchenView";
            lblKitchenView.Size = new Size(132, 30);
            lblKitchenView.TabIndex = 1;
            lblKitchenView.Text = "Kitchen View";
            // 
            // lblsystemDate
            // 
            lblsystemDate.AutoSize = true;
            lblsystemDate.Location = new Point(669, 24);
            lblsystemDate.Name = "lblsystemDate";
            lblsystemDate.Size = new Size(77, 15);
            lblsystemDate.TabIndex = 2;
            lblsystemDate.Text = "[SystemDate]";
            // 
            // lblSystemClock
            // 
            lblSystemClock.AutoSize = true;
            lblSystemClock.Location = new Point(669, 9);
            lblSystemClock.Name = "lblSystemClock";
            lblSystemClock.Size = new Size(83, 15);
            lblSystemClock.TabIndex = 3;
            lblSystemClock.Text = "[SystemClock]";
            // 
            // lblEmployeeName
            // 
            lblEmployeeName.AutoSize = true;
            lblEmployeeName.Location = new Point(779, 9);
            lblEmployeeName.Name = "lblEmployeeName";
            lblEmployeeName.Size = new Size(99, 15);
            lblEmployeeName.TabIndex = 4;
            lblEmployeeName.Text = "[EmployeeName]";
            // 
            // lblEmployeeId
            // 
            lblEmployeeId.AutoSize = true;
            lblEmployeeId.Location = new Point(779, 24);
            lblEmployeeId.Name = "lblEmployeeId";
            lblEmployeeId.Size = new Size(77, 15);
            lblEmployeeId.TabIndex = 5;
            lblEmployeeId.Text = "[EmployeeId]";
            // 
            // btnLogout
            // 
            btnLogout.Location = new Point(896, 9);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new Size(81, 30);
            btnLogout.TabIndex = 6;
            btnLogout.Text = "Logout";
            btnLogout.UseVisualStyleBackColor = true;
            // 
            // KitchenView
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(btnLogout);
            Controls.Add(lblEmployeeId);
            Controls.Add(lblEmployeeName);
            Controls.Add(lblSystemClock);
            Controls.Add(lblsystemDate);
            Controls.Add(lblKitchenView);
            Controls.Add(pnlKitchen);
            Name = "KitchenView";
            Size = new Size(981, 588);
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
    }
}
