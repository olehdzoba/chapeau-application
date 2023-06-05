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
            SuspendLayout();
            // 
            // TableNumberLbl
            // 
            TableNumberLbl.AutoSize = true;
            TableNumberLbl.Location = new Point(411, 27);
            TableNumberLbl.Name = "TableNumberLbl";
            TableNumberLbl.Size = new Size(83, 15);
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
            // TableViewMenu
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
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
    }
}
