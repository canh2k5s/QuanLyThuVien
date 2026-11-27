using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuanLyThuVien.Models
{
    [Table("TaiLieuSo")]
    public class TaiLieuSo
    {
        [Key]
        public int TaiLieuSoId { get; set; }

        [Required(ErrorMessage = "Tên tài liệu không được để trống"), StringLength(200)]
        public string TenTaiLieu { get; set; } = string.Empty;

        public string? MoTa { get; set; }

        [StringLength(255)]
        public string? DuongDan { get; set; }

        [StringLength(50)]
        public string? LoaiTaiLieu { get; set; }

        public DateTime NgayTaiLen { get; set; } = DateTime.Now;

        public int? SachId { get; set; }

        public bool TrangThai { get; set; } = true;

        [ForeignKey("SachId")]
        public Sach? Sach { get; set; }
    }
}