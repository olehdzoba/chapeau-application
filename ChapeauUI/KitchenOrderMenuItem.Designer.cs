namespace ChapeauUI
{
    partial class KitchenOrderMenuItem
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
            lblKitchenMenuItem.AutoSize = true;
            lblKitchenMenuItem.Location = new Point(3, 6);
            lblKitchenMenuItem.Name = "lblKitchenMenuItem";
            lblKitchenMenuItem.Size = new Size(116, 15);
            lblKitchenMenuItem.TabIndex = 0;
            lblKitchenMenuItem.Text = "[Kitchen Menu Item]";
            // 
            // lblItemAmount
            // 
            lblItemAmount.AutoSize = true;
            lblItemAmount.Location = new Point(382, 6);
            lblItemAmount.Name = "lblItemAmount";
            lblItemAmount.Size = new Size(86, 15);
            lblItemAmount.TabIndex = 1;
            lblItemAmount.Text = "[Item Amount]";
            // 
            // lblMenuItemComment
            // 
            lblMenuItemComment.AutoSize = true;
            lblMenuItemComment.Location = new Point(48, 32);
            lblMenuItemComment.Name = "lblMenuItemComment";
            lblMenuItemComment.Size = new Size(128, 15);
            lblMenuItemComment.TabIndex = 2;
            lblMenuItemComment.Text = "[Menu item comment]";
            // 
            // KitchenOrderMenuItem
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(lblMenuItemComment);
            Controls.Add(lblItemAmount);
            Controls.Add(lblKitchenMenuItem);
            Name = "KitchenOrderMenuItem";
            Size = new Size(471, 55);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblKitchenMenuItem;
        private Label lblItemAmount;
        private Label lblMenuItemComment;
    }
}
