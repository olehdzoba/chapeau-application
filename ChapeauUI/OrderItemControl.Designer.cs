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
            lblKitchenMenuItem.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
            lblKitchenMenuItem.Location = new Point(6, 0);
            lblKitchenMenuItem.Margin = new Padding(6, 0, 6, 0);
            lblKitchenMenuItem.Name = "lblKitchenMenuItem";
            lblKitchenMenuItem.Size = new Size(76, 32);
            lblKitchenMenuItem.TabIndex = 0;
            lblKitchenMenuItem.Text = "[Item]";
            // 
            // lblItemAmount
            // 
            lblItemAmount.AutoSize = true;
            lblItemAmount.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
            lblItemAmount.Location = new Point(318, 3);
            lblItemAmount.Margin = new Padding(6, 0, 6, 0);
            lblItemAmount.Name = "lblItemAmount";
            lblItemAmount.Size = new Size(25, 32);
            lblItemAmount.TabIndex = 1;
            lblItemAmount.Text = "x";
            lblItemAmount.Click += lblItemAmount_Click;
            // 
            // lblMenuItemComment
            // 
            lblMenuItemComment.AutoSize = true;
            lblMenuItemComment.Font = new Font("Segoe UI", 7.125F, FontStyle.Regular, GraphicsUnit.Point);
            lblMenuItemComment.Location = new Point(30, 42);
            lblMenuItemComment.Margin = new Padding(30, 10, 6, 0);
            lblMenuItemComment.Name = "lblMenuItemComment";
            lblMenuItemComment.Size = new Size(103, 25);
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
            flowOrderItems.Location = new Point(3, 3);
            flowOrderItems.MaximumSize = new Size(325, 150);
            flowOrderItems.Name = "flowOrderItems";
            flowOrderItems.Size = new Size(139, 67);
            flowOrderItems.TabIndex = 3;
            // 
            // OrderItemControl
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoSize = true;
            Controls.Add(flowOrderItems);
            Controls.Add(lblItemAmount);
            Margin = new Padding(2, 2, 2, 8);
            MaximumSize = new Size(350, 200);
            Name = "OrderItemControl";
            Size = new Size(350, 83);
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
