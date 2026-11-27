using System.ComponentModel.DataAnnotations;
namespace QuanLyThuVien.Models;

public class PhanLoaiInput
{
    [Required(ErrorMessage = "Vui lòng nhập tên.")]
    [StringLength(100, ErrorMessage = "Tên tối đa 100 ký tự.")]
    [Display(Name = "Tên")]
    public string Ten { get; set; } = "";
    [StringLength(255, ErrorMessage = "Mô tả tối đa 255 ký tự.")]
    [Display(Name = "Mô tả")]
    public string? MoTa { get; set; }
}
public record PhanLoaiRow(int Id, string Ten, string? MoTa, int SoSach);
public class PhanLoaiList
{
    public List<PhanLoaiRow> Items { get; set; } = new();
    public int Total { get; set; }
    public int Used { get; set; }
    public string Q { get; set; } = "";
    public int Page { get; set; }
    public int Pages { get; set; }
}
