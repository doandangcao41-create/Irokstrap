# Irokstrap<div align="center">
  <img src="logo_source.png" alt="Irokstrap Logo" width="120" />
  <h1>IROKSTRAP — Pro Roblox Optimizer</h1>
  <p><strong>Trình khởi chạy và tối ưu hóa Roblox siêu nhẹ viết thuần C# (.NET 8)</strong></p>

  <p>
    <a href="https://github.io">🌐 Trang chủ & Tải xuống</a> •
    <a href="https://github.com">📦 Phiên bản mới nhất (v1.0.0)</a> •
    <a href="https://virustotal.com">🛡️ Kiểm tra VirusTotal</a>
  </p>
</div>

---

## ✨ Tính năng nổi bật

* **Siêu nhẹ (~263 KB):** Viết bằng C# WinForms thuần, không sử dụng thư viện giao diện nặng nề, khởi chạy tức thì.
* **Mở khóa FPS & Chọn API đồ họa:** Tùy chỉnh giới hạn FPS lên đến `999` và chuyển đổi linh hoạt giữa `D3D11`, `Vulkan`, `OpenGL`.
* **Tối giản đồ họa (Potato Graphics):** Tinh chỉnh hệ thống `ClientAppSettings.json` (FastFlags) giúp tắt bóng đổ, cỏ, hiệu ứng hậu kỳ (PostFx), giảm tầm nhìn xa để tăng FPS tối đa cho máy cấu hình yếu.
* **Tối ưu tài nguyên hệ thống:** Tùy chọn tự động giải phóng RAM khi vượt ngưỡng `1.8 GB` và đóng các ứng dụng nền tiêu tốn tài nguyên.
* **Tích hợp Play trên Web:** Hỗ trợ đăng ký giao thức `roblox-player:` để tự động kích hoạt cấu hình tối ưu mỗi khi bấm Play trên trình duyệt.

## 📋 Yêu cầu hệ thống

* **Hệ điều hành:** Windows 10 / Windows 11 (64-bit)
* **Môi trường chạy:** [.NET 8.0 Desktop Runtime (x64)](https://microsoft.com)

## 🔐 Xác minh tính toàn vẹn (v1.0.0)

* **Tệp tin:** `irokstrap.exe`
* **Dung lượng:** `263 KB`
* **SHA-256:** `D92AFDF0235914F25F8C14182BD90FDE591DC6FB4DD72D1A1E4FC45055E8823E`
* **Chữ ký số:** `Irokstrap Official` (Self-Signed)

> **Lưu ý về Windows SmartScreen:** Vì đây là dự án mã nguồn mở phi lợi nhuận sử dụng chứng chỉ tự ký (`Self-Signed Certificate`), Windows có thể hiển thị thông báo *Windows protected your PC* ở lần mở đầu tiên. Bạn có thể kiểm tra trực tiếp mã nguồn tại kho lưu trữ này trước khi chọn **More info → Run anyway**.

## 🛠️ Hướng dẫn tự biên dịch (Build từ mã nguồn)

Nếu bạn muốn tự đóng gói từ mã nguồn C#:
1. Cài đặt **.NET 8.0 SDK**.
2. Clone repository này về máy:
   ```bash
   git clone https://github.com
   ```
3. Chạy lệnh publish:
   ```bash
   dotnet publish -c Release -r win-x64
   ```
