namespace ChapeauUI
{
    partial class ChapeauForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.logInToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.seatingGuestsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.takingOrdersToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.kitchenViewToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.barViewToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.payingTheBillToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.logOutToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.menuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // menuStrip1
            // 
            this.menuStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.logInToolStripMenuItem,
            this.seatingGuestsToolStripMenuItem,
            this.takingOrdersToolStripMenuItem,
            this.kitchenViewToolStripMenuItem,
            this.barViewToolStripMenuItem,
            this.payingTheBillToolStripMenuItem,
            this.logOutToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(1115, 28);
            this.menuStrip1.TabIndex = 0;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // logInToolStripMenuItem
            // 
            this.logInToolStripMenuItem.Name = "logInToolStripMenuItem";
            this.logInToolStripMenuItem.Size = new System.Drawing.Size(64, 24);
            this.logInToolStripMenuItem.Text = "Log in";
            // 
            // seatingGuestsToolStripMenuItem
            // 
            this.seatingGuestsToolStripMenuItem.Name = "seatingGuestsToolStripMenuItem";
            this.seatingGuestsToolStripMenuItem.Size = new System.Drawing.Size(119, 24);
            this.seatingGuestsToolStripMenuItem.Text = "Seating guests";
            // 
            // takingOrdersToolStripMenuItem
            // 
            this.takingOrdersToolStripMenuItem.Name = "takingOrdersToolStripMenuItem";
            this.takingOrdersToolStripMenuItem.Size = new System.Drawing.Size(111, 24);
            this.takingOrdersToolStripMenuItem.Text = "Taking orders";
            this.takingOrdersToolStripMenuItem.Click += new System.EventHandler(this.takingOrdersToolStripMenuItem_Click);
            // 
            // kitchenViewToolStripMenuItem
            // 
            this.kitchenViewToolStripMenuItem.Name = "kitchenViewToolStripMenuItem";
            this.kitchenViewToolStripMenuItem.Size = new System.Drawing.Size(106, 24);
            this.kitchenViewToolStripMenuItem.Text = "Kitchen view";
            // 
            // barViewToolStripMenuItem
            // 
            this.barViewToolStripMenuItem.Name = "barViewToolStripMenuItem";
            this.barViewToolStripMenuItem.Size = new System.Drawing.Size(79, 24);
            this.barViewToolStripMenuItem.Text = "Bar view";
            // 
            // payingTheBillToolStripMenuItem
            // 
            this.payingTheBillToolStripMenuItem.Name = "payingTheBillToolStripMenuItem";
            this.payingTheBillToolStripMenuItem.Size = new System.Drawing.Size(116, 24);
            this.payingTheBillToolStripMenuItem.Text = "Paying the bill";
            // 
            // logOutToolStripMenuItem
            // 
            this.logOutToolStripMenuItem.Name = "logOutToolStripMenuItem";
            this.logOutToolStripMenuItem.Size = new System.Drawing.Size(74, 24);
            this.logOutToolStripMenuItem.Text = "Log out";
            // 
            // ChapeauForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1115, 720);
            this.Controls.Add(this.menuStrip1);
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "ChapeauForm";
            this.Text = "Chapeau Ordering System";
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private MenuStrip menuStrip1;
        private ToolStripMenuItem logInToolStripMenuItem;
        private ToolStripMenuItem seatingGuestsToolStripMenuItem;
        private ToolStripMenuItem takingOrdersToolStripMenuItem;
        private ToolStripMenuItem kitchenViewToolStripMenuItem;
        private ToolStripMenuItem barViewToolStripMenuItem;
        private ToolStripMenuItem payingTheBillToolStripMenuItem;
        private ToolStripMenuItem logOutToolStripMenuItem;
    }
}