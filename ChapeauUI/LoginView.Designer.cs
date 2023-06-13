namespace ChapeauUI
{
    partial class LoginView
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
            UsernameLbl = new Label();
            ForgotLbl = new Label();
            PinLbl = new Label();
            PinBox = new TextBox();
            UsernameBox = new TextBox();
            EnterBtn = new Button();
            ContactLbl = new Label();
            SuspendLayout();
            // 
            // UsernameLbl
            // 
            UsernameLbl.AutoSize = true;
            UsernameLbl.BackColor = SystemColors.Control;
            UsernameLbl.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point);
            UsernameLbl.ForeColor = SystemColors.ActiveCaptionText;
            UsernameLbl.Location = new Point(818, 248);
            UsernameLbl.Margin = new Padding(6, 0, 6, 0);
            UsernameLbl.Name = "UsernameLbl";
            UsernameLbl.Size = new Size(191, 51);
            UsernameLbl.TabIndex = 0;
            UsernameLbl.Text = "Full Name";
            // 
            // ForgotLbl
            // 
            ForgotLbl.AutoSize = true;
            ForgotLbl.BackColor = SystemColors.Control;
            ForgotLbl.Cursor = Cursors.Hand;
            ForgotLbl.Font = new Font("Segoe UI", 12F, FontStyle.Underline, GraphicsUnit.Point);
            ForgotLbl.ForeColor = SystemColors.ActiveCaptionText;
            ForgotLbl.Location = new Point(773, 834);
            ForgotLbl.Margin = new Padding(6, 0, 6, 0);
            ForgotLbl.Name = "ForgotLbl";
            ForgotLbl.Size = new Size(282, 45);
            ForgotLbl.TabIndex = 1;
            ForgotLbl.Text = "Forgot password ?";
            ForgotLbl.Click += ForgotLbl_Click;
            // 
            // PinLbl
            // 
            PinLbl.AutoSize = true;
            PinLbl.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point);
            PinLbl.ForeColor = SystemColors.ActiveCaptionText;
            PinLbl.Location = new Point(838, 442);
            PinLbl.Margin = new Padding(6, 0, 6, 0);
            PinLbl.Name = "PinLbl";
            PinLbl.Size = new Size(156, 51);
            PinLbl.TabIndex = 2;
            PinLbl.Text = "Pincode";
            // 
            // PinBox
            // 
            PinBox.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point);
            PinBox.Location = new Point(773, 499);
            PinBox.Margin = new Padding(6);
            PinBox.Name = "PinBox";
            PinBox.PasswordChar = '*';
            PinBox.Size = new Size(292, 58);
            PinBox.TabIndex = 3;
            // 
            // UsernameBox
            // 
            UsernameBox.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point);
            UsernameBox.Location = new Point(773, 305);
            UsernameBox.Margin = new Padding(6);
            UsernameBox.Name = "UsernameBox";
            UsernameBox.Size = new Size(292, 58);
            UsernameBox.TabIndex = 4;
            // 
            // EnterBtn
            // 
            EnterBtn.BackColor = SystemColors.ActiveCaption;
            EnterBtn.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point);
            EnterBtn.Location = new Point(808, 623);
            EnterBtn.Margin = new Padding(6);
            EnterBtn.Name = "EnterBtn";
            EnterBtn.Size = new Size(212, 75);
            EnterBtn.TabIndex = 5;
            EnterBtn.Text = "Enter";
            EnterBtn.UseVisualStyleBackColor = false;
            EnterBtn.Click += EnterBtn_Click;
            // 
            // ContactLbl
            // 
            ContactLbl.AutoSize = true;
            ContactLbl.Cursor = Cursors.Hand;
            ContactLbl.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point);
            ContactLbl.ForeColor = Color.Red;
            ContactLbl.Location = new Point(715, 759);
            ContactLbl.Margin = new Padding(6, 0, 6, 0);
            ContactLbl.Name = "ContactLbl";
            ContactLbl.Size = new Size(407, 51);
            ContactLbl.TabIndex = 6;
            ContactLbl.Text = "Contact your manager!";
            ContactLbl.Visible = false;
            ContactLbl.Click += ContactLbl_Click;
            // 
            // LoginView
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Control;
            Controls.Add(ContactLbl);
            Controls.Add(EnterBtn);
            Controls.Add(UsernameBox);
            Controls.Add(PinBox);
            Controls.Add(PinLbl);
            Controls.Add(ForgotLbl);
            Controls.Add(UsernameLbl);
            Margin = new Padding(6);
            Name = "LoginView";
            Size = new Size(1983, 1434);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label UsernameLbl;
        private Label ForgotLbl;
        private Label PinLbl;
        private TextBox PinBox;
        private TextBox UsernameBox;
        private Button EnterBtn;
        private Label ContactLbl;
    }
}
