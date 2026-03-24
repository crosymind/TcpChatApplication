using System;
using System.IO;
using System.Net.Sockets;
using System.Threading;

namespace ChatServer
{
    public class ClientNode
    {
        private TcpClient client;
        private StreamReader reader;
        private StreamWriter writer;

        public ClientNode(TcpClient tcpClient)
        {
            this.client = tcpClient;

            // Lấy luồng mạng (NetworkStream) để đọc và ghi dữ liệu
            NetworkStream stream = client.GetStream();
            reader = new StreamReader(stream);
            writer = new StreamWriter(stream);
            writer.AutoFlush = true; // Tự động đẩy dữ liệu đi ngay khi gọi WriteLine

            // TẠO LUỒNG MỚI (THREAD): Luồng này chuyên dùng để nhận tin nhắn
            Thread thread = new Thread(ReceiveMessages);
            thread.IsBackground = true; // Luồng phụ sẽ tự tắt khi chương trình chính tắt
            thread.Start();
        }

        // Hàm chạy trên luồng phụ
        private void ReceiveMessages()
        {
            try
            {
                while (true)
                {
                    // Hàm ReadLine() cũng là hàm "chặn". Nó sẽ đứng chờ Client gửi tin
                    string message = reader.ReadLine();

                    // Nếu message null nghĩa là Client đã đóng kết nối
                    if (message == null) break;

                    Console.WriteLine($"[Nhan duoc]: {message}");

                    // Gọi hàm Broadcast của Program để gửi tin này cho tất cả mọi người
                    Program.BroadcastMessage(message);
                }
            }
            catch (Exception)
            {
                // Bắt lỗi khi Client đột ngột ngắt kết nối (VD: Tắt app ngang)
            }
            finally
            {
                // Khi thoát khỏi vòng lặp (Client ngắt kết nối), dọn dẹp tài nguyên
                Program.RemoveClient(this);
                client.Close();
            }
        }

        // Hàm để Server gửi tin nhắn ngược lại cho Client này
        public void SendMessage(string message)
        {
            try
            {
                writer.WriteLine(message);
            }
            catch
            {
                // Bỏ qua lỗi nếu không gửi được
            }
        }
    }
}