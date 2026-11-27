using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuanLyThuVien.Models
{
    [Table("NguoiDung")]
    public class NguoiDung
    {
        [Key]
        public int MaNguoiDung { get; set; }

        [Required, StringLength(100)]
        public string HoTen { get; set; } = string.Empty;

        [Required, Column(TypeName = "varchar(50)")]
        public string TenDangNhap { get; set; } = string.Empty;

        [Required, Column(TypeName = "varchar(255)")]
        public string MatKhau { get; set; } = string.Empty;

        [Column(TypeName = "varchar(100)")]
        public string? Email { get; set; }

        [Column(TypeName = "varchar(15)")]
        public string? SoDienThoai { get; set; }

        public int MaVaiTro { get; set; }

        public bool TrangThai { get; set; } = true;
    }
}