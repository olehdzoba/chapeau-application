namespace ChapeauUI
{
    partial class KitchenReadyButtonControl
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
            btnReadyToServe = new Button();
            SuspendLayout();
            // 
            // btnReadyToServe
            // 
            btnReadyToServe.BackColor = SystemColors.ControlDark;
            btnReadyToServe.Location = new Point(0, 0);
            btnReadyToServe.Name = "btnReadyToServe";
            btnReadyToServe.Size = new Size(107, 27);
            btnReadyToServe.TabIndex = 0;
            btnReadyToServe.Text = "Ready to Serve";
            btnReadyToServe.UseVisualStyleBackColor = false;
            // 
            // KitchenReadyButtonControl
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(btnReadyToServe);
            Name = "KitchenReadyButtonControl";
            Size = new Size(107, 27);
            ResumeLayout(false);
        }

        #endregion

        private Button btnReadyToServe;
    }
}
