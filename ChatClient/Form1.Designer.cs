#nullable enable
using System.Drawing;
using System.Windows.Forms;

namespace ChatClient
{
    partial class Form1
    {
        private System.ComponentModel.IContainer? components = null;

        private Label lblName = null!;
        private TextBox txtName = null!;
        private Label lblServerIP = null!;
        private TextBox txtServerIP = null!;
        private Button btnConnect = null!;
        private ListBox lstChat = null!;
        private TextBox txtMessage = null!;
        private Button btnSend = null!;
        private Label lblStatus = null!;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            lblName = new Label();
            txtName = new TextBox();
            lblServerIP = new Label();
            txtServerIP = new TextBox();
            btnConnect = new Button();
            lstChat = new ListBox();
            txtMessage = new TextBox();
            btnSend = new Button();
            lblStatus = new Label();

            SuspendLayout();

            // lblName
            lblName.AutoSize = true;
            lblName.Location = new Point(15, 18);
            lblName.Name = "lblName";
            lblName.Size = new Size(42, 15);
            lblName.Text = "Name:";

            // txtName
            txtName.Location = new Point(63, 15);
            txtName.Name = "txtName";
            txtName.PlaceholderText = "e.g. Sara";
            txtName.Size = new Size(135, 23);
            txtName.TabIndex = 0;

            // lblServerIP
            lblServerIP.AutoSize = true;
            lblServerIP.Location = new Point(210, 18);
            lblServerIP.Name = "lblServerIP";
            lblServerIP.Size = new Size(58, 15);
            lblServerIP.Text = "Server IP:";

            // txtServerIP
            txtServerIP.Location = new Point(274, 15);
            txtServerIP.Name = "txtServerIP";
            txtServerIP.Size = new Size(130, 23);
            txtServerIP.TabIndex = 1;
            txtServerIP.Text = "127.0.0.1";

            // btnConnect
            btnConnect.Location = new Point(416, 13);
            btnConnect.Name = "btnConnect";
            btnConnect.Size = new Size(109, 27);
            btnConnect.TabIndex = 2;
            btnConnect.Text = "Connect";
            btnConnect.UseVisualStyleBackColor = true;
            btnConnect.Click += btnConnect_Click;

            // lstChat
            lstChat.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            lstChat.FormattingEnabled = true;
            lstChat.HorizontalScrollbar = true;
            lstChat.ItemHeight = 15;
            lstChat.Location = new Point(15, 52);
            lstChat.Name = "lstChat";
            lstChat.Size = new Size(510, 294);
            lstChat.TabIndex = 3;

            // txtMessage
            txtMessage.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            txtMessage.Enabled = false;
            txtMessage.Location = new Point(15, 358);
            txtMessage.Name = "txtMessage";
            txtMessage.PlaceholderText = "Type a message, /list, or exit...";
            txtMessage.Size = new Size(415, 23);
            txtMessage.TabIndex = 4;
            txtMessage.KeyDown += txtMessage_KeyDown;

            // btnSend
            btnSend.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnSend.Enabled = false;
            btnSend.Location = new Point(440, 356);
            btnSend.Name = "btnSend";
            btnSend.Size = new Size(85, 27);
            btnSend.TabIndex = 5;
            btnSend.Text = "Send";
            btnSend.UseVisualStyleBackColor = true;
            btnSend.Click += btnSend_Click;

            // lblStatus
            lblStatus.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            lblStatus.AutoEllipsis = true;
            lblStatus.ForeColor = Color.DarkSlateGray;
            lblStatus.Location = new Point(15, 396);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(510, 22);
            lblStatus.Text = "Status: Disconnected";

            // Form1
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(540, 430);
            MinimumSize = new Size(556, 360);
            Controls.Add(lblStatus);
            Controls.Add(btnSend);
            Controls.Add(txtMessage);
            Controls.Add(lstChat);
            Controls.Add(btnConnect);
            Controls.Add(txtServerIP);
            Controls.Add(lblServerIP);
            Controls.Add(txtName);
            Controls.Add(lblName);
            Name = "Form1";
            Text = "Group Chat Room Client";
            FormClosing += Form1_FormClosing;

            ResumeLayout(false);
            PerformLayout();
        }
    }
}
