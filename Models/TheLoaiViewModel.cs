using System.Collections.Generic;

namespace QuanLyThuVien.Models
{
    // ViewModel cho một dòng thể loại hiển thị trên bảng
    public class TheLoaiItemViewModel
    {
        public int MaTheLoai { get; set; }
        public string TenTheLoai { get; set; } = string.Empty;
        public string? MoTa { get; set; }
        public int SoLuongSach { get; set; }
    }

    // ViewModel cho trang danh sách thể loại (gồm tìm kiếm và phân trang)
    public class TheLoaiListViewModel
    {
        public List<TheLoaiItemViewModel> Items { get; set; } = new List<TheLoaiItemViewModel>();
        public int Total { get; set; }
        public int Used { get; set; }
        public string Q { get; set; } = string.Empty;
        public int Page { get; set; } = 1;
        public int Pages { get; set; } = 1;
    }
}
