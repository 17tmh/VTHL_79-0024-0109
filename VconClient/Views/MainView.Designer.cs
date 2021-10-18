
namespace VconClient.Views
{
    partial class MainView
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
            this.receiveBox = new System.Windows.Forms.TextBox();
            this.connectButton = new System.Windows.Forms.Button();
            this.disconnectButton = new System.Windows.Forms.Button();
            this.infoButton = new System.Windows.Forms.Button();
            this.clearReceiveBoxButton = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.sendButton = new System.Windows.Forms.Button();
            this.sendBox = new System.Windows.Forms.TextBox();
            this.loadControlAndStatusRequestButton = new System.Windows.Forms.Button();
            this.inputTextBox = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.clearSendBoxButton = new System.Windows.Forms.Button();
            this.loadObjectSubscribeButton = new System.Windows.Forms.Button();
            this.loadUnsubscribeRequestButton = new System.Windows.Forms.Button();
            this.loadObjectRequestButton = new System.Windows.Forms.Button();
            this.label4 = new System.Windows.Forms.Label();
            this.receiveDataBox = new System.Windows.Forms.TextBox();
            this.loadBitRequestButton = new System.Windows.Forms.Button();
            this.loadBitSubscribeRequestButton = new System.Windows.Forms.Button();
            this.loadMeasurementRequestButton = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // receiveBox
            // 
            this.receiveBox.Location = new System.Drawing.Point(497, 71);
            this.receiveBox.Multiline = true;
            this.receiveBox.Name = "receiveBox";
            this.receiveBox.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.receiveBox.Size = new System.Drawing.Size(379, 545);
            this.receiveBox.TabIndex = 0;
            // 
            // connectButton
            // 
            this.connectButton.Location = new System.Drawing.Point(155, 12);
            this.connectButton.Name = "connectButton";
            this.connectButton.Size = new System.Drawing.Size(95, 23);
            this.connectButton.TabIndex = 1;
            this.connectButton.Text = "Connect";
            this.connectButton.UseVisualStyleBackColor = true;
            this.connectButton.Click += new System.EventHandler(this.connectButton_Click);
            // 
            // disconnectButton
            // 
            this.disconnectButton.Location = new System.Drawing.Point(256, 12);
            this.disconnectButton.Name = "disconnectButton";
            this.disconnectButton.Size = new System.Drawing.Size(95, 23);
            this.disconnectButton.TabIndex = 2;
            this.disconnectButton.Text = "Disconnect";
            this.disconnectButton.UseVisualStyleBackColor = true;
            this.disconnectButton.Click += new System.EventHandler(this.disconnectButton_Click);
            // 
            // infoButton
            // 
            this.infoButton.Location = new System.Drawing.Point(1306, 8);
            this.infoButton.Name = "infoButton";
            this.infoButton.Size = new System.Drawing.Size(95, 23);
            this.infoButton.TabIndex = 4;
            this.infoButton.Text = "Info";
            this.infoButton.UseVisualStyleBackColor = true;
            this.infoButton.Click += new System.EventHandler(this.infoButton_Click);
            // 
            // clearReceiveBoxButton
            // 
            this.clearReceiveBoxButton.Location = new System.Drawing.Point(304, 100);
            this.clearReceiveBoxButton.Name = "clearReceiveBoxButton";
            this.clearReceiveBoxButton.Size = new System.Drawing.Size(187, 23);
            this.clearReceiveBoxButton.TabIndex = 5;
            this.clearReceiveBoxButton.Text = "Clear >>>";
            this.clearReceiveBoxButton.UseVisualStyleBackColor = true;
            this.clearReceiveBoxButton.Click += new System.EventHandler(this.clearReceiveBoxButton_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(12, 16);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(137, 15);
            this.label1.TabIndex = 6;
            this.label1.Text = "RabbitMQ / MessageBus";
            // 
            // sendButton
            // 
            this.sendButton.Font = new System.Drawing.Font("Segoe UI", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.sendButton.Location = new System.Drawing.Point(304, 233);
            this.sendButton.Name = "sendButton";
            this.sendButton.Size = new System.Drawing.Size(187, 57);
            this.sendButton.TabIndex = 7;
            this.sendButton.Text = "Send";
            this.sendButton.UseVisualStyleBackColor = true;
            this.sendButton.Click += new System.EventHandler(this.sendButton_Click);
            // 
            // sendBox
            // 
            this.sendBox.Location = new System.Drawing.Point(12, 70);
            this.sendBox.Multiline = true;
            this.sendBox.Name = "sendBox";
            this.sendBox.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.sendBox.Size = new System.Drawing.Size(286, 516);
            this.sendBox.TabIndex = 8;
            // 
            // loadControlAndStatusRequestButton
            // 
            this.loadControlAndStatusRequestButton.Location = new System.Drawing.Point(304, 419);
            this.loadControlAndStatusRequestButton.Name = "loadControlAndStatusRequestButton";
            this.loadControlAndStatusRequestButton.Size = new System.Drawing.Size(187, 23);
            this.loadControlAndStatusRequestButton.TabIndex = 9;
            this.loadControlAndStatusRequestButton.Text = "ControlAndStatusRequest";
            this.loadControlAndStatusRequestButton.UseVisualStyleBackColor = true;
            this.loadControlAndStatusRequestButton.Click += new System.EventHandler(this.loadControlAndStatusRequestButton_Click);
            // 
            // inputTextBox
            // 
            this.inputTextBox.Location = new System.Drawing.Point(12, 592);
            this.inputTextBox.Name = "inputTextBox";
            this.inputTextBox.Size = new System.Drawing.Size(286, 23);
            this.inputTextBox.TabIndex = 10;
            this.inputTextBox.Text = "wrw 0x2000 0 1";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(12, 49);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(33, 15);
            this.label2.TabIndex = 11;
            this.label2.Text = "Send";
            // 
            // clearSendBoxButton
            // 
            this.clearSendBoxButton.Location = new System.Drawing.Point(304, 71);
            this.clearSendBoxButton.Name = "clearSendBoxButton";
            this.clearSendBoxButton.Size = new System.Drawing.Size(187, 23);
            this.clearSendBoxButton.TabIndex = 13;
            this.clearSendBoxButton.Text = "<<< Clear";
            this.clearSendBoxButton.UseVisualStyleBackColor = true;
            this.clearSendBoxButton.Click += new System.EventHandler(this.clearSendBoxButton_Click);
            // 
            // loadObjectSubscribeButton
            // 
            this.loadObjectSubscribeButton.Location = new System.Drawing.Point(304, 477);
            this.loadObjectSubscribeButton.Name = "loadObjectSubscribeButton";
            this.loadObjectSubscribeButton.Size = new System.Drawing.Size(187, 23);
            this.loadObjectSubscribeButton.TabIndex = 14;
            this.loadObjectSubscribeButton.Text = "ObjectSubscribeRequest";
            this.loadObjectSubscribeButton.UseVisualStyleBackColor = true;
            this.loadObjectSubscribeButton.Click += new System.EventHandler(this.loadSubscribeButton_Click);
            // 
            // loadUnsubscribeRequestButton
            // 
            this.loadUnsubscribeRequestButton.Location = new System.Drawing.Point(304, 564);
            this.loadUnsubscribeRequestButton.Name = "loadUnsubscribeRequestButton";
            this.loadUnsubscribeRequestButton.Size = new System.Drawing.Size(187, 23);
            this.loadUnsubscribeRequestButton.TabIndex = 15;
            this.loadUnsubscribeRequestButton.Text = "UnsubscribeRequest";
            this.loadUnsubscribeRequestButton.UseVisualStyleBackColor = true;
            this.loadUnsubscribeRequestButton.Click += new System.EventHandler(this.loadUnsubscribeButton_Click);
            // 
            // loadObjectRequestButton
            // 
            this.loadObjectRequestButton.Location = new System.Drawing.Point(304, 448);
            this.loadObjectRequestButton.Name = "loadObjectRequestButton";
            this.loadObjectRequestButton.Size = new System.Drawing.Size(187, 23);
            this.loadObjectRequestButton.TabIndex = 16;
            this.loadObjectRequestButton.Text = "ObjectRequest";
            this.loadObjectRequestButton.UseVisualStyleBackColor = true;
            this.loadObjectRequestButton.Click += new System.EventHandler(this.loadDirectRequestButton_Click);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(304, 394);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(82, 15);
            this.label4.TabIndex = 18;
            this.label4.Text = "Load Message";
            // 
            // receiveDataBox
            // 
            this.receiveDataBox.Location = new System.Drawing.Point(882, 70);
            this.receiveDataBox.Multiline = true;
            this.receiveDataBox.Name = "receiveDataBox";
            this.receiveDataBox.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.receiveDataBox.Size = new System.Drawing.Size(519, 545);
            this.receiveDataBox.TabIndex = 19;
            // 
            // loadBitRequestButton
            // 
            this.loadBitRequestButton.Location = new System.Drawing.Point(304, 506);
            this.loadBitRequestButton.Name = "loadBitRequestButton";
            this.loadBitRequestButton.Size = new System.Drawing.Size(187, 23);
            this.loadBitRequestButton.TabIndex = 20;
            this.loadBitRequestButton.Text = "BitRequest";
            this.loadBitRequestButton.UseVisualStyleBackColor = true;
            this.loadBitRequestButton.Click += new System.EventHandler(this.loadBitRequestButton_Click);
            // 
            // loadBitSubscribeRequestButton
            // 
            this.loadBitSubscribeRequestButton.Location = new System.Drawing.Point(304, 535);
            this.loadBitSubscribeRequestButton.Name = "loadBitSubscribeRequestButton";
            this.loadBitSubscribeRequestButton.Size = new System.Drawing.Size(187, 23);
            this.loadBitSubscribeRequestButton.TabIndex = 21;
            this.loadBitSubscribeRequestButton.Text = "BitSubscribeRequest";
            this.loadBitSubscribeRequestButton.UseVisualStyleBackColor = true;
            this.loadBitSubscribeRequestButton.Click += new System.EventHandler(this.loadBitSubscribeRequestButton_Click);
            // 
            // loadMeasurementRequestButton
            // 
            this.loadMeasurementRequestButton.Location = new System.Drawing.Point(304, 593);
            this.loadMeasurementRequestButton.Name = "loadMeasurementRequestButton";
            this.loadMeasurementRequestButton.Size = new System.Drawing.Size(187, 23);
            this.loadMeasurementRequestButton.TabIndex = 22;
            this.loadMeasurementRequestButton.Text = "MeasurementRequest";
            this.loadMeasurementRequestButton.UseVisualStyleBackColor = true;
            this.loadMeasurementRequestButton.Click += new System.EventHandler(this.loadMeasurementRequestButton_Click);
            // 
            // MainView
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1417, 627);
            this.Controls.Add(this.loadMeasurementRequestButton);
            this.Controls.Add(this.loadBitSubscribeRequestButton);
            this.Controls.Add(this.loadBitRequestButton);
            this.Controls.Add(this.receiveDataBox);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.loadObjectRequestButton);
            this.Controls.Add(this.loadUnsubscribeRequestButton);
            this.Controls.Add(this.loadObjectSubscribeButton);
            this.Controls.Add(this.clearSendBoxButton);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.inputTextBox);
            this.Controls.Add(this.loadControlAndStatusRequestButton);
            this.Controls.Add(this.sendBox);
            this.Controls.Add(this.sendButton);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.clearReceiveBoxButton);
            this.Controls.Add(this.infoButton);
            this.Controls.Add(this.disconnectButton);
            this.Controls.Add(this.connectButton);
            this.Controls.Add(this.receiveBox);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "MainView";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "VCON Test Client";
            this.Shown += new System.EventHandler(this.MainView_Shown);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox receiveBox;
        private System.Windows.Forms.Button connectButton;
        private System.Windows.Forms.Button disconnectButton;
        private System.Windows.Forms.Button infoButton;
        private System.Windows.Forms.Button clearReceiveBoxButton;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button sendButton;
        private System.Windows.Forms.TextBox sendBox;
        private System.Windows.Forms.Button loadControlAndStatusRequestButton;
        private System.Windows.Forms.TextBox inputTextBox;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button clearSendBoxButton;
        private System.Windows.Forms.Button loadObjectSubscribeButton;
        private System.Windows.Forms.Button loadUnsubscribeRequestButton;
        private System.Windows.Forms.Button loadObjectRequestButton;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox receiveDataBox;
        private System.Windows.Forms.Button loadBitRequestButton;
        private System.Windows.Forms.Button loadBitSubscribeRequestButton;
        private System.Windows.Forms.Button loadMeasurementRequestButton;
    }
}

