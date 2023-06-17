namespace ChapeauUI
{
    partial class OrderItemControl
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
            lblKitchenMenuItem = new Label();
            lblItemAmount = new Label();
            lblMenuItemComment = new Label();
            flowOrderItems = new FlowLayoutPanel();
            flowOrderItems.SuspendLayout();
            SuspendLayout();
            // 
            // lblKitchenMenuItem
            // 
            lblKitchenMenuItem.AutoSize = true;
            lblKitchenMenuItem.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point);
            lblKitchenMenuItem.Location = new Point(4, 0);
            lblKitchenMenuItem.Margin = new Padding(4, 0, 4, 0);
            lblKitchenMenuItem.Name = "lblKitchenMenuItem";
            lblKitchenMenuItem.Size = new Size(58, 25);
            lblKitchenMenuItem.TabIndex = 0;
            lblKitchenMenuItem.Text = "[Item]";
            // 
            // lblItemAmount
            // 
            lblItemAmount.AutoSize = true;
            lblItemAmount.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
            lblItemAmount.Location = new Point(184, 2);
            lblItemAmount.Margin = new Padding(4, 0, 4, 0);
            lblItemAmount.Name = "lblItemAmount";
            lblItemAmount.Size = new Size(16, 20);
            lblItemAmount.TabIndex = 1;
            lblItemAmount.Text = "x";
            // 
            // lblMenuItemComment
            // 
            lblMenuItemComment.AutoSize = true;
            lblMenuItemComment.Location = new Point(18, 31);
            lblMenuItemComment.Margin = new Padding(18, 6, 4, 0);
            lblMenuItemComment.Name = "lblMenuItemComment";
            lblMenuItemComment.Size = new Size(82, 20);
            lblMenuItemComment.TabIndex = 2;
            lblMenuItemComment.Text = "[comment]";
            // 
            // flowOrderItems
            // 
            flowOrderItems.AutoSize = true;
            flowOrderItems.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            flowOrderItems.Controls.Add(lblKitchenMenuItem);
            flowOrderItems.Controls.Add(lblMenuItemComment);
            flowOrderItems.FlowDirection = FlowDirection.TopDown;
            flowOrderItems.Location = new Point(2, 2);
            flowOrderItems.Margin = new Padding(2, 2, 2, 2);
            flowOrderItems.MaximumSize = new Size(185, 94);
            flowOrderItems.Name = "flowOrderItems";
            flowOrderItems.Size = new Size(104, 51);
            flowOrderItems.TabIndex = 3;
            // 
            // OrderItemControl
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoSize = true;
            Controls.Add(flowOrderItems);
            Controls.Add(lblItemAmount);
            Margin = new Padding(1, 1, 1, 5);
            MaximumSize = new Size(209, 125);
            Name = "OrderItemControl";
            Size = new Size(209, 55);
            flowOrderItems.ResumeLayout(false);
            flowOrderItems.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblKitchenMenuItem;
        private Label lblItemAmount;
        private Label lblMenuItemComment;
        private FlowLayoutPanel flowOrderItems;
    }
}
