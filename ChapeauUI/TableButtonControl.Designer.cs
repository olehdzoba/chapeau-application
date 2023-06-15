namespace ChapeauUI
{
    partial class TableButtonControl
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
            PreparingLbl = new Label();
            RunnnigLbl = new Label();
            SuspendLayout();
            // 
            // Table_Number
            // 
            Table_Number.AutoSize = true;
            Table_Number.Font = new Font("Segoe UI", 21.75F, FontStyle.Regular, GraphicsUnit.Point);
            Table_Number.Location = new Point(49, 36);
            Table_Number.Margin = new Padding(2, 0, 2, 0);
            Table_Number.Name = "Table_Number";
            Table_Number.Size = new Size(42, 50);
            Table_Number.TabIndex = 0;
            Table_Number.Text = "1";
            Table_Number.Click += TableButtonControl_Click;
            // 
            // PreparingLbl
            // 
            PreparingLbl.AutoSize = true;
            PreparingLbl.Location = new Point(2, 95);
            PreparingLbl.Margin = new Padding(2, 0, 2, 0);
            PreparingLbl.Name = "PreparingLbl";
            PreparingLbl.Size = new Size(79, 20);
            PreparingLbl.TabIndex = 1;
            PreparingLbl.Text = "[Prepared]";
            PreparingLbl.Visible = false;
            PreparingLbl.Click += TableButtonControl_Click;
            // 
            // RunnnigLbl
            // 
            RunnnigLbl.AutoSize = true;
            RunnnigLbl.Location = new Point(2, 115);
            RunnnigLbl.Name = "RunnnigLbl";
            RunnnigLbl.Size = new Size(73, 20);
            RunnnigLbl.TabIndex = 2;
            RunnnigLbl.Text = "[Running]";
            RunnnigLbl.Visible = false;
            // 
            // TableButtonControl
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BorderStyle = BorderStyle.Fixed3D;
            Controls.Add(RunnnigLbl);
            Controls.Add(PreparingLbl);
            Controls.Add(Table_Number);
            Margin = new Padding(29, 33, 29, 33);
            Name = "TableButtonControl";
            Size = new Size(137, 140);
            Load += TableButtonControl_Load;
            Click += TableButtonControl_Click;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label Table_Number;
        private Label PreparingLbl;
        private Label RunnnigLbl;
    }
}
