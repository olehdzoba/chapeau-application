namespace ChapeauUI
{
    partial class ChapeauLayout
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
            menuStrip1 = new MenuStrip();
            logInToolStripMenuItem = new ToolStripMenuItem();
            seatingGuestsToolStripMenuItem = new ToolStripMenuItem();
            takingOrdersToolStripMenuItem = new ToolStripMenuItem();
            kitchenViewToolStripMenuItem = new ToolStripMenuItem();
            barViewToolStripMenuItem = new ToolStripMenuItem();
            payingTheBillToolStripMenuItem = new ToolStripMenuItem();
            logOutToolStripMenuItem = new ToolStripMenuItem();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.ImageScalingSize = new Size(20, 20);
            menuStrip1.Items.AddRange(new ToolStripItem[] { logInToolStripMenuItem, seatingGuestsToolStripMenuItem, takingOrdersToolStripMenuItem, kitchenViewToolStripMenuItem, barViewToolStripMenuItem, payingTheBillToolStripMenuItem, logOutToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Padding = new Padding(6, 3, 0, 3);
            menuStrip1.Size = new Size(1115, 30);
            menuStrip1.TabIndex = 0;
            menuStrip1.Text = "menuStrip1";
            // 
            // logInToolStripMenuItem
            // 
            logInToolStripMenuItem.Name = "logInToolStripMenuItem";
            logInToolStripMenuItem.Size = new Size(64, 24);
            logInToolStripMenuItem.Text = "Log in";
            logInToolStripMenuItem.Click += logInToolStripMenuItem_Click;
            // 
            // seatingGuestsToolStripMenuItem
            // 
            seatingGuestsToolStripMenuItem.Name = "seatingGuestsToolStripMenuItem";
            seatingGuestsToolStripMenuItem.Size = new Size(119, 24);
            seatingGuestsToolStripMenuItem.Text = "Seating guests";
            seatingGuestsToolStripMenuItem.Click += seatingGuestsToolStripMenuItem_Click;
            // 
            // takingOrdersToolStripMenuItem
            // 
            takingOrdersToolStripMenuItem.Name = "takingOrdersToolStripMenuItem";
            takingOrdersToolStripMenuItem.Size = new Size(111, 24);
            takingOrdersToolStripMenuItem.Text = "Taking orders";
            takingOrdersToolStripMenuItem.Click += takingOrdersToolStripMenuItem_Click;
            // 
            // kitchenViewToolStripMenuItem
            // 
            kitchenViewToolStripMenuItem.Name = "kitchenViewToolStripMenuItem";
            kitchenViewToolStripMenuItem.Size = new Size(106, 24);
            kitchenViewToolStripMenuItem.Text = "Kitchen view";
            kitchenViewToolStripMenuItem.Click += kitchenViewToolStripMenuItem_Click;
            // 
            // barViewToolStripMenuItem
            // 
            barViewToolStripMenuItem.Name = "barViewToolStripMenuItem";
            barViewToolStripMenuItem.Size = new Size(79, 24);
            barViewToolStripMenuItem.Text = "Bar view";
            barViewToolStripMenuItem.Click += barViewToolStripMenuItem_Click;
            // 
            // payingTheBillToolStripMenuItem
            // 
            payingTheBillToolStripMenuItem.Name = "payingTheBillToolStripMenuItem";
            payingTheBillToolStripMenuItem.Size = new Size(116, 24);
            payingTheBillToolStripMenuItem.Text = "Paying the bill";
            payingTheBillToolStripMenuItem.Click += payingTheBillToolStripMenuItem_Click;
            // 
            // logOutToolStripMenuItem
            // 
            logOutToolStripMenuItem.Name = "logOutToolStripMenuItem";
            logOutToolStripMenuItem.Size = new Size(74, 24);
            logOutToolStripMenuItem.Text = "Log out";
            // 
            // ChapeauLayout
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1115, 720);
            Controls.Add(menuStrip1);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MainMenuStrip = menuStrip1;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "ChapeauLayout";
            Text = "Chapeau Ordering System";
            Load += ChapeauLayout_Load;
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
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