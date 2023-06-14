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
            components = new System.ComponentModel.Container();
            TableNumberLbl = new Label();
            EmployeeNameLbl = new Label();
            OrderItemsView = new ListView();
            columnHeader2 = new ColumnHeader();
            columnHeader3 = new ColumnHeader();
            columnHeader4 = new ColumnHeader();
            columnHeader1 = new ColumnHeader();
            Markbtn = new Button();
            timer = new System.Windows.Forms.Timer(components);
            Backbtn = new Button();
            SuspendLayout();
            // 
            // TableNumberLbl
            // 
            TableNumberLbl.AutoSize = true;
            TableNumberLbl.Font = new Font("Segoe UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point);
            TableNumberLbl.Location = new Point(413, 39);
            TableNumberLbl.Name = "TableNumberLbl";
            TableNumberLbl.Size = new Size(187, 37);
            TableNumberLbl.TabIndex = 0;
            TableNumberLbl.Text = "Table_Number";
            TableNumberLbl.Visible = false;
            // 
            // EmployeeNameLbl
            // 
            EmployeeNameLbl.AutoSize = true;
            EmployeeNameLbl.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point);
            EmployeeNameLbl.Location = new Point(840, 33);
            EmployeeNameLbl.Name = "EmployeeNameLbl";
            EmployeeNameLbl.Size = new Size(183, 32);
            EmployeeNameLbl.TabIndex = 2;
            EmployeeNameLbl.Text = "EmployeeName";
            EmployeeNameLbl.Visible = false;
            // 
            // OrderItemsView
            // 
            OrderItemsView.Columns.AddRange(new ColumnHeader[] { columnHeader2, columnHeader3, columnHeader4, columnHeader1 });
            OrderItemsView.Location = new Point(61, 96);
            OrderItemsView.Margin = new Padding(3, 4, 3, 4);
            OrderItemsView.Name = "OrderItemsView";
            OrderItemsView.Size = new Size(962, 507);
            OrderItemsView.TabIndex = 3;
            OrderItemsView.UseCompatibleStateImageBehavior = false;
            OrderItemsView.View = View.Details;
            // 
            // columnHeader2
            // 
            columnHeader2.DisplayIndex = 1;
            columnHeader2.Text = "Name";
            columnHeader2.Width = 300;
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
            Markbtn.BackColor = Color.Gray;
            Markbtn.Font = new Font("Segoe UI", 13.875F, FontStyle.Regular, GraphicsUnit.Point);
            Markbtn.Location = new Point(385, 617);
            Markbtn.Margin = new Padding(2, 1, 2, 1);
            Markbtn.Name = "Markbtn";
            Markbtn.Size = new Size(281, 75);
            Markbtn.TabIndex = 4;
            Markbtn.Text = "Mark as served";
            Markbtn.UseVisualStyleBackColor = false;
            Markbtn.Click += Markbtn_Click;
            // 
            // Backbtn
            // 
            Backbtn.Location = new Point(61, 39);
            Backbtn.Name = "Backbtn";
            Backbtn.Size = new Size(94, 29);
            Backbtn.TabIndex = 5;
            Backbtn.Text = "Back";
            Backbtn.UseVisualStyleBackColor = true;
            Backbtn.Click += Backbtn_Click;
            // 
            // TableViewMenu
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(Backbtn);
            Controls.Add(Markbtn);
            Controls.Add(OrderItemsView);
            Controls.Add(EmployeeNameLbl);
            Controls.Add(TableNumberLbl);
            Margin = new Padding(3, 4, 3, 4);
            Name = "TableViewMenu";
            Size = new Size(1090, 787);
            Load += TableViewMenu_Load;
            VisibleChanged += TableViewMenu_VisibleChanged;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label TableNumberLbl;
        private Label EmployeeNameLbl;
        private ListView OrderItemsView;
        private ColumnHeader columnHeader2;
        private ColumnHeader columnHeader3;
        private ColumnHeader columnHeader4;
        private ColumnHeader columnHeader1;
        private Button Markbtn;
        private System.Windows.Forms.Timer timer;
        private Button Backbtn;
    }
}
