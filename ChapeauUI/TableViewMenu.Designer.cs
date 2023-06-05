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
            label1 = new Label();
            TableOrderView = new ListView();
            OrderPreparationTime = new ColumnHeader();
            OrderItemName = new ColumnHeader();
            OrderItemStatus = new ColumnHeader();
            OrderItemAmount = new ColumnHeader();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(411, 27);
            label1.Name = "label1";
            label1.Size = new Size(83, 15);
            label1.TabIndex = 0;
            label1.Text = "Table_Number";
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
            Controls.Add(label1);
            Name = "TableViewMenu";
            Size = new Size(954, 590);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private ListView TableOrderView;
        private ColumnHeader OrderPreparationTime;
        private ColumnHeader OrderItemName;
        private ColumnHeader OrderItemStatus;
        private ColumnHeader OrderItemAmount;
    }
}
