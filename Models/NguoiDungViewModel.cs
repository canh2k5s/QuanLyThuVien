using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace QuanLyThuVien.Models
{
    // ViewModel cho một dòng hiển thị người dùng trên danh sách
    public class NguoiDungRow
    {
        public int Id { get; set; }
        public string HoTen { get; set; } = string.Empty;
        public string TenDangNhap { get; set; } = string.Empty;
        public string? Email { get; set; }
        public string? SoDienThoai { get; set; }
        public int MaVaiTro { get; set; }
        public bool TrangThai { get; set; }

        public string VaiTroText => MaVaiTro == 1 ? "Quản lí" : "Sinh viên";
    }

    // ViewModel cho trang danh sách người dùng kèm bộ lọc và phân trang
    public class NguoiDungList
    {
        public List<NguoiDungRow> Items { get; set; } = new List<NguoiDungRow>();
        public int Total { get; set; }
        public int Active { get; set; }
        public int Locked { get; set; }
        public string Q { get; set; } = string.Empty;
        public int? FilterVaiTro { get; set; }
        public int Page { get; set; } = 1;
        public int Pages { get; set; } = 1;
    }

    // ViewModel nhập liệu cho form thêm mới / cập nhật người dùng
    public class NguoiDungInput
    {
        [Required(ErrorMessage = "Họ tên không được để trống.")]
        [StringLength(100, ErrorMessage = "Họ tên tối đa 100 ký tự.")]
        [Display(Name = "Họ tên")]
        public string HoTen { get; set; } = string.Empty;

        [Required(ErrorMessage = "Tên đăng nhập không được để trống.")]
        [StringLength(50, MinimumLength = 3, ErrorMessage = "Tên đăng nhập 3–50 ký tự.")]
        [Display(Name = "Tên đăng nhập")]
        public string TenDangNhap { get; set; } = string.Empty;

        [StringLength(255, MinimumLength = 6, ErrorMessage = "Mật khẩu tối thiểu 6 ký tự.")]
        [DataType(DataType.Password)]
        [Display(Name = "Mật khẩu")]
        public string? MatKhau { get; set; }

        [EmailAddress(ErrorMessage = "Email không hợp lệ.")]
        [StringLength(100)]
        [Display(Name = "Email")]
        public string? Email { get; set; }

        [Phone(ErrorMessage = "Số điện thoại không hợp lệ.")]
        [StringLength(15)]
        [Display(Name = "Số điện thoại")]
        public string? SoDienThoai { get; set; }

        [Range(1, 3, ErrorMessage = "Vai trò không hợp lệ.")]
        [Display(Name = "Vai trò")]
        public int MaVaiTro { get; set; } = 3;

        [Display(Name = "Trạng thái hoạt động")]
        public bool TrangThai { get; set; } = true;
    }
}
