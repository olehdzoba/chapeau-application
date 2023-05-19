namespace ChapeauUI
{
    partial class OrderView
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
            this.pnlContainer = new System.Windows.Forms.Panel();
            this.lblTable = new System.Windows.Forms.Label();
            this.btnPlace = new System.Windows.Forms.Button();
            this.btnDiscard = new System.Windows.Forms.Button();
            this.pnlOrdered = new System.Windows.Forms.Panel();
            this.lblOrder = new System.Windows.Forms.Label();
            this.listOrdered = new System.Windows.Forms.ListView();
            this.columnHeader1 = new System.Windows.Forms.ColumnHeader();
            this.columnHeader2 = new System.Windows.Forms.ColumnHeader();
            this.pnlMenu = new System.Windows.Forms.Panel();
            this.flowMenu = new System.Windows.Forms.FlowLayoutPanel();
            this.btnLunch = new System.Windows.Forms.Button();
            this.btnDinner = new System.Windows.Forms.Button();
            this.btnDrinks = new System.Windows.Forms.Button();
            this.btnBack = new System.Windows.Forms.Button();
            this.pnlContainer.SuspendLayout();
            this.pnlOrdered.SuspendLayout();
            this.pnlMenu.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlContainer
            // 
            this.pnlContainer.Controls.Add(this.lblTable);
            this.pnlContainer.Controls.Add(this.btnPlace);
            this.pnlContainer.Controls.Add(this.btnDiscard);
            this.pnlContainer.Controls.Add(this.pnlOrdered);
            this.pnlContainer.Controls.Add(this.pnlMenu);
            this.pnlContainer.Controls.Add(this.btnBack);
            this.pnlContainer.Location = new System.Drawing.Point(2, 17);
            this.pnlContainer.Name = "pnlContainer";
            this.pnlContainer.Size = new System.Drawing.Size(1115, 671);
            this.pnlContainer.TabIndex = 2;
            // 
            // lblTable
            // 
            this.lblTable.AutoSize = true;
            this.lblTable.Font = new System.Drawing.Font("Segoe UI", 24F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblTable.Location = new System.Drawing.Point(474, 3);
            this.lblTable.Name = "lblTable";
            this.lblTable.Size = new System.Drawing.Size(148, 54);
            this.lblTable.TabIndex = 8;
            this.lblTable.Text = "Table 1";
            // 
            // btnPlace
            // 
            this.btnPlace.Location = new System.Drawing.Point(900, 583);
            this.btnPlace.Name = "btnPlace";
            this.btnPlace.Size = new System.Drawing.Size(192, 72);
            this.btnPlace.TabIndex = 7;
            this.btnPlace.Text = "Place";
            this.btnPlace.UseVisualStyleBackColor = true;
            this.btnPlace.Click += new System.EventHandler(this.btnPlace_Click);
            // 
            // btnDiscard
            // 
            this.btnDiscard.Location = new System.Drawing.Point(604, 583);
            this.btnDiscard.Name = "btnDiscard";
            this.btnDiscard.Size = new System.Drawing.Size(212, 72);
            this.btnDiscard.TabIndex = 6;
            this.btnDiscard.Text = "Discard";
            this.btnDiscard.UseVisualStyleBackColor = true;
            this.btnDiscard.Click += new System.EventHandler(this.btnDiscard_Click);
            // 
            // pnlOrdered
            // 
            this.pnlOrdered.Controls.Add(this.lblOrder);
            this.pnlOrdered.Controls.Add(this.listOrdered);
            this.pnlOrdered.Location = new System.Drawing.Point(604, 81);
            this.pnlOrdered.Name = "pnlOrdered";
            this.pnlOrdered.Size = new System.Drawing.Size(488, 483);
            this.pnlOrdered.TabIndex = 5;
            // 
            // lblOrder
            // 
            this.lblOrder.AutoSize = true;
            this.lblOrder.Font = new System.Drawing.Font("Segoe UI", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblOrder.Location = new System.Drawing.Point(21, 18);
            this.lblOrder.Name = "lblOrder";
            this.lblOrder.Size = new System.Drawing.Size(129, 31);
            this.lblOrder.TabIndex = 5;
            this.lblOrder.Text = "Order #002";
            // 
            // listOrdered
            // 
            this.listOrdered.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.columnHeader1,
            this.columnHeader2});
            this.listOrdered.Location = new System.Drawing.Point(21, 55);
            this.listOrdered.Name = "listOrdered";
            this.listOrdered.Size = new System.Drawing.Size(445, 414);
            this.listOrdered.TabIndex = 4;
            this.listOrdered.UseCompatibleStateImageBehavior = false;
            this.listOrdered.View = System.Windows.Forms.View.Details;
            // 
            // columnHeader1
            // 
            this.columnHeader1.Text = "Menu Item";
            this.columnHeader1.Width = 350;
            // 
            // columnHeader2
            // 
            this.columnHeader2.Text = "Count";
            // 
            // pnlMenu
            // 
            this.pnlMenu.Controls.Add(this.flowMenu);
            this.pnlMenu.Controls.Add(this.btnLunch);
            this.pnlMenu.Controls.Add(this.btnDinner);
            this.pnlMenu.Controls.Add(this.btnDrinks);
            this.pnlMenu.Location = new System.Drawing.Point(25, 79);
            this.pnlMenu.Name = "pnlMenu";
            this.pnlMenu.Size = new System.Drawing.Size(560, 576);
            this.pnlMenu.TabIndex = 4;
            // 
            // flowMenu
            // 
            this.flowMenu.AutoScroll = true;
            this.flowMenu.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.flowMenu.Location = new System.Drawing.Point(11, 86);
            this.flowMenu.Name = "flowMenu";
            this.flowMenu.Padding = new System.Windows.Forms.Padding(10);
            this.flowMenu.Size = new System.Drawing.Size(534, 477);
            this.flowMenu.TabIndex = 4;
            this.flowMenu.WrapContents = false;
            // 
            // btnLunch
            // 
            this.btnLunch.Location = new System.Drawing.Point(11, 23);
            this.btnLunch.Name = "btnLunch";
            this.btnLunch.Size = new System.Drawing.Size(165, 51);
            this.btnLunch.TabIndex = 1;
            this.btnLunch.Text = "Lunch";
            this.btnLunch.UseVisualStyleBackColor = true;
            this.btnLunch.Click += new System.EventHandler(this.btnLunch_Click);
            // 
            // btnDinner
            // 
            this.btnDinner.Location = new System.Drawing.Point(203, 23);
            this.btnDinner.Name = "btnDinner";
            this.btnDinner.Size = new System.Drawing.Size(154, 51);
            this.btnDinner.TabIndex = 3;
            this.btnDinner.Text = "Dinner";
            this.btnDinner.UseVisualStyleBackColor = true;
            this.btnDinner.Click += new System.EventHandler(this.btnDinner_Click);
            // 
            // btnDrinks
            // 
            this.btnDrinks.Location = new System.Drawing.Point(377, 23);
            this.btnDrinks.Name = "btnDrinks";
            this.btnDrinks.Size = new System.Drawing.Size(168, 51);
            this.btnDrinks.TabIndex = 2;
            this.btnDrinks.Text = "Drinks";
            this.btnDrinks.UseVisualStyleBackColor = true;
            this.btnDrinks.Click += new System.EventHandler(this.btnDrinks_Click);
            // 
            // btnBack
            // 
            this.btnBack.Location = new System.Drawing.Point(25, 3);
            this.btnBack.Name = "btnBack";
            this.btnBack.Size = new System.Drawing.Size(99, 48);
            this.btnBack.TabIndex = 0;
            this.btnBack.Text = "Back";
            this.btnBack.UseVisualStyleBackColor = true;
            this.btnBack.Click += new System.EventHandler(this.btnBack_Click);
            // 
            // OrderView
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoSize = true;
            this.Controls.Add(this.pnlContainer);
            this.Name = "OrderView";
            this.Size = new System.Drawing.Size(1120, 691);
            this.pnlContainer.ResumeLayout(false);
            this.pnlContainer.PerformLayout();
            this.pnlOrdered.ResumeLayout(false);
            this.pnlOrdered.PerformLayout();
            this.pnlMenu.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private Panel pnlContainer;
        private Label lblTable;
        private Button btnPlace;
        private Button btnDiscard;
        private Panel pnlOrdered;
        private Label lblOrder;
        private ListView listOrdered;
        private ColumnHeader columnHeader1;
        private ColumnHeader columnHeader2;
        private Panel pnlMenu;
        private Button btnLunch;
        private Button btnDinner;
        private Button btnDrinks;
        private Button btnBack;
        private FlowLayoutPanel flowMenu;
    }
}
