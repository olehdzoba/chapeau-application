namespace ChapeauUI
{
    partial class ConfirmationDialog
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

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblTitle = new Label();
            btnCancel = new Button();
            btnConfirm = new Button();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point);
            lblTitle.Location = new Point(12, 9);
            lblTitle.MaximumSize = new Size(550, 0);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(61, 28);
            lblTitle.TabIndex = 5;
            lblTitle.Text = "[Title]";
            // 
            // btnCancel
            // 
            btnCancel.Location = new Point(12, 84);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(140, 43);
            btnCancel.TabIndex = 4;
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = true;
            btnCancel.Click += btnCancel_Click;
            // 
            // btnConfirm
            // 
            btnConfirm.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnConfirm.Location = new Point(423, 84);
            btnConfirm.Name = "btnConfirm";
            btnConfirm.Size = new Size(140, 43);
            btnConfirm.TabIndex = 3;
            btnConfirm.Text = "Confirm";
            btnConfirm.UseVisualStyleBackColor = true;
            btnConfirm.Click += btnConfirm_Click;
            // 
            // ConfirmationDialog
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(574, 138);
            Controls.Add(lblTitle);
            Controls.Add(btnCancel);
            Controls.Add(btnConfirm);
            Name = "ConfirmationDialog";
            Text = "Chapeau Confirmation";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitle;
        private Button btnCancel;
        private Button btnConfirm;
    }
}