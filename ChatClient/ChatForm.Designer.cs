namespace ChatClient
{
    partial class ChatForm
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
            txtNickname = new TextBox();
            btnConnect = new Button();
            txtHistory = new TextBox();
            txtMessage = new TextBox();
            btnSend = new Button();
            SuspendLayout();
            // 
            // txtNickname
            // 
            txtNickname.Location = new Point(133, 106);
            txtNickname.Name = "txtNickname";
            txtNickname.Size = new Size(125, 27);
            txtNickname.TabIndex = 0;
            // 
            // btnConnect
            // 
            btnConnect.Location = new Point(133, 172);
            btnConnect.Name = "btnConnect";
            btnConnect.Size = new Size(94, 29);
            btnConnect.TabIndex = 1;
            btnConnect.Text = "Kết nối";
            btnConnect.UseVisualStyleBackColor = true;
            // 
            // txtHistory
            // 
            txtHistory.Location = new Point(133, 232);
            txtHistory.Multiline = true;
            txtHistory.Name = "txtHistory";
            txtHistory.ReadOnly = true;
            txtHistory.ScrollBars = ScrollBars.Vertical;
            txtHistory.Size = new Size(125, 34);
            txtHistory.TabIndex = 2;
            // 
            // txtMessage
            // 
            txtMessage.Location = new Point(336, 106);
            txtMessage.Name = "txtMessage";
            txtMessage.Size = new Size(125, 27);
            txtMessage.TabIndex = 3;
            // 
            // btnSend
            // 
            btnSend.Location = new Point(350, 172);
            btnSend.Name = "btnSend";
            btnSend.Size = new Size(94, 29);
            btnSend.TabIndex = 4;
            btnSend.Text = "Gửi";
            btnSend.UseVisualStyleBackColor = true;
            // 
            // ChatForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnSend);
            Controls.Add(txtMessage);
            Controls.Add(txtHistory);
            Controls.Add(btnConnect);
            Controls.Add(txtNickname);
            Name = "ChatForm";
            Text = "ChatForm";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtNickname;
        private Button btnConnect;
        private TextBox txtHistory;
        private TextBox txtMessage;
        private Button btnSend;
    }
}