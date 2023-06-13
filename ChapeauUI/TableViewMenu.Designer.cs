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
            LogoutPanel = new FlowLayoutPanel();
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
            // OrderItemsView
            // 
            OrderItemsView.Columns.AddRange(new ColumnHeader[] { columnHeader2, columnHeader3, columnHeader4, columnHeader1 });
            OrderItemsView.Location = new Point(53, 72);
            OrderItemsView.Name = "OrderItemsView";
            OrderItemsView.Size = new Size(842, 381);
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
            Markbtn.Location = new Point(376, 465);
            Markbtn.Margin = new Padding(2, 1, 2, 1);
            Markbtn.Name = "Markbtn";
            Markbtn.Size = new Size(246, 56);
            Markbtn.TabIndex = 4;
            Markbtn.Text = "Mark as served";
            Markbtn.UseVisualStyleBackColor = false;
            Markbtn.Click += Markbtn_Click;
            // 
            // timer
            // 
            timer.Tick += TableViewMenu_Load;
            // 
            // LogoutPanel
            // 
            LogoutPanel.Location = new Point(12, 10);
            LogoutPanel.Name = "LogoutPanel";
            LogoutPanel.Size = new Size(154, 56);
            LogoutPanel.TabIndex = 5;
            // 
            // TableViewMenu
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(LogoutPanel);
            Controls.Add(Markbtn);
            Controls.Add(OrderItemsView);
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
        private ListView OrderItemsView;
        private ColumnHeader columnHeader2;
        private ColumnHeader columnHeader3;
        private ColumnHeader columnHeader4;
        private ColumnHeader columnHeader1;
        private Button Markbtn;
        private System.Windows.Forms.Timer timer;
        private FlowLayoutPanel LogoutPanel;
    }
}
