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
            lblTotal = new Label();
            label1 = new Label();
            lblOrder = new Label();
            listOrdered = new ListView();
            columnHeader1 = new ColumnHeader();
            columnHeader2 = new ColumnHeader();
            pnlMenu = new Panel();
            flowMenu = new FlowLayoutPanel();
            btnLunch = new Button();
            btnDinner = new Button();
            btnDrinks = new Button();
            btnBack = new Button();
            pnlCategoryButtons = new Panel();
            pnlContainer.SuspendLayout();
            pnlOrdered.SuspendLayout();
            pnlMenu.SuspendLayout();
            SuspendLayout();
            // 
            // pnlContainer
            // 
            pnlContainer.Controls.Add(lblTable);
            pnlContainer.Controls.Add(btnPlace);
            pnlContainer.Controls.Add(btnDiscard);
            pnlContainer.Controls.Add(pnlOrdered);
            pnlContainer.Controls.Add(pnlMenu);
            pnlContainer.Controls.Add(btnBack);
            pnlContainer.Location = new Point(2, 17);
            pnlContainer.Name = "pnlContainer";
            pnlContainer.Size = new Size(1115, 671);
            pnlContainer.TabIndex = 2;
            // 
            // lblTable
            // 
            lblTable.AutoSize = true;
            lblTable.Font = new Font("Segoe UI", 24F, FontStyle.Regular, GraphicsUnit.Point);
            lblTable.Location = new Point(474, 3);
            lblTable.Name = "lblTable";
            lblTable.Size = new Size(148, 54);
            lblTable.TabIndex = 8;
            lblTable.Text = "Table 1";
            // 
            // btnPlace
            // 
            btnPlace.Location = new Point(900, 583);
            btnPlace.Name = "btnPlace";
            btnPlace.Size = new Size(192, 72);
            btnPlace.TabIndex = 7;
            btnPlace.Text = "Place";
            btnPlace.UseVisualStyleBackColor = true;
            btnPlace.Click += btnPlace_Click;
            // 
            // btnDiscard
            // 
            btnDiscard.Location = new Point(604, 583);
            btnDiscard.Name = "btnDiscard";
            btnDiscard.Size = new Size(212, 72);
            btnDiscard.TabIndex = 6;
            btnDiscard.Text = "Discard";
            btnDiscard.UseVisualStyleBackColor = true;
            btnDiscard.Click += btnDiscard_Click;
            // 
            // pnlOrdered
            // 
            pnlOrdered.BackColor = SystemColors.ControlLight;
            pnlOrdered.Controls.Add(btnComment);
            pnlOrdered.Controls.Add(lblTotal);
            pnlOrdered.Controls.Add(label1);
            pnlOrdered.Controls.Add(lblOrder);
            pnlOrdered.Controls.Add(listOrdered);
            pnlOrdered.Location = new Point(604, 81);
            pnlOrdered.Name = "pnlOrdered";
            pnlOrdered.Size = new Size(488, 483);
            pnlOrdered.TabIndex = 5;
            // 
            // btnComment
            // 
            btnComment.Enabled = false;
            btnComment.Location = new Point(372, 18);
            btnComment.Name = "btnComment";
            btnComment.Size = new Size(94, 29);
            btnComment.TabIndex = 8;
            btnComment.Text = "Comment";
            btnComment.UseVisualStyleBackColor = true;
            btnComment.Click += btnComment_Click;
            // 
            // lblTotal
            // 
            lblTotal.AutoSize = true;
            lblTotal.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point);
            lblTotal.Location = new Point(101, 446);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(64, 31);
            lblTotal.TabIndex = 7;
            lblTotal.Text = "€ --,-";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point);
            label1.Location = new Point(21, 446);
            label1.Name = "label1";
            label1.Size = new Size(74, 31);
            label1.TabIndex = 6;
            label1.Text = "Total: \r\n";
            // 
            // lblOrder
            // 
            lblOrder.AutoSize = true;
            lblOrder.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point);
            lblOrder.Location = new Point(21, 18);
            lblOrder.Name = "lblOrder";
            lblOrder.Size = new Size(129, 31);
            lblOrder.TabIndex = 5;
            lblOrder.Text = "Order #002";
            // 
            // listOrdered
            // 
            listOrdered.Columns.AddRange(new ColumnHeader[] { columnHeader1, columnHeader2 });
            listOrdered.Location = new Point(21, 55);
            listOrdered.MultiSelect = false;
            listOrdered.Name = "listOrdered";
            listOrdered.Size = new Size(445, 385);
            listOrdered.TabIndex = 4;
            listOrdered.UseCompatibleStateImageBehavior = false;
            listOrdered.View = View.Details;
            listOrdered.SelectedIndexChanged += listOrdered_SelectedIndexChanged;
            // 
            // columnHeader1
            // 
            columnHeader1.Text = "Menu Item";
            columnHeader1.Width = 350;
            // 
            // columnHeader2
            // 
            columnHeader2.Text = "Count";
            // 
            // pnlMenu
            // 
            pnlMenu.BackColor = SystemColors.ControlLight;
            pnlMenu.Controls.Add(pnlCategoryButtons);
            pnlMenu.Controls.Add(flowMenu);
            pnlMenu.Controls.Add(btnLunch);
            pnlMenu.Controls.Add(btnDinner);
            pnlMenu.Controls.Add(btnDrinks);
            pnlMenu.Location = new Point(25, 79);
            pnlMenu.Name = "pnlMenu";
            pnlMenu.Size = new Size(560, 576);
            pnlMenu.TabIndex = 4;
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
            btnLunch.Location = new Point(11, 23);
            btnLunch.Name = "btnLunch";
            btnLunch.Size = new Size(165, 51);
            btnLunch.TabIndex = 1;
            btnLunch.Text = "Lunch";
            btnLunch.UseVisualStyleBackColor = true;
            btnLunch.Click += btnLunch_Click;
            // 
            // btnDinner
            // 
            btnDinner.Location = new Point(203, 23);
            btnDinner.Name = "btnDinner";
            btnDinner.Size = new Size(154, 51);
            btnDinner.TabIndex = 3;
            btnDinner.Text = "Dinner";
            btnDinner.UseVisualStyleBackColor = true;
            btnDinner.Click += btnDinner_Click;
            // 
            // btnDrinks
            // 
            btnDrinks.Location = new Point(377, 23);
            btnDrinks.Name = "btnDrinks";
            btnDrinks.Size = new Size(168, 51);
            btnDrinks.TabIndex = 2;
            btnDrinks.Text = "Drinks";
            btnDrinks.UseVisualStyleBackColor = true;
            btnDrinks.Click += btnDrinks_Click;
            // 
            // btnBack
            // 
            btnBack.Location = new Point(25, 3);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(99, 48);
            btnBack.TabIndex = 0;
            btnBack.Text = "Back";
            btnBack.UseVisualStyleBackColor = true;
            btnBack.Click += btnBack_Click;
            // 
            // pnlCategoryButtons
            // 
            pnlCategoryButtons.Location = new Point(11, 80);
            pnlCategoryButtons.Name = "pnlCategoryButtons";
            pnlCategoryButtons.Size = new Size(534, 33);
            pnlCategoryButtons.TabIndex = 5;
            // 
            // OrderView
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoSize = true;
            Controls.Add(pnlContainer);
            Name = "OrderView";
            Size = new Size(1120, 691);
            pnlContainer.ResumeLayout(false);
            pnlContainer.PerformLayout();
            pnlOrdered.ResumeLayout(false);
            pnlOrdered.PerformLayout();
            pnlMenu.ResumeLayout(false);
            ResumeLayout(false);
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
        private Label lblTotal;
        private Label label1;
        private Button btnComment;
        private Panel pnlCategoryButtons;
    }
}
