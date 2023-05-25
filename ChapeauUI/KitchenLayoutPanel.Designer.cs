namespace ChapeauUI
{
    partial class KitchenLayoutPanel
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
            pnlKitchen = new Panel();
            kitchenTableLayout = new TableLayoutPanel();
            pnlKitchen.SuspendLayout();
            SuspendLayout();
            // 
            // pnlKitchen
            // 
            pnlKitchen.Controls.Add(kitchenTableLayout);
            pnlKitchen.Location = new Point(2, 17);
            pnlKitchen.Name = "pnlKitchen";
            pnlKitchen.Size = new Size(1114, 669);
            pnlKitchen.TabIndex = 0;
            // 
            // kitchenTableLayout
            // 
            kitchenTableLayout.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            kitchenTableLayout.ColumnCount = 5;
            kitchenTableLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
            kitchenTableLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
            kitchenTableLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
            kitchenTableLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
            kitchenTableLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
            kitchenTableLayout.Dock = DockStyle.Fill;
            kitchenTableLayout.Location = new Point(0, 0);
            kitchenTableLayout.Margin = new Padding(3, 4, 3, 4);
            kitchenTableLayout.Name = "kitchenTableLayout";
            kitchenTableLayout.RowCount = 1;
            kitchenTableLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            kitchenTableLayout.Size = new Size(1114, 669);
            kitchenTableLayout.TabIndex = 0;
            // 
            // KitchenLayoutPanel
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(pnlKitchen);
            Margin = new Padding(3, 4, 3, 4);
            Name = "KitchenLayoutPanel";
            Size = new Size(1121, 691);
            pnlKitchen.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlKitchen;
        private TableLayoutPanel kitchenTableLayout;
    }
}
