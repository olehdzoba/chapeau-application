namespace ChapeauUI
{
    partial class OrderCardControl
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
            lblOrderStatus = new Label();
            lblWaitingTime = new Label();
            flowOrderItems = new FlowLayoutPanel();
            btnStart = new Button();
            btnReadyToServe = new Button();
            flowOrder.SuspendLayout();
            SuspendLayout();
            // 
            // flowOrder
            // 
            flowOrder.Controls.Add(lblOrderStatus);
            flowOrder.Controls.Add(lblWaitingTime);
            flowOrder.Controls.Add(flowOrderItems);
            flowOrder.Controls.Add(btnStart);
            flowOrder.Controls.Add(btnReadyToServe);
            flowOrder.Location = new Point(3, 4);
            flowOrder.Margin = new Padding(3, 4, 3, 4);
            flowOrder.Name = "flowOrder";
            flowOrder.Size = new Size(249, 583);
            flowOrder.TabIndex = 0;
            // 
            // lblOrderStatus
            // 
            lblOrderStatus.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point);
            lblOrderStatus.Location = new Point(3, 4);
            lblOrderStatus.Margin = new Padding(3, 4, 3, 4);
            lblOrderStatus.Name = "lblOrderStatus";
            lblOrderStatus.Size = new Size(229, 28);
            lblOrderStatus.TabIndex = 0;
            lblOrderStatus.Text = "[OrderStatus]";
            // 
            // lblWaitingTime
            // 
            lblWaitingTime.Location = new Point(3, 40);
            lblWaitingTime.Margin = new Padding(3, 4, 3, 4);
            lblWaitingTime.Name = "lblWaitingTime";
            lblWaitingTime.Size = new Size(237, 20);
            lblWaitingTime.TabIndex = 6;
            lblWaitingTime.Text = "[WaitingTime]";
            // 
            // flowOrderItems
            // 
            flowOrderItems.AutoScroll = true;
            flowOrderItems.Location = new Point(3, 68);
            flowOrderItems.Margin = new Padding(3, 4, 3, 4);
            flowOrderItems.Name = "flowOrderItems";
            flowOrderItems.Size = new Size(237, 480);
            flowOrderItems.TabIndex = 5;
            // 
            // btnStart
            // 
            btnStart.BackColor = SystemColors.MenuHighlight;
            btnStart.Location = new Point(3, 556);
            btnStart.Margin = new Padding(3, 4, 3, 4);
            btnStart.Name = "btnStart";
            btnStart.Size = new Size(112, 29);
            btnStart.TabIndex = 3;
            btnStart.Text = "Start";
            btnStart.UseVisualStyleBackColor = false;
            btnStart.Click += BtnStart_Click;
            // 
            // btnReadyToServe
            // 
            btnReadyToServe.Location = new Point(121, 556);
            btnReadyToServe.Margin = new Padding(3, 4, 3, 4);
            btnReadyToServe.Name = "btnReadyToServe";
            btnReadyToServe.Size = new Size(110, 29);
            btnReadyToServe.TabIndex = 4;
            btnReadyToServe.Text = "Ready";
            btnReadyToServe.UseVisualStyleBackColor = true;
            btnReadyToServe.Click += BtnReadyToServe_Click;
            // 
            // OrderCardControl
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoSize = true;
            BorderStyle = BorderStyle.FixedSingle;
            Controls.Add(flowOrder);
            Margin = new Padding(3, 4, 3, 4);
            Name = "OrderCardControl";
            Size = new Size(257, 591);
            Load += OrderCardControl_Load;
            flowOrder.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private FlowLayoutPanel flowOrder;
        private Label lblOrderStatus;
        private Button btnStart;
        private Button btnReadyToServe;
        private FlowLayoutPanel flowOrderItems;
        private Label lblWaitingTime;
    }
}
