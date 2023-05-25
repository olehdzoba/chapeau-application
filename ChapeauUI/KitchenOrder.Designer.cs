namespace ChapeauUI
{
    partial class KitchenOrder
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
            flowOrder = new FlowLayoutPanel();
            SuspendLayout();
            // 
            // flowOrder
            // 
            flowOrder.Location = new Point(3, 3);
            flowOrder.Name = "flowOrder";
            flowOrder.Size = new Size(208, 500);
            flowOrder.TabIndex = 0;
            // 
            // KitchenOrder
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(flowOrder);
            Name = "KitchenOrder";
            Size = new Size(214, 506);
            ResumeLayout(false);
        }

        #endregion

        private FlowLayoutPanel flowOrder;
    }
}
