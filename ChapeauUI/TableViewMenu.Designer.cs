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
            TableOrderView = new ListView();
            OrderPreparationTime = new ColumnHeader();
            OrderItemName = new ColumnHeader();
            OrderItemStatus = new ColumnHeader();
            OrderItemAmount = new ColumnHeader();
            EmployeeNameLbl = new Label();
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
            // TableOrderView
            // 
            TableOrderView.Columns.AddRange(new ColumnHeader[] { OrderPreparationTime, OrderItemName, OrderItemStatus, OrderItemAmount });
            TableOrderView.Location = new Point(61, 100);
            TableOrderView.Name = "TableOrderView";
            TableOrderView.Size = new Size(796, 356);
            TableOrderView.TabIndex = 1;
            TableOrderView.UseCompatibleStateImageBehavior = false;
            // 
            // OrderPreparationTime
            // 
            OrderPreparationTime.Width = 150;
            // 
            // OrderItemName
            // 
            OrderItemName.Width = 150;
            // 
            // OrderItemStatus
            // 
            OrderItemStatus.Width = 150;
            // 
            // OrderItemAmount
            // 
            OrderItemAmount.Width = 150;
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
            // TableViewMenu
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(EmployeeNameLbl);
            Controls.Add(TableOrderView);
            Controls.Add(TableNumberLbl);
            Name = "TableViewMenu";
            Size = new Size(954, 590);
            Load += TableViewMenu_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label TableNumberLbl;
        private ListView TableOrderView;
        private ColumnHeader OrderPreparationTime;
        private ColumnHeader OrderItemName;
        private ColumnHeader OrderItemStatus;
        private ColumnHeader OrderItemAmount;
        private Label EmployeeNameLbl;
    }
}
