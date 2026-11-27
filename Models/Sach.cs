using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuanLyThuVien.Models
{
    [Table("Sach")]
    public class Sach
    {
        [Key]
        public int MaSach { get; set; }

        [Required(ErrorMessage = "Tên sách không được để trống"), StringLength(200)]
        public string TenSach { get; set; } = string.Empty;

        [Column(TypeName = "varchar(20)")]
        public string? ISBN { get; set; }

        [Required(ErrorMessage = "Vui lòng chọn danh mục")]
        public int MaDanhMuc { get; set; }

        [Required(ErrorMessage = "Vui lòng chọn tác giả")]
        public int MaTacGia { get; set; }

        public int? MaNhaXuatBan { get; set; }
        public int? NamXuatBan { get; set; }
        public int SoLuongTong { get; set; }
        public int SoLuongCon { get; set; }

        [StringLength(50)]
        public string? ViTriKe { get; set; }

        [Column(TypeName = "varchar(255)")]
        public string? HinhAnh { get; set; }

        public string? MoTa { get; set; }
        public bool TrangThai { get; set; } = true;

        [ForeignKey("MaDanhMuc")]
        public DanhMuc? DanhMuc { get; set; }

        [ForeignKey("MaTacGia")]
        public TacGia? TacGia { get; set; }

        [ForeignKey("MaNhaXuatBan")]
        public NhaXuatBan? NhaXuatBan { get; set; }

        public List<SachTheLoai> SachTheLoais { get; set; } = new List<SachTheLoai>();
    }

    [Table("TacGia")]
    public class TacGia
    {
        [Key]
        public int MaTacGia { get; set; }

        [Required(ErrorMessage = "Tên tác giả không được để trống"), StringLength(100)]
        public string TenTacGia { get; set; } = string.Empty;

        [StringLength(100)]
        public string? QuocTich { get; set; }

        [StringLength(255)]
        public string? GhiChu { get; set; }
    }

    [Table("SachTheLoai")]
    public class SachTheLoai
    {
        public int MaSach { get; set; }
        public int MaTheLoai { get; set; }

        [ForeignKey("MaSach")]
        public Sach? Sach { get; set; }

        [ForeignKey("MaTheLoai")]
        public TheLoai? TheLoai { get; set; }
    }
}