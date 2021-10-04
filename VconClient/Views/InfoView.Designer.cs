
namespace VconClient.Views
{
    partial class InfoView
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

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.info1Label = new System.Windows.Forms.Label();
            this.info2Label = new System.Windows.Forms.Label();
            this.info3Label = new System.Windows.Forms.Label();
            this.closeButton = new System.Windows.Forms.Button();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.info4Label = new System.Windows.Forms.Label();
            this.info5Label = new System.Windows.Forms.Label();
            this.info6Label = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // info1Label
            // 
            this.info1Label.Cursor = System.Windows.Forms.Cursors.Default;
            this.info1Label.Location = new System.Drawing.Point(27, 105);
            this.info1Label.Name = "info1Label";
            this.info1Label.Size = new System.Drawing.Size(264, 19);
            this.info1Label.TabIndex = 1;
            this.info1Label.Text = "info1";
            this.info1Label.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // info2Label
            // 
            this.info2Label.Location = new System.Drawing.Point(27, 130);
            this.info2Label.Name = "info2Label";
            this.info2Label.Size = new System.Drawing.Size(264, 19);
            this.info2Label.TabIndex = 2;
            this.info2Label.Text = "info2";
            this.info2Label.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // info3Label
            // 
            this.info3Label.Location = new System.Drawing.Point(27, 155);
            this.info3Label.Name = "info3Label";
            this.info3Label.Size = new System.Drawing.Size(264, 19);
            this.info3Label.TabIndex = 3;
            this.info3Label.Text = "info3";
            this.info3Label.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // closeButton
            // 
            this.closeButton.Location = new System.Drawing.Point(102, 268);
            this.closeButton.Name = "closeButton";
            this.closeButton.Size = new System.Drawing.Size(113, 23);
            this.closeButton.TabIndex = 4;
            this.closeButton.Text = "Close";
            this.closeButton.UseVisualStyleBackColor = true;
            this.closeButton.Click += new System.EventHandler(this.closeButton_Click);
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::VconClient.Properties.Resources.voith_logo;
            this.pictureBox1.Location = new System.Drawing.Point(27, 12);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(264, 72);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 5;
            this.pictureBox1.TabStop = false;
            // 
            // info4Label
            // 
            this.info4Label.Location = new System.Drawing.Point(27, 180);
            this.info4Label.Name = "info4Label";
            this.info4Label.Size = new System.Drawing.Size(264, 19);
            this.info4Label.TabIndex = 8;
            this.info4Label.Text = "info4";
            this.info4Label.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // info5Label
            // 
            this.info5Label.Location = new System.Drawing.Point(27, 205);
            this.info5Label.Name = "info5Label";
            this.info5Label.Size = new System.Drawing.Size(264, 19);
            this.info5Label.TabIndex = 9;
            this.info5Label.Text = "info5";
            this.info5Label.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // info6Label
            // 
            this.info6Label.Location = new System.Drawing.Point(27, 230);
            this.info6Label.Name = "info6Label";
            this.info6Label.Size = new System.Drawing.Size(264, 19);
            this.info6Label.TabIndex = 10;
            this.info6Label.Text = "info6";
            this.info6Label.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // InfoView
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(319, 303);
            this.Controls.Add(this.info6Label);
            this.Controls.Add(this.info5Label);
            this.Controls.Add(this.info4Label);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.closeButton);
            this.Controls.Add(this.info3Label);
            this.Controls.Add(this.info2Label);
            this.Controls.Add(this.info1Label);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "InfoView";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "VCON Test Client Info";
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Label info1Label;
        private System.Windows.Forms.Label info2Label;
        private System.Windows.Forms.Label info3Label;
        private System.Windows.Forms.Button closeButton;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label info4Label;
        private System.Windows.Forms.Label info5Label;
        private System.Windows.Forms.Label info6Label;
    }
}