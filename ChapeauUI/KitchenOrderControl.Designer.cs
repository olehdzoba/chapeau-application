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
            flowOrderItems = new FlowLayoutPanel();
            btnStart = new Button();
            btnReadyToServe = new Button();
            flowOrder.SuspendLayout();
            SuspendLayout();
            // 
            // flowOrder
            // 
            flowOrder.Controls.Add(lblOrderNumber);
            flowOrder.Controls.Add(lblTableInfo);
            flowOrder.Controls.Add(flowOrderItems);
            flowOrder.Controls.Add(btnStart);
            flowOrder.Controls.Add(btnReadyToServe);
            flowOrder.Location = new Point(6, 6);
            flowOrder.Margin = new Padding(6);
            flowOrder.Name = "flowOrder";
            flowOrder.Size = new Size(404, 932);
            flowOrder.TabIndex = 0;
            // 
            // lblOrderNumber
            // 
            lblOrderNumber.Location = new Point(6, 6);
            lblOrderNumber.Margin = new Padding(6);
            lblOrderNumber.Name = "lblOrderNumber";
            lblOrderNumber.Size = new Size(371, 32);
            lblOrderNumber.TabIndex = 0;
            lblOrderNumber.Text = "[OrderNumber]";
            // 
            // lblTableInfo
            // 
            lblTableInfo.Location = new Point(6, 50);
            lblTableInfo.Margin = new Padding(6);
            lblTableInfo.Name = "lblTableInfo";
            lblTableInfo.Size = new Size(371, 32);
            lblTableInfo.TabIndex = 1;
            lblTableInfo.Text = "[TableNo:WaiterInfo] ";
            // 
            // flowOrderItems
            // 
            flowOrderItems.AutoScroll = true;
            flowOrderItems.Location = new Point(6, 94);
            flowOrderItems.Margin = new Padding(6);
            flowOrderItems.Name = "flowOrderItems";
            flowOrderItems.Size = new Size(385, 739);
            flowOrderItems.TabIndex = 5;
            // 
            // btnStart
            // 
            btnStart.BackColor = SystemColors.MenuHighlight;
            btnStart.Location = new Point(6, 845);
            btnStart.Margin = new Padding(6);
            btnStart.Name = "btnStart";
            btnStart.Size = new Size(182, 47);
            btnStart.TabIndex = 3;
            btnStart.Text = "Start";
            btnStart.UseVisualStyleBackColor = false;
            // 
            // btnReadyToServe
            // 
            btnReadyToServe.Location = new Point(200, 845);
            btnReadyToServe.Margin = new Padding(6);
            btnReadyToServe.Name = "btnReadyToServe";
            btnReadyToServe.Size = new Size(178, 47);
            btnReadyToServe.TabIndex = 4;
            btnReadyToServe.Text = "Ready";
            btnReadyToServe.UseVisualStyleBackColor = true;
            // 
            // KitchenOrderControl
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoSize = true;
            BorderStyle = BorderStyle.FixedSingle;
            Controls.Add(flowOrder);
            Margin = new Padding(6);
            Name = "KitchenOrderControl";
            Size = new Size(417, 945);
            flowOrder.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private FlowLayoutPanel flowOrder;
        private Label lblOrderNumber;
        private Label lblTableInfo;
        private Button btnStart;
        private Button btnReadyToServe;
        private FlowLayoutPanel flowOrderItems;
    }
}
