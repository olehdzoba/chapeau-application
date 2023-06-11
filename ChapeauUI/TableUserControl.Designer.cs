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
            Table_Number.Font = new Font("Segoe UI", 21.75F, FontStyle.Regular, GraphicsUnit.Point);
            Table_Number.Location = new Point(39, 9);
            Table_Number.Margin = new Padding(2, 0, 2, 0);
            Table_Number.Name = "Table_Number";
            Table_Number.Size = new Size(33, 40);
            Table_Number.TabIndex = 0;
            Table_Number.Text = "1";
            Table_Number.Click += TableUserControl_Click;
            // 
            // RunLbl
            // 
            RunLbl.AutoSize = true;
            RunLbl.Location = new Point(2, 50);
            RunLbl.Margin = new Padding(2, 0, 2, 0);
            RunLbl.Name = "RunLbl";
            RunLbl.Size = new Size(76, 15);
            RunLbl.TabIndex = 1;
            RunLbl.Text = "Run N orders";
            RunLbl.Click += TableUserControl_Click;
            // 
            // TableUserControl
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BorderStyle = BorderStyle.Fixed3D;
            Controls.Add(RunLbl);
            Controls.Add(Table_Number);
            Margin = new Padding(25);
            Name = "TableUserControl";
            Size = new Size(109, 86);
            Click += TableUserControl_Click;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label Table_Number;
        private Label RunLbl;
    }
}
