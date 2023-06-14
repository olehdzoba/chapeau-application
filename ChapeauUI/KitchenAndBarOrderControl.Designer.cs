namespace ChapeauUI
{
    partial class KitchenAndBarOrderControl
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
            lblWaitingTime = new Label();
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
            flowOrder.Controls.Add(lblWaitingTime);
            flowOrder.Controls.Add(flowOrderItems);
            flowOrder.Controls.Add(btnStart);
            flowOrder.Controls.Add(btnReadyToServe);
            flowOrder.Location = new Point(3, 3);
            flowOrder.Name = "flowOrder";
            flowOrder.Size = new Size(218, 437);
            flowOrder.TabIndex = 0;
            // 
            // lblOrderNumber
            // 
            lblOrderNumber.Location = new Point(3, 3);
            lblOrderNumber.Margin = new Padding(3);
            lblOrderNumber.Name = "lblOrderNumber";
            lblOrderNumber.Size = new Size(200, 15);
            lblOrderNumber.TabIndex = 0;
            lblOrderNumber.Text = "[OrderNumber]";
            // 
            // lblTableInfo
            // 
            lblTableInfo.Location = new Point(3, 24);
            lblTableInfo.Margin = new Padding(3);
            lblTableInfo.Name = "lblTableInfo";
            lblTableInfo.Size = new Size(98, 15);
            lblTableInfo.TabIndex = 1;
            lblTableInfo.Text = "[TableNo:WaiterInfo] ";
            // 
            // lblWaitingTime
            // 
            lblWaitingTime.Location = new Point(107, 24);
            lblWaitingTime.Margin = new Padding(3);
            lblWaitingTime.Name = "lblWaitingTime";
            lblWaitingTime.Size = new Size(82, 15);
            lblWaitingTime.TabIndex = 6;
            lblWaitingTime.Text = "[WaitingTime]";
            // 
            // flowOrderItems
            // 
            flowOrderItems.AutoScroll = true;
            flowOrderItems.Location = new Point(3, 45);
            flowOrderItems.Name = "flowOrderItems";
            flowOrderItems.Size = new Size(207, 360);
            flowOrderItems.TabIndex = 5;
            // 
            // btnStart
            // 
            btnStart.BackColor = SystemColors.MenuHighlight;
            btnStart.Location = new Point(3, 411);
            btnStart.Name = "btnStart";
            btnStart.Size = new Size(98, 22);
            btnStart.TabIndex = 3;
            btnStart.Text = "Start";
            btnStart.UseVisualStyleBackColor = false;
            // 
            // btnReadyToServe
            // 
            btnReadyToServe.Location = new Point(107, 411);
            btnReadyToServe.Name = "btnReadyToServe";
            btnReadyToServe.Size = new Size(96, 22);
            btnReadyToServe.TabIndex = 4;
            btnReadyToServe.Text = "Ready";
            btnReadyToServe.UseVisualStyleBackColor = true;
            // 
            // KitchenOrderControl
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoSize = true;
            BorderStyle = BorderStyle.FixedSingle;
            Controls.Add(flowOrder);
            Name = "KitchenOrderControl";
            Size = new Size(225, 443);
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
        private Label lblWaitingTime;
    }
}
