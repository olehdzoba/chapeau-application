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
            pnlContainer = new Panel();
            lblTable = new Label();
            btnPlace = new Button();
            btnDiscard = new Button();
            pnlOrdered = new Panel();
            btnComment = new Button();
            flowOrder = new FlowLayoutPanel();
            lblTotal = new Label();
            label1 = new Label();
            lblOrder = new Label();
            pnlMenu = new Panel();
            flowCategoryButtons = new FlowLayoutPanel();
            flowMenu = new FlowLayoutPanel();
            btnLunch = new Button();
            btnDinner = new Button();
            btnDrinks = new Button();
            btnBack = new Button();
            pnlContainer.SuspendLayout();
            pnlOrdered.SuspendLayout();
            pnlMenu.SuspendLayout();
            SuspendLayout();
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
            btnPlace.BackColor = SystemColors.MenuHighlight;
            btnPlace.FlatStyle = FlatStyle.Flat;
            btnPlace.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point);
            btnPlace.ForeColor = Color.White;
            btnPlace.Location = new Point(900, 583);
            btnPlace.Name = "btnPlace";
            btnPlace.Size = new Size(192, 72);
            btnPlace.TabIndex = 7;
            btnPlace.Text = "Place";
            btnPlace.UseVisualStyleBackColor = false;
            btnPlace.Click += btnPlace_Click;
            // 
            // btnDiscard
            // 
            btnDiscard.BackColor = Color.OrangeRed;
            btnDiscard.FlatStyle = FlatStyle.Flat;
            btnDiscard.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point);
            btnDiscard.ForeColor = Color.White;
            btnDiscard.Location = new Point(604, 583);
            btnDiscard.Name = "btnDiscard";
            btnDiscard.Size = new Size(212, 72);
            btnDiscard.TabIndex = 6;
            btnDiscard.Text = "Discard";
            btnDiscard.UseVisualStyleBackColor = false;
            btnDiscard.Click += btnDiscard_Click;
            // 
            // pnlOrdered
            // 
            pnlOrdered.BackColor = SystemColors.ControlLight;
            pnlOrdered.Controls.Add(btnComment);
            pnlOrdered.Controls.Add(flowOrder);
            pnlOrdered.Controls.Add(lblTotal);
            pnlOrdered.Controls.Add(label1);
            pnlOrdered.Controls.Add(lblOrder);
            pnlOrdered.Location = new Point(604, 81);
            pnlOrdered.Name = "pnlOrdered";
            pnlOrdered.Size = new Size(488, 483);
            pnlOrdered.TabIndex = 5;
            // 
            // btnComment
            // 
            btnComment.BackColor = SystemColors.MenuHighlight;
            btnComment.Enabled = false;
            btnComment.FlatStyle = FlatStyle.Flat;
            btnComment.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point);
            btnComment.ForeColor = Color.White;
            btnComment.Location = new Point(350, 18);
            btnComment.Name = "btnComment";
            btnComment.Size = new Size(116, 31);
            btnComment.TabIndex = 10;
            btnComment.Text = "Comment";
            btnComment.UseVisualStyleBackColor = false;
            btnComment.Click += btnComment_Click;
            // 
            // flowOrder
            // 
            flowOrder.FlowDirection = FlowDirection.TopDown;
            flowOrder.Location = new Point(21, 52);
            flowOrder.Name = "flowOrder";
            flowOrder.Size = new Size(445, 391);
            flowOrder.TabIndex = 9;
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
            lblOrder.AutoSize = true;
            lblOrder.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point);
            lblOrder.Location = new Point(21, 18);
            lblOrder.Name = "lblOrder";
            lblOrder.Size = new Size(135, 31);
            lblOrder.TabIndex = 5;
            lblOrder.Text = "Order Items";
            // 
            // pnlMenu
            // 
            pnlMenu.BackColor = SystemColors.ControlLight;
            pnlMenu.Controls.Add(flowCategoryButtons);
            pnlMenu.Controls.Add(flowMenu);
            pnlMenu.Controls.Add(btnLunch);
            pnlMenu.Controls.Add(btnDinner);
            pnlMenu.Controls.Add(btnDrinks);
            pnlMenu.Location = new Point(25, 79);
            pnlMenu.Name = "pnlMenu";
            pnlMenu.Size = new Size(560, 576);
            pnlMenu.TabIndex = 4;
            // 
            // flowCategoryButtons
            // 
            flowCategoryButtons.Location = new Point(11, 80);
            flowCategoryButtons.Name = "flowCategoryButtons";
            flowCategoryButtons.Size = new Size(534, 33);
            flowCategoryButtons.TabIndex = 5;
            flowCategoryButtons.WrapContents = false;
            // 
            // flowMenu
            // 
            flowMenu.AutoScroll = true;
            flowMenu.FlowDirection = FlowDirection.TopDown;
            flowMenu.Location = new Point(11, 119);
            flowMenu.Name = "flowMenu";
            flowMenu.Padding = new Padding(0, 10, 20, 10);
            flowMenu.Size = new Size(534, 444);
            flowMenu.TabIndex = 4;
            flowMenu.WrapContents = false;
            // 
            // btnLunch
            // 
            btnLunch.BackColor = SystemColors.MenuHighlight;
            btnLunch.FlatStyle = FlatStyle.Flat;
            btnLunch.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point);
            btnLunch.ForeColor = Color.White;
            btnLunch.Location = new Point(11, 23);
            btnLunch.Name = "btnLunch";
            btnLunch.Size = new Size(168, 51);
            btnLunch.TabIndex = 1;
            btnLunch.Text = "Lunch";
            btnLunch.UseVisualStyleBackColor = false;
            btnLunch.Click += btnLunch_Click;
            // 
            // btnDinner
            // 
            btnDinner.BackColor = SystemColors.MenuHighlight;
            btnDinner.FlatStyle = FlatStyle.Flat;
            btnDinner.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point);
            btnDinner.ForeColor = Color.White;
            btnDinner.Location = new Point(195, 23);
            btnDinner.Name = "btnDinner";
            btnDinner.Size = new Size(168, 51);
            btnDinner.TabIndex = 3;
            btnDinner.Text = "Dinner";
            btnDinner.UseVisualStyleBackColor = false;
            btnDinner.Click += btnDinner_Click;
            // 
            // btnDrinks
            // 
            btnDrinks.BackColor = SystemColors.MenuHighlight;
            btnDrinks.FlatStyle = FlatStyle.Flat;
            btnDrinks.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point);
            btnDrinks.ForeColor = Color.White;
            btnDrinks.Location = new Point(377, 23);
            btnDrinks.Name = "btnDrinks";
            btnDrinks.Size = new Size(168, 51);
            btnDrinks.TabIndex = 2;
            btnDrinks.Text = "Drinks";
            btnDrinks.UseVisualStyleBackColor = false;
            btnDrinks.Click += btnDrinks_Click;
            // 
            // btnBack
            // 
            btnBack.BackColor = SystemColors.MenuHighlight;
            btnBack.FlatStyle = FlatStyle.Flat;
            btnBack.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
            btnBack.ForeColor = Color.White;
            btnBack.Location = new Point(25, 3);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(99, 48);
            btnBack.TabIndex = 0;
            btnBack.Text = "Back";
            btnBack.UseVisualStyleBackColor = false;
            btnBack.Click += btnBack_Click;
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
