using System;
using System.IO;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Windows.Forms;

namespace ChatClient
{
    public partial class ChatForm : Form
    {
        private TcpClient client;
        private StreamReader reader;
        private StreamWriter writer;
        private Thread receiveThread;
        private bool isConnected = false;

        public ChatForm()
        {
            InitializeComponent();

            // Liên kết các nút bấm với sự kiện
            btnConnect.Click += btnConnect_Click;
            btnSend.Click += btnSend_Click;
            this.FormClosing += ChatForm_FormClosing;
        }

        private void btnConnect_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNickname.Text))
            {
                MessageBox.Show("Vui lòng nhập Nickname để tham gia!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!isConnected)
            {
                try
                {
                    // Kết nối đến Server đang chạy trên chính máy này (localhost: 127.0.0.1), cổng 8888
                    client = new TcpClient("127.0.0.1", 8888);

                    var stream = client.GetStream();
                    reader = new StreamReader(stream, Encoding.UTF8);
                    writer = new StreamWriter(stream, Encoding.UTF8) { AutoFlush = true };

                    isConnected = true;
                    btnConnect.Text = "Ngắt kết nối";
                    txtNickname.Enabled = false; // Khóa ô nhập tên lại

                    // Báo cho Server biết mình vừa vào
                    writer.WriteLine($"[Hệ thống]: >>> {txtNickname.Text} đã tham gia phòng chat. <<<");

                    // TẠO THREAD NHẬN TIN NHẮN: Rất quan trọng để giao diện không bị đơ
                    receiveThread = new Thread(ReceiveMessage);
                    receiveThread.IsBackground = true;
                    receiveThread.Start();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Không thể kết nối: " + ex.Message, "Lỗi Server", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                Disconnect();
            }
        }

        // Hàm chạy ngầm liên tục để nhận tin nhắn
        private void ReceiveMessage()
        {
            try
            {
                while (isConnected)
                {
                    string message = reader.ReadLine();
                    if (message != null)
                    {
                        // LƯU Ý KỸ THUẬT QUAN TRỌNG NHẤT: Bắt buộc dùng Invoke()
                        // Vì Thread phụ không được phép tự ý thay đổi giao diện (txtHistory) của Thread chính.
                        Invoke(new Action(() =>
                        {
                            txtHistory.AppendText(message + Environment.NewLine);
                        }));
                    }
                    else
                    {
                        Disconnect(); // Tin nhắn rỗng nghĩa là Server đã sập
                    }
                }
            }
            catch
            {
                // Bỏ qua lỗi vặt khi luồng bị ngắt đột ngột
            }
        }

        private void btnSend_Click(object sender, EventArgs e)
        {
            if (isConnected && !string.IsNullOrWhiteSpace(txtMessage.Text))
            {
                // Ghép tên và tin nhắn
                string messageToSend = $"{txtNickname.Text}: {txtMessage.Text}";

                // Gửi lên Server
                writer.WriteLine(messageToSend);

                // Xóa trắng ô nhập liệu để gõ tin mới
                txtMessage.Clear();
            }
        }

        // Hàm dọn dẹp khi ngắt kết nối
        private void Disconnect()
        {
            if (!isConnected) return;
            isConnected = false;

            try { writer?.WriteLine($"[Hệ thống]: {txtNickname.Text} đã rời phòng chat."); } catch { }

            reader?.Close();
            writer?.Close();
            client?.Close();

            // Đưa giao diện về trạng thái ban đầu một cách an toàn
            if (InvokeRequired)
            {
                Invoke(new Action(ResetUI));
            }
            else
            {
                ResetUI();
            }
        }

        private void ResetUI()
        {
            btnConnect.Text = "Kết nối";
            txtNickname.Enabled = true;
            txtHistory.AppendText("--- Đã ngắt kết nối khỏi máy chủ ---" + Environment.NewLine);
        }

        // Sự kiện khi người dùng bấm dấu X đỏ để tắt cửa sổ chat
        private void ChatForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            Disconnect();
        }
    }
}