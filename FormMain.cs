using System;
using System.Windows.Forms;
using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;

namespace MailTest
{
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();
        }

        private void btnSend_Click(object sender, EventArgs e)
        {
            if (!ValidateInput(out string server, out int port, out MailboxAddress from, out MailboxAddress to, out string username, out string password))
                return;             

            try
            {
                var message = new MimeMessage();
                message.From.Add(from);
                message.To.Add(to);
                message.Subject = "Test email";
                message.Body = new TextPart("plain") { Text = "This is a test email." };

                using (var client = new SmtpClient())
                {
                    client.Timeout = 10000;

                    SecureSocketOptions socketOptions;
                    if (rbSsl.Checked)
                        socketOptions = SecureSocketOptions.SslOnConnect;
                    else if (rbStartTls.Checked)
                        socketOptions = SecureSocketOptions.StartTls;
                    else
                        socketOptions = SecureSocketOptions.None;

                    client.Connect(server, port, socketOptions);

                    client.Connect(server, port, socketOptions);

                    if (cbAuthentication.Checked)
                        client.Authenticate(username, password);                    

                    client.Send(message);
                    client.Disconnect(true);
                }

                MessageBox.Show("Email sent successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to send email: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private bool ValidateInput(out string server, out int port, out MailboxAddress from,
                                    out MailboxAddress to, out string username, out string password)
        {
            server = tbServer.Text.Trim();
            port = 0;
            from = null;
            to = null;
            username = tbUsername.Text.Trim();
            password = tbPassword.Text;

            string fromText = tbSender.Text.Trim();
            string toText = tbRecipient.Text.Trim();
            string portText = tbPort.Text.Trim();

            if (string.IsNullOrWhiteSpace(fromText))
                return Fail("Please enter a sender address.", tbSender);

            if (!MailboxAddress.TryParse(fromText, out from))
                return Fail("Sender is not a valid email address.", tbSender);

            if (string.IsNullOrWhiteSpace(toText))
                return Fail("Please enter a recipient address.", tbRecipient);

            if (!MailboxAddress.TryParse(toText, out to))
                return Fail("Recipient is not a valid email address.", tbRecipient);

            if (string.IsNullOrWhiteSpace(server))
                return Fail("Please enter a server.", tbServer);

            if (!int.TryParse(portText, out port) || port < 1 || port > 65535)
                return Fail("Please enter a valid port (1–65535).", tbPort);

            if (cbAuthentication.Checked)
            {
                if (string.IsNullOrWhiteSpace(username))
                    return Fail("Please enter a username.", tbUsername);

                if (string.IsNullOrEmpty(password))
                    return Fail("Please enter a password.", tbPassword);
            }

            return true;
        }

        private bool Fail(string message, Control control)
        {
            MessageBox.Show(message, "Validation error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            control.Focus();
            return false;
        }

        private void cbAuthentication_CheckedChanged(object sender, EventArgs e)
        {
            tbUsername.Enabled = cbAuthentication.Checked;
            tbPassword.Enabled = cbAuthentication.Checked;
        }
    }
}