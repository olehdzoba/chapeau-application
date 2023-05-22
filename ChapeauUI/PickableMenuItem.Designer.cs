namespace ChapeauUI
{
    partial class PickableMenuItem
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
            lblPrice = new Label();
            lblItemName = new Label();
            lblCount = new Label();
            btnAdd = new Button();
            btnRemove = new Button();
            SuspendLayout();
            // 
            // lblPrice
            // 
            lblPrice.AutoSize = true;
            lblPrice.Location = new Point(301, 9);
            lblPrice.Name = "lblPrice";
            lblPrice.Size = new Size(51, 20);
            lblPrice.TabIndex = 9;
            lblPrice.Text = "[Price]";
            // 
            // lblItemName
            // 
            lblItemName.AutoSize = true;
            lblItemName.Location = new Point(3, 9);
            lblItemName.MaximumSize = new Size(290, 50);
            lblItemName.Name = "lblItemName";
            lblItemName.Size = new Size(131, 20);
            lblItemName.TabIndex = 8;
            lblItemName.Text = "[Menu item name]";
            // 
            // lblCount
            // 
            lblCount.AutoSize = true;
            lblCount.Location = new Point(421, 9);
            lblCount.Name = "lblCount";
            lblCount.Size = new Size(27, 20);
            lblCount.TabIndex = 7;
            lblCount.Text = "[0]";
            lblCount.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(454, 5);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(43, 29);
            btnAdd.TabIndex = 6;
            btnAdd.Text = "+";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            // 
            // btnRemove
            // 
            btnRemove.Location = new Point(373, 5);
            btnRemove.Name = "btnRemove";
            btnRemove.Size = new Size(42, 29);
            btnRemove.TabIndex = 5;
            btnRemove.Text = "-";
            btnRemove.UseVisualStyleBackColor = true;
            btnRemove.Click += btnRemove_Click;
            // 
            // PickableMenuItem
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoSize = true;
            AutoSizeMode = AutoSizeMode.GrowAndShrink;
            Controls.Add(lblPrice);
            Controls.Add(lblItemName);
            Controls.Add(lblCount);
            Controls.Add(btnAdd);
            Controls.Add(btnRemove);
            Name = "PickableMenuItem";
            Size = new Size(500, 37);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblPrice;
        private Label lblItemName;
        private Label lblCount;
        private Button btnAdd;
        private Button btnRemove;
    }
}
