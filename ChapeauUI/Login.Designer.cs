namespace ChapeauUI
{
    partial class Login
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
            label2 = new Label();
            PinLbl = new Label();
            textBox1 = new TextBox();
            textBox2 = new TextBox();
            button1 = new Button();
            SuspendLayout();
            // 
            // UsernameLbl
            // 
            UsernameLbl.AutoSize = true;
            UsernameLbl.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point);
            UsernameLbl.Location = new Point(350, 80);
            UsernameLbl.Name = "UsernameLbl";
            UsernameLbl.Size = new Size(97, 25);
            UsernameLbl.TabIndex = 0;
            UsernameLbl.Text = "Username";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Cursor = Cursors.Hand;
            label2.Font = new Font("Segoe UI", 12F, FontStyle.Underline, GraphicsUnit.Point);
            label2.Location = new Point(340, 349);
            label2.Name = "label2";
            label2.Size = new Size(127, 21);
            label2.TabIndex = 1;
            label2.Text = "Forgot password";
            // 
            // PinLbl
            // 
            PinLbl.AutoSize = true;
            PinLbl.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point);
            PinLbl.Location = new Point(353, 181);
            PinLbl.Name = "PinLbl";
            PinLbl.Size = new Size(80, 25);
            PinLbl.TabIndex = 2;
            PinLbl.Text = "Pincode";
            // 
            // textBox1
            // 
            textBox1.Location = new Point(350, 209);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(117, 23);
            textBox1.TabIndex = 3;
            // 
            // textBox2
            // 
            textBox2.Location = new Point(350, 108);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(117, 23);
            textBox2.TabIndex = 4;
            // 
            // button1
            // 
            button1.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point);
            button1.Location = new Point(350, 287);
            button1.Name = "button1";
            button1.Size = new Size(114, 35);
            button1.TabIndex = 5;
            button1.Text = "Enter";
            button1.UseVisualStyleBackColor = true;
            // 
            // Login
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(button1);
            Controls.Add(textBox2);
            Controls.Add(textBox1);
            Controls.Add(PinLbl);
            Controls.Add(label2);
            Controls.Add(UsernameLbl);
            Name = "Login";
            Size = new Size(863, 586);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label UsernameLbl;
        private Label label2;
        private Label PinLbl;
        private TextBox textBox1;
        private TextBox textBox2;
        private Button button1;
    }
}
