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
            RunLbl = new Label();
            SuspendLayout();
            // 
            // Table_Number
            // 
            Table_Number.AutoSize = true;
            Table_Number.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point);
            Table_Number.Location = new Point(74, 58);
            Table_Number.Margin = new Padding(4, 0, 4, 0);
            Table_Number.Name = "Table_Number";
            Table_Number.Size = new Size(54, 65);
            Table_Number.TabIndex = 0;
            Table_Number.Text = "1";
            Table_Number.Click += TableUserControl_Click;
            // 
            // RunLbl
            // 
            RunLbl.AutoSize = true;
            RunLbl.Location = new Point(25, 123);
            RunLbl.Name = "RunLbl";
            RunLbl.Size = new Size(155, 32);
            RunLbl.TabIndex = 1;
            RunLbl.Text = "Run N orders";
            // 
            // TableUserControl
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            BorderStyle = BorderStyle.Fixed3D;
            Controls.Add(RunLbl);
            Controls.Add(Table_Number);
            Margin = new Padding(46, 53, 46, 53);
            Name = "TableUserControl";
            Size = new Size(202, 183);
            Click += TableUserControl_Click;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label Table_Number;
        private Label RunLbl;
    }
}
