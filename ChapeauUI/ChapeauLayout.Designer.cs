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
            menuStrip1.Padding = new Padding(5, 2, 0, 2);
            menuStrip1.Size = new Size(976, 24);
            menuStrip1.TabIndex = 0;
            menuStrip1.Text = "menuStrip1";
            // 
            // logInToolStripMenuItem
            // 
            logInToolStripMenuItem.Name = "logInToolStripMenuItem";
            logInToolStripMenuItem.Size = new Size(52, 20);
            logInToolStripMenuItem.Text = "Log in";
            logInToolStripMenuItem.Click += logInToolStripMenuItem_Click;
            // 
            // seatingGuestsToolStripMenuItem
            // 
            seatingGuestsToolStripMenuItem.Name = "seatingGuestsToolStripMenuItem";
            seatingGuestsToolStripMenuItem.Size = new Size(95, 20);
            seatingGuestsToolStripMenuItem.Text = "Seating guests";
            seatingGuestsToolStripMenuItem.Click += seatingGuestsToolStripMenuItem_Click;
            // 
            // takingOrdersToolStripMenuItem
            // 
            takingOrdersToolStripMenuItem.Name = "takingOrdersToolStripMenuItem";
            takingOrdersToolStripMenuItem.Size = new Size(89, 20);
            takingOrdersToolStripMenuItem.Text = "Taking orders";
            takingOrdersToolStripMenuItem.Click += takingOrdersToolStripMenuItem_Click;
            // 
            // kitchenViewToolStripMenuItem
            // 
            kitchenViewToolStripMenuItem.Name = "kitchenViewToolStripMenuItem";
            kitchenViewToolStripMenuItem.Size = new Size(86, 20);
            kitchenViewToolStripMenuItem.Text = "Kitchen view";
            kitchenViewToolStripMenuItem.Click += kitchenViewToolStripMenuItem_Click;
            // 
            // barViewToolStripMenuItem
            // 
            barViewToolStripMenuItem.Name = "barViewToolStripMenuItem";
            barViewToolStripMenuItem.Size = new Size(63, 20);
            barViewToolStripMenuItem.Text = "Bar view";
            barViewToolStripMenuItem.Click += barViewToolStripMenuItem_Click;
            // 
            // payingTheBillToolStripMenuItem
            // 
            payingTheBillToolStripMenuItem.Name = "payingTheBillToolStripMenuItem";
            payingTheBillToolStripMenuItem.Size = new Size(94, 20);
            payingTheBillToolStripMenuItem.Text = "Paying the bill";
            // 
            // logOutToolStripMenuItem
            // 
            logOutToolStripMenuItem.Name = "logOutToolStripMenuItem";
            logOutToolStripMenuItem.Size = new Size(60, 20);
            logOutToolStripMenuItem.Text = "Log out";
            // 
            // ChapeauLayout
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(976, 540);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            Margin = new Padding(3, 2, 3, 2);
            Name = "ChapeauLayout";
            Text = "Chapeau Ordering System";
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