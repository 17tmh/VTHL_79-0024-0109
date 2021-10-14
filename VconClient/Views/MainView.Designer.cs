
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
            this.loadControlButton = new System.Windows.Forms.Button();
            this.directRequestInputTextBox = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.clearSendBoxButton = new System.Windows.Forms.Button();
            this.loadSubscribeButton = new System.Windows.Forms.Button();
            this.loadUnsubscribeButton = new System.Windows.Forms.Button();
            this.loadDirectRequestButton = new System.Windows.Forms.Button();
            this.subscribeInputTextBox = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.receiveDataBox = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // receiveBox
            // 
            this.receiveBox.Location = new System.Drawing.Point(550, 71);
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
            this.infoButton.Location = new System.Drawing.Point(1269, 8);
            this.infoButton.Name = "infoButton";
            this.infoButton.Size = new System.Drawing.Size(95, 23);
            this.infoButton.TabIndex = 4;
            this.infoButton.Text = "Info";
            this.infoButton.UseVisualStyleBackColor = true;
            this.infoButton.Click += new System.EventHandler(this.infoButton_Click);
            // 
            // clearReceiveBoxButton
            // 
            this.clearReceiveBoxButton.Location = new System.Drawing.Point(357, 99);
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
            this.sendButton.Location = new System.Drawing.Point(357, 273);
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
            this.sendBox.Size = new System.Drawing.Size(339, 487);
            this.sendBox.TabIndex = 8;
            // 
            // loadControlButton
            // 
            this.loadControlButton.Location = new System.Drawing.Point(357, 504);
            this.loadControlButton.Name = "loadControlButton";
            this.loadControlButton.Size = new System.Drawing.Size(187, 23);
            this.loadControlButton.TabIndex = 9;
            this.loadControlButton.Text = "Control";
            this.loadControlButton.UseVisualStyleBackColor = true;
            this.loadControlButton.Click += new System.EventHandler(this.loadControlButton_Click);
            // 
            // directRequestInputTextBox
            // 
            this.directRequestInputTextBox.Location = new System.Drawing.Point(12, 592);
            this.directRequestInputTextBox.Name = "directRequestInputTextBox";
            this.directRequestInputTextBox.Size = new System.Drawing.Size(339, 23);
            this.directRequestInputTextBox.TabIndex = 10;
            this.directRequestInputTextBox.Text = "wrw 0x2000 0 1";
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
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(550, 49);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(318, 15);
            this.label3.TabIndex = 12;
            this.label3.Text = "Receive (Status, SubscribeResponse, UnsubscribeResponse)";
            // 
            // clearSendBoxButton
            // 
            this.clearSendBoxButton.Location = new System.Drawing.Point(357, 70);
            this.clearSendBoxButton.Name = "clearSendBoxButton";
            this.clearSendBoxButton.Size = new System.Drawing.Size(187, 23);
            this.clearSendBoxButton.TabIndex = 13;
            this.clearSendBoxButton.Text = "<<< Clear";
            this.clearSendBoxButton.UseVisualStyleBackColor = true;
            this.clearSendBoxButton.Click += new System.EventHandler(this.clearSendBoxButton_Click);
            // 
            // loadSubscribeButton
            // 
            this.loadSubscribeButton.Location = new System.Drawing.Point(357, 562);
            this.loadSubscribeButton.Name = "loadSubscribeButton";
            this.loadSubscribeButton.Size = new System.Drawing.Size(187, 23);
            this.loadSubscribeButton.TabIndex = 14;
            this.loadSubscribeButton.Text = "Subscribe Request";
            this.loadSubscribeButton.UseVisualStyleBackColor = true;
            this.loadSubscribeButton.Click += new System.EventHandler(this.loadSubscribeButton_Click);
            // 
            // loadUnsubscribeButton
            // 
            this.loadUnsubscribeButton.Location = new System.Drawing.Point(357, 533);
            this.loadUnsubscribeButton.Name = "loadUnsubscribeButton";
            this.loadUnsubscribeButton.Size = new System.Drawing.Size(187, 23);
            this.loadUnsubscribeButton.TabIndex = 15;
            this.loadUnsubscribeButton.Text = "Unsubscribe Request";
            this.loadUnsubscribeButton.UseVisualStyleBackColor = true;
            this.loadUnsubscribeButton.Click += new System.EventHandler(this.loadUnsubscribeButton_Click);
            // 
            // loadDirectRequestButton
            // 
            this.loadDirectRequestButton.Location = new System.Drawing.Point(357, 591);
            this.loadDirectRequestButton.Name = "loadDirectRequestButton";
            this.loadDirectRequestButton.Size = new System.Drawing.Size(187, 23);
            this.loadDirectRequestButton.TabIndex = 16;
            this.loadDirectRequestButton.Text = "Direct Request";
            this.loadDirectRequestButton.UseVisualStyleBackColor = true;
            this.loadDirectRequestButton.Click += new System.EventHandler(this.loadDirectRequestButton_Click);
            // 
            // subscribeInputTextBox
            // 
            this.subscribeInputTextBox.Location = new System.Drawing.Point(12, 563);
            this.subscribeInputTextBox.Name = "subscribeInputTextBox";
            this.subscribeInputTextBox.Size = new System.Drawing.Size(339, 23);
            this.subscribeInputTextBox.TabIndex = 17;
            this.subscribeInputTextBox.Text = "rd 0x2000 0";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(410, 475);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(82, 15);
            this.label4.TabIndex = 18;
            this.label4.Text = "Load Message";
            // 
            // receiveDataBox
            // 
            this.receiveDataBox.Location = new System.Drawing.Point(935, 71);
            this.receiveDataBox.Multiline = true;
            this.receiveDataBox.Name = "receiveDataBox";
            this.receiveDataBox.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.receiveDataBox.Size = new System.Drawing.Size(429, 545);
            this.receiveDataBox.TabIndex = 19;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(935, 49);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(212, 15);
            this.label5.TabIndex = 20;
            this.label5.Text = "Receive (DirectResponse, PeriodicData)";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(550, 34);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(132, 15);
            this.label6.TabIndex = 21;
            this.label6.Text = "VCON Test Client Status";
            // 
            // MainView
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1376, 627);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.receiveDataBox);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.subscribeInputTextBox);
            this.Controls.Add(this.loadDirectRequestButton);
            this.Controls.Add(this.loadUnsubscribeButton);
            this.Controls.Add(this.loadSubscribeButton);
            this.Controls.Add(this.clearSendBoxButton);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.directRequestInputTextBox);
            this.Controls.Add(this.loadControlButton);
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
            this.Load += new System.EventHandler(this.MainView_Load);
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
        private System.Windows.Forms.Button loadControlButton;
        private System.Windows.Forms.TextBox directRequestInputTextBox;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button clearSendBoxButton;
        private System.Windows.Forms.Button loadSubscribeButton;
        private System.Windows.Forms.Button loadUnsubscribeButton;
        private System.Windows.Forms.Button loadDirectRequestButton;
        private System.Windows.Forms.TextBox subscribeInputTextBox;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox receiveDataBox;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
    }
}

