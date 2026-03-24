# 💬 TCP Multi-threaded Chat Application

Một ứng dụng Chat Nhóm thời gian thực (Real-time Group Chat) hoạt động dựa trên mô hình Client - Server, sử dụng giao thức TCP Socket và kỹ thuật xử lý Đa luồng (Multi-threading) trong C# .NET.

Dự án này được xây dựng nhằm mục đích nghiên cứu cách thức hoạt động của mạng máy tính, quản lý vòng đời Socket và giải quyết bài toán giao tiếp chéo luồng (Cross-thread) trên giao diện Windows Forms.

---

## 🚀 Tính năng nổi bật

### Phía Server (Console Application)
* **Lắng nghe kết nối:** Chấp nhận nhiều Client kết nối cùng lúc trên cổng (Port) chỉ định.
* **Xử lý Đa luồng (Multi-threading):** Tự động cấp phát một luồng (Thread) riêng biệt cho mỗi Client để đảm bảo tính độc lập và ngăn chặn tình trạng thắt cổ chai (Blocking I/O).
* **Broadcast Message:** Chuyển tiếp tin nhắn từ một người dùng đến tất cả các thành viên còn lại trong phòng chat.
* **Quản lý trạng thái:** Tự động phát hiện và dọn dẹp tài nguyên khi có Client ngắt kết nối đột ngột.
* **Đồng bộ hóa luồng (Thread-safe):** Sử dụng cơ chế khóa (`lock`) để bảo vệ vùng nhớ dùng chung, tránh xung đột dữ liệu (Race condition).

### Phía Client (Windows Forms Application)
* **Giao diện thân thiện:** Cho phép người dùng nhập Nickname và tham gia phòng chat dễ dàng.
* **Cập nhật thời gian thực:** Luồng chạy nền (Background Thread) liên tục lắng nghe dữ liệu từ máy chủ.
* **Cross-thread UI Updates:** Sử dụng phương thức `Invoke()` để cập nhật giao diện an toàn từ luồng phụ.

---

## 🛠️ Công nghệ sử dụng

* **Ngôn ngữ:** C# 
* **Framework:** .NET 6 / .NET 8
* **Giao diện:** Windows Forms (WinForms)
* **Thư viện cốt lõi:** * `System.Net.Sockets`: Quản lý kết nối TCP (TcpListener, TcpClient, NetworkStream).
  * `System.Threading`: Quản lý đa luồng (Thread).
  * `System.IO`: Đọc/ghi luồng dữ liệu (StreamReader, StreamWriter).

---

## 📂 Cấu trúc dự án

```text
TcpChatApplication/
│
├── ChatServer/                 # Ứng dụng Console chạy nền tảng máy chủ
│   ├── Program.cs              # Điểm neo vòng lặp lắng nghe kết nối (Accept)
│   └── ClientNode.cs           # Lớp đại diện quản lý luồng riêng cho từng Client
│
└── ChatClient/                 # Ứng dụng WinForms phía người dùng
    ├── Program.cs              # Khởi chạy giao diện
    ├── ChatForm.cs             # Logic xử lý giao diện, hiển thị tin và xử lý mạng
    └── ChatForm.Designer.cs    # Mã tự động sinh của giao diện
