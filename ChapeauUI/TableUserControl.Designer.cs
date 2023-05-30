namespace ChapeauUI
{
    partial class TableUserControl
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
            Table_Number = new Label();
            SuspendLayout();
            // 
            // Table_Number
            // 
            Table_Number.AutoSize = true;
            Table_Number.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point);
            Table_Number.Location = new Point(75, 58);
            Table_Number.Name = "Table_Number";
            Table_Number.Size = new Size(54, 65);
            Table_Number.TabIndex = 0;
            Table_Number.Text = "1";
            // 
            // TableUserControl
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            BorderStyle = BorderStyle.FixedSingle;
            Controls.Add(Table_Number);
            Name = "TableUserControl";
            Size = new Size(207, 189);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label Table_Number;
    }
}
