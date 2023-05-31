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
            lblOrderNumber = new Label();
            lblTableInfo = new Label();
            flowOrder.SuspendLayout();
            SuspendLayout();
            // 
            // flowOrder
            // 
            flowOrder.Controls.Add(lblOrderNumber);
            flowOrder.Controls.Add(lblTableInfo);
            flowOrder.Location = new Point(3, 3);
            flowOrder.Name = "flowOrder";
            flowOrder.Size = new Size(208, 500);
            flowOrder.TabIndex = 0;
            // 
            // lblOrderNumber
            // 
            lblOrderNumber.AutoSize = true;
            lblOrderNumber.Location = new Point(3, 3);
            lblOrderNumber.Margin = new Padding(3);
            lblOrderNumber.Name = "lblOrderNumber";
            lblOrderNumber.Size = new Size(89, 15);
            lblOrderNumber.TabIndex = 0;
            lblOrderNumber.Text = "[OrderNumber]";
            // 
            // lblTableInfo
            // 
            lblTableInfo.AutoSize = true;
            lblTableInfo.Location = new Point(38, 24);
            lblTableInfo.Margin = new Padding(38, 3, 3, 0);
            lblTableInfo.Name = "lblTableInfo";
            lblTableInfo.Size = new Size(119, 15);
            lblTableInfo.TabIndex = 1;
            lblTableInfo.Text = "[TableNo:WaiterInfo] ";
            // 
            // KitchenOrderControl
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(flowOrder);
            Name = "KitchenOrderControl";
            Size = new Size(214, 506);
            flowOrder.ResumeLayout(false);
            flowOrder.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private FlowLayoutPanel flowOrder;
        private Label lblOrderNumber;
        private Label lblTableInfo;
    }
}
