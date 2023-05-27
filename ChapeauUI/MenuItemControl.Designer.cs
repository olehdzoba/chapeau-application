namespace ChapeauUI
{
    partial class MenuItemControl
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
            lblPrice = new Label();
            lblItemName = new Label();
            lblCount = new Label();
            btnIncreaseCount = new Button();
            btnDecreaseCount = new Button();
            flowContainer = new FlowLayoutPanel();
            lblComment = new Label();
            flowContainer.SuspendLayout();
            SuspendLayout();
            // 
            // lblPrice
            // 
            lblPrice.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblPrice.AutoSize = true;
            lblPrice.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            lblPrice.Location = new Point(317, 6);
            lblPrice.Name = "lblPrice";
            lblPrice.Size = new Size(57, 23);
            lblPrice.TabIndex = 9;
            lblPrice.Text = "[Price]";
            // 
            // lblItemName
            // 
            lblItemName.AutoSize = true;
            lblItemName.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point);
            lblItemName.Location = new Point(3, 0);
            lblItemName.MaximumSize = new Size(315, 0);
            lblItemName.Name = "lblItemName";
            lblItemName.Size = new Size(156, 25);
            lblItemName.TabIndex = 8;
            lblItemName.Text = "[Menu item name]";
            // 
            // lblCount
            // 
            lblCount.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblCount.AutoSize = true;
            lblCount.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            lblCount.Location = new Point(426, 7);
            lblCount.Name = "lblCount";
            lblCount.Size = new Size(29, 23);
            lblCount.TabIndex = 7;
            lblCount.Text = "[0]";
            lblCount.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btnIncreaseCount
            // 
            btnIncreaseCount.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnIncreaseCount.Location = new Point(454, 5);
            btnIncreaseCount.Name = "btnIncreaseCount";
            btnIncreaseCount.Size = new Size(43, 29);
            btnIncreaseCount.TabIndex = 6;
            btnIncreaseCount.Text = "+";
            btnIncreaseCount.UseVisualStyleBackColor = true;
            btnIncreaseCount.Click += btnIncreaseCount_Click;
            // 
            // btnDecreaseCount
            // 
            btnDecreaseCount.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnDecreaseCount.Location = new Point(379, 5);
            btnDecreaseCount.Name = "btnDecreaseCount";
            btnDecreaseCount.Size = new Size(42, 29);
            btnDecreaseCount.TabIndex = 5;
            btnDecreaseCount.Text = "-";
            btnDecreaseCount.UseVisualStyleBackColor = true;
            btnDecreaseCount.Click += btnDecreaseCount_Click;
            // 
            // flowContainer
            // 
            flowContainer.AutoSize = true;
            flowContainer.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            flowContainer.Controls.Add(lblItemName);
            flowContainer.Controls.Add(lblComment);
            flowContainer.FlowDirection = FlowDirection.TopDown;
            flowContainer.Location = new Point(0, 0);
            flowContainer.Name = "flowContainer";
            flowContainer.Size = new Size(162, 45);
            flowContainer.TabIndex = 10;
            // 
            // lblComment
            // 
            lblComment.AutoSize = true;
            lblComment.Location = new Point(3, 25);
            lblComment.Name = "lblComment";
            lblComment.Size = new Size(84, 20);
            lblComment.TabIndex = 9;
            lblComment.Text = "[Comment]";
            // 
            // MenuItemControl
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoSize = true;
            AutoSizeMode = AutoSizeMode.GrowAndShrink;
            Controls.Add(flowContainer);
            Controls.Add(lblPrice);
            Controls.Add(lblCount);
            Controls.Add(btnIncreaseCount);
            Controls.Add(btnDecreaseCount);
            Name = "MenuItemControl";
            Size = new Size(500, 48);
            flowContainer.ResumeLayout(false);
            flowContainer.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblPrice;
        private Label lblItemName;
        private Label lblCount;
        private Button btnIncreaseCount;
        private Button btnDecreaseCount;
        private FlowLayoutPanel flowContainer;
        private Label lblComment;
    }
}
