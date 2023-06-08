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
            columnHeader2 = new ColumnHeader();
            columnHeader3 = new ColumnHeader();
            columnHeader4 = new ColumnHeader();
            columnHeader1 = new ColumnHeader();
            Markbtn = new Button();
            SuspendLayout();
            // 
            // TableNumberLbl
            // 
            TableNumberLbl.AutoSize = true;
            TableNumberLbl.Font = new Font("Segoe UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point);
            TableNumberLbl.Location = new Point(670, 62);
            TableNumberLbl.Margin = new Padding(6, 0, 6, 0);
            TableNumberLbl.Name = "TableNumberLbl";
            TableNumberLbl.Size = new Size(290, 57);
            TableNumberLbl.TabIndex = 0;
            TableNumberLbl.Text = "Table_Number";
            // 
            // EmployeeNameLbl
            // 
            EmployeeNameLbl.AutoSize = true;
            EmployeeNameLbl.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point);
            EmployeeNameLbl.Location = new Point(1374, 34);
            EmployeeNameLbl.Margin = new Padding(6, 0, 6, 0);
            EmployeeNameLbl.Name = "EmployeeNameLbl";
            EmployeeNameLbl.Size = new Size(285, 51);
            EmployeeNameLbl.TabIndex = 2;
            EmployeeNameLbl.Text = "EmployeeName";
            // 
            // listView1
            // 
            listView1.Columns.AddRange(new ColumnHeader[] { columnHeader2, columnHeader3, columnHeader4, columnHeader1 });
            listView1.Location = new Point(98, 153);
            listView1.Margin = new Padding(6);
            listView1.Name = "listView1";
            listView1.Size = new Size(1561, 808);
            listView1.TabIndex = 3;
            listView1.UseCompatibleStateImageBehavior = false;
            listView1.View = View.Details;
            // 
            // columnHeader2
            // 
            columnHeader2.DisplayIndex = 1;
            columnHeader2.Text = "Name";
            columnHeader2.Width = 500;
            // 
            // columnHeader3
            // 
            columnHeader3.DisplayIndex = 2;
            columnHeader3.Text = "Status";
            columnHeader3.Width = 150;
            // 
            // columnHeader4
            // 
            columnHeader4.DisplayIndex = 3;
            columnHeader4.Text = "Amount";
            columnHeader4.Width = 130;
            // 
            // columnHeader1
            // 
            columnHeader1.DisplayIndex = 0;
            columnHeader1.Text = "Waiting Time";
            columnHeader1.Width = 155;
            // 
            // Markbtn
            // 
            Markbtn.BackColor = Color.Lime;
            Markbtn.Font = new Font("Segoe UI", 13.875F, FontStyle.Regular, GraphicsUnit.Point);
            Markbtn.Location = new Point(699, 992);
            Markbtn.Name = "Markbtn";
            Markbtn.Size = new Size(457, 120);
            Markbtn.TabIndex = 4;
            Markbtn.Text = "Mark as served";
            Markbtn.UseVisualStyleBackColor = false;
            Markbtn.Click += Markbtn_Click;
            // 
            // TableViewMenu
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(Markbtn);
            Controls.Add(listView1);
            Controls.Add(EmployeeNameLbl);
            Controls.Add(TableNumberLbl);
            Margin = new Padding(6);
            Name = "TableViewMenu";
            Size = new Size(1772, 1259);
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
        private Button Markbtn;
    }
}
