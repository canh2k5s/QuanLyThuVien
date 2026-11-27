# 📚 Hệ thống Quản lý Thư viện Trực tuyến (Online Library Management System)
**Đồ án Quản lý Thư viện & Tài liệu số**

Ứng dụng web xây dựng theo mô hình MVC hỗ trợ quản lý toàn diện kho sách truyền thống, tài liệu số (PDF) và độc giả, giúp sinh viên dễ dàng tra cứu, xem chi tiết và đọc tài liệu trực tuyến mọi lúc mọi nơi.

---

## ✨ Tính năng nổi bật

### 👤 Dành cho Độc giả / Sinh viên (User)
- **Tài khoản & Xác thực:** Đăng ký, đăng nhập và quản lý thông tin phiên làm việc.
- **Tra cứu & Khám phá sách:** Tìm kiếm, xem danh sách sách và thông tin chi tiết đầu sách (`ChiTietSach`) theo danh mục, thể loại, tác giả và nhà xuất bản.
- **Đọc tài liệu số trực tuyến:** Truy cập và đọc trực tiếp các file tài liệu điện tử định dạng PDF ngay trên trình duyệt (`DocTaiLieu`).

### 🛡️ Dành cho Quản trị viên (Admin / Quản lý)
- **Dashboard quản trị:** Giao diện quản lý tập trung (`_AdminLayout`, `_AdminSidebar`) hỗ trợ điều hướng nhanh các phân hệ nghiệp vụ.
- **Quản lý kho sách:** Thêm mới, cập nhật thông tin, xóa và quản lý danh sách đầu sách kèm hình ảnh bìa.
- **Quản lý tài liệu số:** Tải lên (upload), chỉnh sửa, xem chi tiết và quản lý kho tài liệu PDF điện tử.
- **Quản lý phân loại & Danh mục:** Quản lý Danh mục (`DanhMuc`), Thể loại (`TheLoai`), Tác giả (`TacGia`) và Nhà xuất bản (`NhaXuatBan`).
- **Quản lý người dùng & Phân quyền:** Quản lý danh sách tài khoản độc giả/quản trị viên và phân quyền vai trò (`VaiTro`).

---

## 🛠️ Công nghệ sử dụng

- **Backend:** C# / ASP.NET Core MVC (.NET 9.0)
- **ORM & Database:** Entity Framework Core, Microsoft SQL Server
- **Frontend:** Razor Views, HTML5, CSS3, JavaScript, Bootstrap 5, jQuery
- **Lưu trữ tĩnh:** Quản lý hình ảnh bìa sách (`wwwroot/img/Sach`) và file tài liệu PDF (`wwwroot/uploads/tailieu`)

---

## 📂 Cấu trúc thư mục chính

```text
QuanLyThuVien/
├── Controllers/        # Xử lý luồng nghiệp vụ (Sach, TaiLieuSo, DanhMuc, TheLoai, TacGia, NhaXuatBan, NguoiDung, Account, Admin...)
├── Data/               # DbContext (ApplicationDbContext) kết nối cơ sở dữ liệu
├── Models/             # Các thực thể dữ liệu và ViewModels (Sach, TaiLieuSo, NguoiDung, VaiTro, PhanLoaiViewModel...)
├── Views/              # Giao diện người dùng và trang quản trị (Razor Views)
├── wwwroot/            # Tài nguyên tĩnh (CSS, JS, thư viện Bootstrap/jQuery, ảnh bìa sách, file PDF upload)
├── appsettings.json    # Cấu hình hệ thống và chuỗi kết nối Database
└── Program.cs          # Điểm khởi chạy và cấu hình dịch vụ ứng dụng
