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
            ReadyLbl = new Label();
            PreparingLbl = new Label();
            Openedlbl = new Label();
            SuspendLayout();
            // 
            // Table_Number
            // 
            Table_Number.AutoSize = true;
            Table_Number.Font = new Font("Segoe UI", 21.75F, FontStyle.Regular, GraphicsUnit.Point);
            Table_Number.Location = new Point(50, 0);
            Table_Number.Margin = new Padding(2, 0, 2, 0);
            Table_Number.Name = "Table_Number";
            Table_Number.Size = new Size(42, 50);
            Table_Number.TabIndex = 0;
            Table_Number.Text = "1";
            Table_Number.Click += TableButtonControl_Click;
            // 
            // ReadyLbl
            // 
            ReadyLbl.AutoSize = true;
            ReadyLbl.Location = new Point(2, 75);
            ReadyLbl.Margin = new Padding(2, 0, 2, 0);
            ReadyLbl.Name = "ReadyLbl";
            ReadyLbl.Size = new Size(58, 20);
            ReadyLbl.TabIndex = 1;
            ReadyLbl.Text = "0 ready";
            ReadyLbl.Click += TableButtonControl_Click;
            // 
            // PreparingLbl
            // 
            PreparingLbl.AutoSize = true;
            PreparingLbl.Location = new Point(2, 95);
            PreparingLbl.Name = "PreparingLbl";
            PreparingLbl.Size = new Size(86, 20);
            PreparingLbl.TabIndex = 2;
            PreparingLbl.Text = "0 preparing";
            // 
            // Openedlbl
            // 
            Openedlbl.AutoSize = true;
            Openedlbl.Location = new Point(2, 115);
            Openedlbl.Name = "Openedlbl";
            Openedlbl.Size = new Size(72, 20);
            Openedlbl.TabIndex = 3;
            Openedlbl.Text = "0 opened";
            // 
            // TableButtonControl
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BorderStyle = BorderStyle.Fixed3D;
            Controls.Add(Openedlbl);
            Controls.Add(PreparingLbl);
            Controls.Add(ReadyLbl);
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
        private Label ReadyLbl;
        private Label PreparingLbl;
        private Label Openedlbl;
    }
}
