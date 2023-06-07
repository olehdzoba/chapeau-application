namespace ChapeauUI
{
    partial class TableViewMenu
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
            TableNumberLbl = new Label();
            EmployeeNameLbl = new Label();
            listView1 = new ListView();
            columnHeader1 = new ColumnHeader();
            columnHeader2 = new ColumnHeader();
            columnHeader3 = new ColumnHeader();
            columnHeader4 = new ColumnHeader();
            SuspendLayout();
            // 
            // TableNumberLbl
            // 
            TableNumberLbl.AutoSize = true;
            TableNumberLbl.Font = new Font("Segoe UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point);
            TableNumberLbl.Location = new Point(361, 29);
            TableNumberLbl.Name = "TableNumberLbl";
            TableNumberLbl.Size = new Size(146, 30);
            TableNumberLbl.TabIndex = 0;
            TableNumberLbl.Text = "Table_Number";
            // 
            // EmployeeNameLbl
            // 
            EmployeeNameLbl.AutoSize = true;
            EmployeeNameLbl.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point);
            EmployeeNameLbl.Location = new Point(740, 16);
            EmployeeNameLbl.Name = "EmployeeNameLbl";
            EmployeeNameLbl.Size = new Size(144, 25);
            EmployeeNameLbl.TabIndex = 2;
            EmployeeNameLbl.Text = "EmployeeName";
            // 
            // listView1
            // 
            listView1.Columns.AddRange(new ColumnHeader[] { columnHeader2, columnHeader3, columnHeader4, columnHeader1 });
            listView1.Location = new Point(151, 114);
            listView1.Name = "listView1";
            listView1.Size = new Size(607, 374);
            listView1.TabIndex = 3;
            listView1.UseCompatibleStateImageBehavior = false;
            // 
            // columnHeader1
            // 
            columnHeader1.DisplayIndex = 0;
            columnHeader1.Text = "Waiting Time";
            // 
            // columnHeader2
            // 
            columnHeader2.DisplayIndex = 1;
            columnHeader2.Text = "Name";
            // 
            // columnHeader3
            // 
            columnHeader3.DisplayIndex = 2;
            columnHeader3.Text = "Status";
            // 
            // columnHeader4
            // 
            columnHeader4.DisplayIndex = 3;
            columnHeader4.Text = "Amount";
            // 
            // TableViewMenu
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(listView1);
            Controls.Add(EmployeeNameLbl);
            Controls.Add(TableNumberLbl);
            Name = "TableViewMenu";
            Size = new Size(954, 590);
            Load += TableViewMenu_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label TableNumberLbl;
        private Label EmployeeNameLbl;
        private ListView listView1;
        private ColumnHeader columnHeader2;
        private ColumnHeader columnHeader3;
        private ColumnHeader columnHeader4;
        private ColumnHeader columnHeader1;
    }
}
