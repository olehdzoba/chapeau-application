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
            UsernameLbl.BackColor = SystemColors.ActiveCaptionText;
            UsernameLbl.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point);
            UsernameLbl.ForeColor = SystemColors.ButtonHighlight;
            UsernameLbl.Location = new Point(350, 80);
            UsernameLbl.Name = "UsernameLbl";
            UsernameLbl.Size = new Size(97, 25);
            UsernameLbl.TabIndex = 0;
            UsernameLbl.Text = "Username";
            // 
            // ForgotLbl
            // 
            ForgotLbl.AutoSize = true;
            ForgotLbl.Cursor = Cursors.Hand;
            ForgotLbl.Font = new Font("Segoe UI", 12F, FontStyle.Underline, GraphicsUnit.Point);
            ForgotLbl.ForeColor = SystemColors.ButtonHighlight;
            ForgotLbl.Location = new Point(340, 383);
            ForgotLbl.Name = "ForgotLbl";
            ForgotLbl.Size = new Size(127, 21);
            ForgotLbl.TabIndex = 1;
            ForgotLbl.Text = "Forgot password";
            ForgotLbl.Click += ForgotLbl_Click;
            // 
            // PinLbl
            // 
            PinLbl.AutoSize = true;
            PinLbl.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point);
            PinLbl.ForeColor = SystemColors.ButtonHighlight;
            PinLbl.Location = new Point(353, 181);
            PinLbl.Name = "PinLbl";
            PinLbl.Size = new Size(80, 25);
            PinLbl.TabIndex = 2;
            PinLbl.Text = "Pincode";
            // 
            // PinBox
            // 
            PinBox.Location = new Point(350, 209);
            PinBox.Name = "PinBox";
            PinBox.Size = new Size(117, 23);
            PinBox.TabIndex = 3;
            PinBox.TextChanged += PinBox_TextChanged;
            // 
            // UsernameBox
            // 
            UsernameBox.Location = new Point(350, 108);
            UsernameBox.Name = "UsernameBox";
            UsernameBox.Size = new Size(117, 23);
            UsernameBox.TabIndex = 4;
            UsernameBox.TextChanged += UsernameBox_TextChanged;
            // 
            // EnterBtn
            // 
            EnterBtn.BackColor = SystemColors.ActiveCaption;
            EnterBtn.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point);
            EnterBtn.Location = new Point(350, 287);
            EnterBtn.Name = "EnterBtn";
            EnterBtn.Size = new Size(114, 35);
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
            ContactLbl.Location = new Point(304, 347);
            ContactLbl.Name = "ContactLbl";
            ContactLbl.Size = new Size(205, 25);
            ContactLbl.TabIndex = 6;
            ContactLbl.Text = "Contact your manager!";
            ContactLbl.Click += ContactLbl_Click;
            // 
            // Login
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaptionText;
            Controls.Add(ContactLbl);
            Controls.Add(EnterBtn);
            Controls.Add(UsernameBox);
            Controls.Add(PinBox);
            Controls.Add(PinLbl);
            Controls.Add(ForgotLbl);
            Controls.Add(UsernameLbl);
            Name = "Login";
            Size = new Size(863, 586);
            Load += Login_Load;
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
