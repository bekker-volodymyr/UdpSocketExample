namespace Client
{
    partial class Form1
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
            btnSend = new Button();
            lblMessage = new Label();
            lblServerIp = new Label();
            lblAnswer = new Label();
            lblServerPort = new Label();
            txtMessage = new TextBox();
            txtServerIP = new TextBox();
            txtAnswer = new TextBox();
            txtServerPort = new TextBox();
            SuspendLayout();
            // 
            // btnSend
            // 
            btnSend.Location = new Point(12, 100);
            btnSend.Name = "btnSend";
            btnSend.Size = new Size(338, 39);
            btnSend.TabIndex = 0;
            btnSend.Text = "Send";
            btnSend.UseVisualStyleBackColor = true;
            btnSend.Click += btnSend_Click;
            // 
            // lblMessage
            // 
            lblMessage.AutoSize = true;
            lblMessage.Location = new Point(12, 9);
            lblMessage.Name = "lblMessage";
            lblMessage.Size = new Size(56, 15);
            lblMessage.TabIndex = 1;
            lblMessage.Text = "Message:";
            // 
            // lblServerIp
            // 
            lblServerIp.AutoSize = true;
            lblServerIp.Location = new Point(12, 53);
            lblServerIp.Name = "lblServerIp";
            lblServerIp.Size = new Size(55, 15);
            lblServerIp.TabIndex = 2;
            lblServerIp.Text = "Server IP:";
            // 
            // lblAnswer
            // 
            lblAnswer.AutoSize = true;
            lblAnswer.Location = new Point(194, 9);
            lblAnswer.Name = "lblAnswer";
            lblAnswer.Size = new Size(49, 15);
            lblAnswer.TabIndex = 3;
            lblAnswer.Text = "Answer:";
            // 
            // lblServerPort
            // 
            lblServerPort.AutoSize = true;
            lblServerPort.Location = new Point(194, 53);
            lblServerPort.Name = "lblServerPort";
            lblServerPort.Size = new Size(67, 15);
            lblServerPort.TabIndex = 4;
            lblServerPort.Text = "Server port:";
            // 
            // txtMessage
            // 
            txtMessage.Location = new Point(12, 27);
            txtMessage.Name = "txtMessage";
            txtMessage.Size = new Size(174, 23);
            txtMessage.TabIndex = 5;
            // 
            // txtServerIP
            // 
            txtServerIP.Location = new Point(12, 71);
            txtServerIP.Name = "txtServerIP";
            txtServerIP.Size = new Size(174, 23);
            txtServerIP.TabIndex = 6;
            // 
            // txtAnswer
            // 
            txtAnswer.Location = new Point(194, 27);
            txtAnswer.Name = "txtAnswer";
            txtAnswer.ReadOnly = true;
            txtAnswer.Size = new Size(156, 23);
            txtAnswer.TabIndex = 7;
            // 
            // txtServerPort
            // 
            txtServerPort.Location = new Point(194, 71);
            txtServerPort.Name = "txtServerPort";
            txtServerPort.Size = new Size(156, 23);
            txtServerPort.TabIndex = 8;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(367, 151);
            Controls.Add(txtServerPort);
            Controls.Add(txtAnswer);
            Controls.Add(txtServerIP);
            Controls.Add(txtMessage);
            Controls.Add(lblServerPort);
            Controls.Add(lblAnswer);
            Controls.Add(lblServerIp);
            Controls.Add(lblMessage);
            Controls.Add(btnSend);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnSend;
        private Label lblMessage;
        private Label lblServerIp;
        private Label lblAnswer;
        private Label lblServerPort;
        private TextBox txtMessage;
        private TextBox txtServerIP;
        private TextBox txtAnswer;
        private TextBox txtServerPort;
    }
}
