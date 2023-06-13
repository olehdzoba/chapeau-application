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
            this.btnComment = new System.Windows.Forms.Button();
            this.flowOrder = new System.Windows.Forms.FlowLayoutPanel();
            this.lblTotal = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.lblOrder = new System.Windows.Forms.Label();
            this.pnlMenu = new System.Windows.Forms.Panel();
            this.flowCategoryButtons = new System.Windows.Forms.FlowLayoutPanel();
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
            this.pnlContainer.Location = new System.Drawing.Point(2, 13);
            this.pnlContainer.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.pnlContainer.Name = "pnlContainer";
            this.pnlContainer.Size = new System.Drawing.Size(976, 503);
            this.pnlContainer.TabIndex = 2;
            // 
            // lblTable
            // 
            this.lblTable.AutoSize = true;
            this.lblTable.Font = new System.Drawing.Font("Segoe UI", 24F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblTable.Location = new System.Drawing.Point(415, 2);
            this.lblTable.Name = "lblTable";
            this.lblTable.Size = new System.Drawing.Size(119, 45);
            this.lblTable.TabIndex = 8;
            this.lblTable.Text = "Table 1";
            // 
            // btnPlace
            // 
            this.btnPlace.BackColor = System.Drawing.SystemColors.MenuHighlight;
            this.btnPlace.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPlace.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btnPlace.ForeColor = System.Drawing.Color.White;
            this.btnPlace.Location = new System.Drawing.Point(788, 437);
            this.btnPlace.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnPlace.Name = "btnPlace";
            this.btnPlace.Size = new System.Drawing.Size(168, 54);
            this.btnPlace.TabIndex = 7;
            this.btnPlace.Text = "Place";
            this.btnPlace.UseVisualStyleBackColor = false;
            this.btnPlace.Click += new System.EventHandler(this.btnPlace_Click);
            // 
            // btnDiscard
            // 
            this.btnDiscard.BackColor = System.Drawing.Color.OrangeRed;
            this.btnDiscard.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDiscard.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btnDiscard.ForeColor = System.Drawing.Color.White;
            this.btnDiscard.Location = new System.Drawing.Point(528, 437);
            this.btnDiscard.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnDiscard.Name = "btnDiscard";
            this.btnDiscard.Size = new System.Drawing.Size(186, 54);
            this.btnDiscard.TabIndex = 6;
            this.btnDiscard.Text = "Discard";
            this.btnDiscard.UseVisualStyleBackColor = false;
            // 
            // pnlOrdered
            // 
            this.pnlOrdered.BackColor = System.Drawing.SystemColors.ControlLight;
            this.pnlOrdered.Controls.Add(this.btnComment);
            this.pnlOrdered.Controls.Add(this.flowOrder);
            this.pnlOrdered.Controls.Add(this.lblTotal);
            this.pnlOrdered.Controls.Add(this.label1);
            this.pnlOrdered.Controls.Add(this.lblOrder);
            this.pnlOrdered.Location = new System.Drawing.Point(528, 61);
            this.pnlOrdered.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.pnlOrdered.Name = "pnlOrdered";
            this.pnlOrdered.Size = new System.Drawing.Size(427, 362);
            this.pnlOrdered.TabIndex = 5;
            // 
            // btnComment
            // 
            this.btnComment.BackColor = System.Drawing.SystemColors.MenuHighlight;
            this.btnComment.Enabled = false;
            this.btnComment.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnComment.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btnComment.ForeColor = System.Drawing.Color.White;
            this.btnComment.Location = new System.Drawing.Point(306, 14);
            this.btnComment.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnComment.Name = "btnComment";
            this.btnComment.Size = new System.Drawing.Size(102, 23);
            this.btnComment.TabIndex = 10;
            this.btnComment.Text = "Comment";
            this.btnComment.UseVisualStyleBackColor = false;
            // 
            // flowOrder
            // 
            this.flowOrder.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.flowOrder.Location = new System.Drawing.Point(18, 39);
            this.flowOrder.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.flowOrder.Name = "flowOrder";
            this.flowOrder.Size = new System.Drawing.Size(389, 293);
            this.flowOrder.TabIndex = 9;
            // 
            // lblTotal
            // 
            this.lblTotal.AutoSize = true;
            this.lblTotal.Font = new System.Drawing.Font("Segoe UI", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblTotal.Location = new System.Drawing.Point(88, 334);
            this.lblTotal.Name = "lblTotal";
            this.lblTotal.Size = new System.Drawing.Size(55, 25);
            this.lblTotal.TabIndex = 7;
            this.lblTotal.Text = "€ --,-";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.label1.Location = new System.Drawing.Point(18, 334);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(61, 25);
            this.label1.TabIndex = 6;
            this.label1.Text = "Total: \r\n";
            // 
            // lblOrder
            // 
            this.lblOrder.AutoSize = true;
            this.lblOrder.Font = new System.Drawing.Font("Segoe UI", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblOrder.Location = new System.Drawing.Point(18, 14);
            this.lblOrder.Name = "lblOrder";
            this.lblOrder.Size = new System.Drawing.Size(111, 25);
            this.lblOrder.TabIndex = 5;
            this.lblOrder.Text = "Order Items";
            // 
            // pnlMenu
            // 
            this.pnlMenu.BackColor = System.Drawing.SystemColors.ControlLight;
            this.pnlMenu.Controls.Add(this.flowCategoryButtons);
            this.pnlMenu.Controls.Add(this.flowMenu);
            this.pnlMenu.Controls.Add(this.btnLunch);
            this.pnlMenu.Controls.Add(this.btnDinner);
            this.pnlMenu.Controls.Add(this.btnDrinks);
            this.pnlMenu.Location = new System.Drawing.Point(22, 59);
            this.pnlMenu.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.pnlMenu.Name = "pnlMenu";
            this.pnlMenu.Size = new System.Drawing.Size(490, 432);
            this.pnlMenu.TabIndex = 4;
            // 
            // flowCategoryButtons
            // 
            this.flowCategoryButtons.Location = new System.Drawing.Point(10, 60);
            this.flowCategoryButtons.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.flowCategoryButtons.Name = "flowCategoryButtons";
            this.flowCategoryButtons.Size = new System.Drawing.Size(467, 25);
            this.flowCategoryButtons.TabIndex = 5;
            this.flowCategoryButtons.WrapContents = false;
            // 
            // flowMenu
            // 
            this.flowMenu.AutoScroll = true;
            this.flowMenu.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.flowMenu.Location = new System.Drawing.Point(10, 89);
            this.flowMenu.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.flowMenu.Name = "flowMenu";
            this.flowMenu.Padding = new System.Windows.Forms.Padding(0, 8, 18, 8);
            this.flowMenu.Size = new System.Drawing.Size(467, 333);
            this.flowMenu.TabIndex = 4;
            this.flowMenu.WrapContents = false;
            // 
            // btnLunch
            // 
            this.btnLunch.BackColor = System.Drawing.SystemColors.MenuHighlight;
            this.btnLunch.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLunch.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btnLunch.ForeColor = System.Drawing.Color.White;
            this.btnLunch.Location = new System.Drawing.Point(10, 17);
            this.btnLunch.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnLunch.Name = "btnLunch";
            this.btnLunch.Size = new System.Drawing.Size(147, 38);
            this.btnLunch.TabIndex = 1;
            this.btnLunch.Text = "Lunch";
            this.btnLunch.UseVisualStyleBackColor = false;
            // 
            // btnDinner
            // 
            this.btnDinner.BackColor = System.Drawing.SystemColors.MenuHighlight;
            this.btnDinner.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDinner.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btnDinner.ForeColor = System.Drawing.Color.White;
            this.btnDinner.Location = new System.Drawing.Point(171, 17);
            this.btnDinner.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnDinner.Name = "btnDinner";
            this.btnDinner.Size = new System.Drawing.Size(147, 38);
            this.btnDinner.TabIndex = 3;
            this.btnDinner.Text = "Dinner";
            this.btnDinner.UseVisualStyleBackColor = false;
            // 
            // btnDrinks
            // 
            this.btnDrinks.BackColor = System.Drawing.SystemColors.MenuHighlight;
            this.btnDrinks.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDrinks.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btnDrinks.ForeColor = System.Drawing.Color.White;
            this.btnDrinks.Location = new System.Drawing.Point(330, 17);
            this.btnDrinks.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnDrinks.Name = "btnDrinks";
            this.btnDrinks.Size = new System.Drawing.Size(147, 38);
            this.btnDrinks.TabIndex = 2;
            this.btnDrinks.Text = "Drinks";
            this.btnDrinks.UseVisualStyleBackColor = false;
            // 
            // btnBack
            // 
            this.btnBack.BackColor = System.Drawing.SystemColors.MenuHighlight;
            this.btnBack.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBack.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btnBack.ForeColor = System.Drawing.Color.White;
            this.btnBack.Location = new System.Drawing.Point(22, 2);
            this.btnBack.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnBack.Name = "btnBack";
            this.btnBack.Size = new System.Drawing.Size(87, 36);
            this.btnBack.TabIndex = 0;
            this.btnBack.Text = "Back";
            this.btnBack.UseVisualStyleBackColor = false;
            // 
            // OrderView
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoSize = true;
            this.Controls.Add(this.pnlContainer);
            this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Name = "OrderView";
            this.Size = new System.Drawing.Size(981, 518);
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
        private Panel pnlMenu;
        private Button btnLunch;
        private Button btnDinner;
        private Button btnDrinks;
        private Button btnBack;
        private FlowLayoutPanel flowMenu;
        private Label lblTotal;
        private Label label1;
        private FlowLayoutPanel flowCategoryButtons;
        private FlowLayoutPanel flowOrder;
        private Button btnComment;
    }
}
