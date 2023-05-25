namespace ChapeauUI
{
    partial class KitchenOrderControl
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
            label1 = new Label();
            flowOrder.SuspendLayout();
            SuspendLayout();
            // 
            // flowOrder
            // 
            flowOrder.Controls.Add(label1);
            flowOrder.Location = new Point(3, 4);
            flowOrder.Margin = new Padding(3, 4, 3, 4);
            flowOrder.Name = "flowOrder";
            flowOrder.Size = new Size(238, 667);
            flowOrder.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(3, 0);
            label1.Name = "label1";
            label1.Size = new Size(50, 20);
            label1.TabIndex = 0;
            label1.Text = "label1";
            // 
            // KitchenOrder
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(flowOrder);
            Margin = new Padding(3, 4, 3, 4);
            Name = "KitchenOrder";
            Size = new Size(245, 675);
            flowOrder.ResumeLayout(false);
            flowOrder.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private FlowLayoutPanel flowOrder;
        private Label label1;
    }
}
