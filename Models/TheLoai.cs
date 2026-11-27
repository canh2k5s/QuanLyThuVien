using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuanLyThuVien.Models
{
    [Table("TheLoai")]
    public class TheLoai
    {
        [Key]
        public int MaTheLoai { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập tên thể loại.")]
        [StringLength(100, ErrorMessage = "Tên thể loại tối đa 100 ký tự.")]
        [Display(Name = "Tên thể loại")]
        public string TenTheLoai { get; set; } = string.Empty;

        [StringLength(255, ErrorMessage = "Mô tả tối đa 255 ký tự.")]
        [Display(Name = "Mô tả")]
        public string? MoTa { get; set; }
    }
}
