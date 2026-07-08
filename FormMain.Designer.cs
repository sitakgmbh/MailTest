namespace MailTest
{
    partial class FormMain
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
            this.tbSender = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.tbRecipient = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.tbServer = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.tbPort = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.tbUsername = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.tbPassword = new System.Windows.Forms.TextBox();
            this.btnSend = new System.Windows.Forms.Button();
            this.cbAuthentication = new System.Windows.Forms.CheckBox();
            this.rbNone = new System.Windows.Forms.RadioButton();
            this.rbSsl = new System.Windows.Forms.RadioButton();
            this.rbStartTls = new System.Windows.Forms.RadioButton();
            this.SuspendLayout();
            // 
            // tbSender
            // 
            this.tbSender.Location = new System.Drawing.Point(12, 25);
            this.tbSender.Name = "tbSender";
            this.tbSender.Size = new System.Drawing.Size(371, 20);
            this.tbSender.TabIndex = 0;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(10, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(41, 13);
            this.label1.TabIndex = 100;
            this.label1.Text = "Sender";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(10, 48);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(52, 13);
            this.label2.TabIndex = 101;
            this.label2.Text = "Recipient";
            // 
            // tbRecipient
            // 
            this.tbRecipient.Location = new System.Drawing.Point(12, 64);
            this.tbRecipient.Name = "tbRecipient";
            this.tbRecipient.Size = new System.Drawing.Size(371, 20);
            this.tbRecipient.TabIndex = 1;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(10, 107);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(38, 13);
            this.label3.TabIndex = 102;
            this.label3.Text = "Server";
            // 
            // tbServer
            // 
            this.tbServer.Location = new System.Drawing.Point(12, 123);
            this.tbServer.Name = "tbServer";
            this.tbServer.Size = new System.Drawing.Size(371, 20);
            this.tbServer.TabIndex = 2;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(10, 146);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(26, 13);
            this.label4.TabIndex = 103;
            this.label4.Text = "Port";
            // 
            // tbPort
            // 
            this.tbPort.Location = new System.Drawing.Point(12, 162);
            this.tbPort.Name = "tbPort";
            this.tbPort.Size = new System.Drawing.Size(371, 20);
            this.tbPort.TabIndex = 3;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(10, 292);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(55, 13);
            this.label5.TabIndex = 104;
            this.label5.Text = "Username";
            // 
            // tbUsername
            // 
            this.tbUsername.Enabled = false;
            this.tbUsername.Location = new System.Drawing.Point(12, 308);
            this.tbUsername.Name = "tbUsername";
            this.tbUsername.Size = new System.Drawing.Size(371, 20);
            this.tbUsername.TabIndex = 8;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(10, 331);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(53, 13);
            this.label6.TabIndex = 105;
            this.label6.Text = "Password";
            // 
            // tbPassword
            // 
            this.tbPassword.Enabled = false;
            this.tbPassword.Location = new System.Drawing.Point(12, 347);
            this.tbPassword.Name = "tbPassword";
            this.tbPassword.PasswordChar = '●';
            this.tbPassword.Size = new System.Drawing.Size(371, 20);
            this.tbPassword.TabIndex = 9;
            // 
            // btnSend
            // 
            this.btnSend.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSend.Location = new System.Drawing.Point(12, 395);
            this.btnSend.Name = "btnSend";
            this.btnSend.Size = new System.Drawing.Size(371, 25);
            this.btnSend.TabIndex = 10;
            this.btnSend.Text = "Send";
            this.btnSend.UseVisualStyleBackColor = true;
            this.btnSend.Click += new System.EventHandler(this.btnSend_Click);
            // 
            // cbAuthentication
            // 
            this.cbAuthentication.AutoSize = true;
            this.cbAuthentication.Location = new System.Drawing.Point(14, 267);
            this.cbAuthentication.Name = "cbAuthentication";
            this.cbAuthentication.Size = new System.Drawing.Size(94, 17);
            this.cbAuthentication.TabIndex = 7;
            this.cbAuthentication.Text = "Authentication";
            this.cbAuthentication.UseVisualStyleBackColor = true;
            this.cbAuthentication.CheckedChanged += new System.EventHandler(this.cbAuthentication_CheckedChanged);
            // 
            // rbNone
            // 
            this.rbNone.AutoSize = true;
            this.rbNone.Checked = true;
            this.rbNone.Location = new System.Drawing.Point(14, 188);
            this.rbNone.Name = "rbNone";
            this.rbNone.Size = new System.Drawing.Size(86, 17);
            this.rbNone.TabIndex = 4;
            this.rbNone.TabStop = true;
            this.rbNone.Text = "Unencrypted";
            this.rbNone.UseVisualStyleBackColor = true;
            // 
            // rbSsl
            // 
            this.rbSsl.AutoSize = true;
            this.rbSsl.Location = new System.Drawing.Point(14, 234);
            this.rbSsl.Name = "rbSsl";
            this.rbSsl.Size = new System.Drawing.Size(70, 17);
            this.rbSsl.TabIndex = 6;
            this.rbSsl.Text = "SSL/TLS";
            this.rbSsl.UseVisualStyleBackColor = true;
            // 
            // rbStartTls
            // 
            this.rbStartTls.AutoSize = true;
            this.rbStartTls.Location = new System.Drawing.Point(14, 211);
            this.rbStartTls.Name = "rbStartTls";
            this.rbStartTls.Size = new System.Drawing.Size(81, 17);
            this.rbStartTls.TabIndex = 5;
            this.rbStartTls.Text = "STARTTLS";
            this.rbStartTls.UseVisualStyleBackColor = true;
            // 
            // FormMain
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(400, 432);
            this.Controls.Add(this.rbStartTls);
            this.Controls.Add(this.rbSsl);
            this.Controls.Add(this.rbNone);
            this.Controls.Add(this.cbAuthentication);
            this.Controls.Add(this.btnSend);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.tbPassword);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.tbUsername);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.tbPort);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.tbServer);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.tbRecipient);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.tbSender);
            this.MaximizeBox = false;
            this.MaximumSize = new System.Drawing.Size(416, 471);
            this.MinimumSize = new System.Drawing.Size(416, 471);
            this.Name = "FormMain";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "MailTest";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox tbSender;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox tbRecipient;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox tbServer;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox tbPort;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox tbUsername;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox tbPassword;
        private System.Windows.Forms.Button btnSend;
        private System.Windows.Forms.CheckBox cbAuthentication;
        private System.Windows.Forms.RadioButton rbNone;
        private System.Windows.Forms.RadioButton rbSsl;
        private System.Windows.Forms.RadioButton rbStartTls;
    }
}

