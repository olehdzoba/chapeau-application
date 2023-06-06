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
            SuspendLayout();
            // 
            // lblKitchenMenuItem
            // 
            lblKitchenMenuItem.AutoEllipsis = true;
            lblKitchenMenuItem.Font = new Font("Segoe UI", 8.25F, FontStyle.Regular, GraphicsUnit.Point);
            lblKitchenMenuItem.Location = new Point(3, 6);
            lblKitchenMenuItem.Name = "lblKitchenMenuItem";
            lblKitchenMenuItem.Size = new Size(144, 39);
            lblKitchenMenuItem.TabIndex = 0;
            lblKitchenMenuItem.Text = "[Item]";
            // 
            // lblItemAmount
            // 
            lblItemAmount.AutoSize = true;
            lblItemAmount.Font = new Font("Segoe UI", 8.25F, FontStyle.Regular, GraphicsUnit.Point);
            lblItemAmount.Location = new Point(153, 6);
            lblItemAmount.Name = "lblItemAmount";
            lblItemAmount.Size = new Size(12, 13);
            lblItemAmount.TabIndex = 1;
            lblItemAmount.Text = "x";
            // 
            // lblMenuItemComment
            // 
            lblMenuItemComment.AutoEllipsis = true;
            lblMenuItemComment.AutoSize = true;
            lblMenuItemComment.Font = new Font("Segoe UI", 6.75F, FontStyle.Regular, GraphicsUnit.Point);
            lblMenuItemComment.Location = new Point(37, 45);
            lblMenuItemComment.Name = "lblMenuItemComment";
            lblMenuItemComment.Size = new Size(49, 12);
            lblMenuItemComment.TabIndex = 2;
            lblMenuItemComment.Text = "[comment]";
            // 
            // OrderItemControl
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoSize = true;
            Controls.Add(lblMenuItemComment);
            Controls.Add(lblItemAmount);
            Controls.Add(lblKitchenMenuItem);
            Margin = new Padding(1);
            Name = "OrderItemControl";
            Size = new Size(171, 57);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblKitchenMenuItem;
        private Label lblItemAmount;
        private Label lblMenuItemComment;
    }
}
