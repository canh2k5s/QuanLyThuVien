using System.Collections.Generic;

namespace QuanLyThuVien.Models
{
    // ViewModel cho một dòng danh mục hiển thị trên bảng
    public class DanhMucItemViewModel
    {
        public int MaDanhMuc { get; set; }
        public string TenDanhMuc { get; set; } = string.Empty;
        public string? MoTa { get; set; }
        public int SoLuongSach { get; set; }
    }

    // ViewModel cho trang danh sách danh mục (gồm tìm kiếm và phân trang)
    public class DanhMucListViewModel
    {
        public List<DanhMucItemViewModel> Items { get; set; } = new List<DanhMucItemViewModel>();
        public int Total { get; set; }
        public int Used { get; set; }
        public string Q { get; set; } = string.Empty;
        public int Page { get; set; } = 1;
        public int Pages { get; set; } = 1;
    }
}
