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
            lblKitchenMenuItem.Location = new Point(3, 6);
            lblKitchenMenuItem.Name = "lblKitchenMenuItem";
            lblKitchenMenuItem.Size = new Size(40, 15);
            lblKitchenMenuItem.TabIndex = 0;
            lblKitchenMenuItem.Text = "[Item]";
            // 
            // lblItemAmount
            // 
            lblItemAmount.Location = new Point(131, 6);
            lblItemAmount.Name = "lblItemAmount";
            lblItemAmount.Size = new Size(64, 15);
            lblItemAmount.TabIndex = 1;
            lblItemAmount.Text = "[Amount]";
            // 
            // lblMenuItemComment
            // 
            lblMenuItemComment.Location = new Point(25, 21);
            lblMenuItemComment.Name = "lblMenuItemComment";
            lblMenuItemComment.Size = new Size(67, 15);
            lblMenuItemComment.TabIndex = 2;
            lblMenuItemComment.Text = "[comment]";
            // 
            // OrderItemControl
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(lblMenuItemComment);
            Controls.Add(lblItemAmount);
            Controls.Add(lblKitchenMenuItem);
            Name = "OrderItemControl";
            Size = new Size(195, 42);
            ResumeLayout(false);
        }

        #endregion

        private Label lblKitchenMenuItem;
        private Label lblItemAmount;
        private Label lblMenuItemComment;
    }
}
