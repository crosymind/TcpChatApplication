using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Sockets;

namespace ChatServer
{
    class Program
    {
        // Danh sách lưu trữ các Client đang kết nối
        private static List<ClientNode> clients = new List<ClientNode>();

        // Dùng để khóa (lock) danh sách khi có nhiều luồng cùng truy cập, tránh xung đột dữ liệu
        private static object lockObject = new object();

        static void Main(string[] args)
        {
            int port = 8888;
            // Lắng nghe kết nối từ bất kỳ địa chỉ IP nào trên port 8888
            TcpListener listener = new TcpListener(IPAddress.Any, port);

            try
            {
                listener.Start();
                Console.WriteLine($"[SERVER] Dang chay tren port {port}...");
                Console.WriteLine("[SERVER] Dang cho Client ket noi...\n");

                // Vòng lặp vô tận để liên tục đón khách
                while (true)
                {
                    // Hàm AcceptTcpClient() sẽ "chặn" (đứng chờ) ở đây cho đến khi có 1 Client kết nối
                    TcpClient tcpClient = listener.AcceptTcpClient();
                    Console.WriteLine("[SERVER] Co mot Client moi ket noi!");

                    // Tạo một ClientNode mới để xử lý Client này và đưa vào danh sách
                    ClientNode clientNode = new ClientNode(tcpClient);

                    lock (lockObject)
                    {
                        clients.Add(clientNode);
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[LỖI SERVER]: {ex.Message}");
            }
        }

        // Hàm phát tán tin nhắn tới tất cả Client
        public static void BroadcastMessage(string message)
        {
            lock (lockObject)
            {
                foreach (var client in clients)
                {
                    client.SendMessage(message);
                }
            }
        }

        // Hàm xóa Client khỏi danh sách khi họ ngắt kết nối
        public static void RemoveClient(ClientNode client)
        {
            lock (lockObject)
            {
                clients.Remove(client);
                Console.WriteLine("[SERVER] Mot Client da ngat ket noi. Tong so client hien tai: " + clients.Count);
            }
        }
    }
}