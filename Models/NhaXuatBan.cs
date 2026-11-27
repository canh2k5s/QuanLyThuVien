using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuanLyThuVien.Models
{
    [Table("NhaXuatBan")]
    public class NhaXuatBan
    {
        [Key]
        public int MaNhaXuatBan { get; set; }

        [Required(ErrorMessage = "Tên nhà xuất bản không được để trống"), StringLength(150)]
        public string TenNhaXuatBan { get; set; } = string.Empty;

        [StringLength(255)]
        public string? DiaChi { get; set; }

        [StringLength(15)]
        public string? SoDienThoai { get; set; }

        [StringLength(100), EmailAddress(ErrorMessage = "Email không đúng định dạng")]
        public string? Email { get; set; }

        [StringLength(255)]
        public string? Website { get; set; }

        [StringLength(255)]
        public string? GhiChu { get; set; }

        public bool TrangThai { get; set; } = true;
    }
}