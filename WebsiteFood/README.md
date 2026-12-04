# 🍳 Website Chia Sẻ Công Thức Nấu Ăn

**Giảng viên hướng dẫn:** Đoàn Phước Miền  
**Sinh viên thực hiện:** Lương Quang Sang  

---

## 📖 Giới thiệu

Đây là hệ thống website chia sẻ công thức nấu ăn được xây dựng trên nền tảng ASP.NET Core MVC (.NET 6.0) và Microsoft SQL Server, cho phép người dùng tra cứu, tìm kiếm và lọc công thức theo từng loại món ăn, xem chi tiết quy trình chế biến từng bước song song với định lượng nguyên liệu cụ thể, đồng thời đăng ký tài khoản để tham gia bình luận dưới mỗi món ăn. Hệ thống cũng cung cấp phân hệ quản trị (Admin) tích hợp Dashboard thống kê trực quan bằng biểu đồ Chart.js giúp quản lý toàn diện công thức, bước nấu và kho nguyên liệu.

## 🚀 Tính năng chính

### Dành cho Người dùng (Guest / User)
- **Xem & Tìm kiếm:** Hiển thị danh sách 67 công thức có phân trang, tìm kiếm theo từ khóa và lọc nhanh theo 5 danh mục loại món ăn (Khai Vị, Đồ ăn sáng, Món chính, Tráng Miệng, Đồ uống).
- **Chi tiết công thức:** Hiển thị hình ảnh, mô tả, thời gian chuẩn bị, tổng thời gian nấu, số người phục vụ, trình tự các bước chế biến và danh sách nguyên liệu định lượng rõ ràng.
- **Tài khoản & Bình luận:** Hỗ trợ đăng ký, đăng nhập qua Session, gửi bình luận mới dưới từng công thức và xóa bình luận của chính mình.
- **UX/UI Tối ưu:** Giao diện hiện đại, Responsive tương thích máy tính, máy tính bảng và điện thoại di động.

### Dành cho Quản trị viên (Admin)
- **Dashboard Thống kê:** Hiển thị số liệu tổng quan theo thời gian thực (công thức, loại món ăn, bình luận, tài khoản, nguyên liệu), biểu đồ cột Chart.js theo từng loại món và danh sách công thức nhiều bình luận nhất.
- **Quản lý Dữ liệu (CRUD):** Thêm, sửa, xóa công thức nấu ăn (kèm tải hình ảnh), quản lý các bước nấu theo thứ tự, danh mục nguyên liệu và loại nguyên liệu.
- **Bảo mật & Phân quyền:** Phân quyền truy cập theo vai trò (`Admin` / `User`) qua Session, chống giả mạo yêu cầu CSRF (`ValidateAntiForgeryToken`) và kiểm tra ràng buộc khóa ngoại trước khi xóa dữ liệu.

## 🛠 Công nghệ & Kiến trúc

- **Backend:** ASP.NET Core MVC (.NET 6.0, C#).
- **Cơ sở dữ liệu:** Microsoft SQL Server (`Web_Nau_An` — 9 bảng quan hệ).
- **ORM:** Entity Framework Core 7.0.5 (Database-First & Fluent API).
- **Frontend:** HTML5, CSS3, UIkit, Bootstrap 4, Chart.js, X.PagedList (Tông màu chủ đạo: Cam đỏ `#EB4A36`, Kem sáng `#FAF8F5`, Trắng).
- **Mô hình hóa:** Use Case, ERD, Database Diagram, Sequence Diagram, Architecture Diagram.

## ⚙️ Hướng dẫn cài đặt và chạy dự án (Setup Guide)

Để chạy được dự án này trên máy cá nhân, vui lòng làm theo các bước sau:

### Bước 1: Tải mã nguồn
Clone repository này về máy hoặc tải file `.zip` và giải nén.

```bash
git clone https://github.com/[username]/[ten-repo].git
```

### Bước 2: Cấu hình Cơ sở dữ liệu (Database)
1. Mở **SQL Server Management Studio (SSMS)**.
2. Tạo cơ sở dữ liệu tên `Web_Nau_An`.
3. Chạy file `scriptNauan.sql` trong thư mục `Script SQL/` để tạo các bảng (`CONGTHUC`, `LOAIMONAN`, `CACBUOCNAU`, `NGUYENLIEU`, `LOAINGUYENLIEU`, `TaiKhoan`...) cùng dữ liệu mẫu. *(Bảng `BINHLUAN` và các cột phân quyền sẽ tự động được đồng bộ khi ứng dụng khởi chạy qua `DbSchemaHelper`.)*

### Bước 3: Cấu hình chuỗi kết nối (Connection String)
1. Mở file `Website.sln` trong thư mục `Mã nguồn/WebsiteFood/` bằng **Visual Studio**.
2. Mở file `Website/Models/WebNauAnContext.cs`.
3. Cập nhật giá trị `Data Source` thành tên SQL Server trên máy của bạn trong phương thức `OnConfiguring`:

```csharp
optionsBuilder.UseSqlServer("Data Source=YOUR_SERVER_NAME;Initial Catalog=Web_Nau_An;Integrated Security=True;Connect Timeout=30;Encrypt=False;Trust Server Certificate=False;Application Intent=ReadWrite;Multi Subnet Failover=False");
```

### Bước 4: Khởi chạy dự án
1. Build lại Solution (nhấn `Ctrl + Shift + B`).
2. Nhấn `F5` hoặc nút **Run** trên Visual Studio để khởi chạy ứng dụng trên trình duyệt.
