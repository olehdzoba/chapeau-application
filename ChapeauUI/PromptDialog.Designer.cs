namespace ChapeauUI
{
    partial class PromptDialog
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
            btnConfirm = new Button();
            btnCancel = new Button();
            lblTitle = new Label();
            textBoxPrompt = new TextBox();
            SuspendLayout();
            // 
            // btnConfirm
            // 
            btnConfirm.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnConfirm.Location = new Point(422, 169);
            btnConfirm.Name = "btnConfirm";
            btnConfirm.Size = new Size(140, 43);
            btnConfirm.TabIndex = 0;
            btnConfirm.Text = "Confirm";
            btnConfirm.UseVisualStyleBackColor = true;
            btnConfirm.Click += btnConfirm_Click;
            // 
            // btnCancel
            // 
            btnCancel.Location = new Point(12, 169);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(140, 43);
            btnCancel.TabIndex = 1;
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = true;
            btnCancel.Click += btnCancel_Click;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point);
            lblTitle.Location = new Point(12, 9);
            lblTitle.MaximumSize = new Size(550, 0);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(61, 28);
            lblTitle.TabIndex = 2;
            lblTitle.Text = "[Title]";
            // 
            // textBoxPrompt
            // 
            textBoxPrompt.HideSelection = false;
            textBoxPrompt.Location = new Point(12, 50);
            textBoxPrompt.Multiline = true;
            textBoxPrompt.Name = "textBoxPrompt";
            textBoxPrompt.Size = new Size(550, 113);
            textBoxPrompt.TabIndex = 3;
            // 
            // PromptDialog
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(574, 224);
            Controls.Add(textBoxPrompt);
            Controls.Add(lblTitle);
            Controls.Add(btnCancel);
            Controls.Add(btnConfirm);
            Name = "PromptDialog";
            Text = "Chapeau Prompt";
            Shown += PromptDialog_Shown;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnConfirm;
        private Button btnCancel;
        private Label lblTitle;
        private TextBox textBoxPrompt;
    }
}