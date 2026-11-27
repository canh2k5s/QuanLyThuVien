using Microsoft.AspNetCore.Mvc;

namespace QuanLyThuVien.Controllers
{
    public class AdminController : Controller
    {
        // Trang tổng quan dashboard
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult PhieuMuon()
        {
            return RedirectToAction("Index", "PhieuMuon");
        }

        public IActionResult QuaHan()
        {
            return RedirectToAction("QuaHan", "PhieuMuon");
        }

        public IActionResult Sach()
        {
            return RedirectToAction("Index", "Sach");
        }

        public IActionResult TacGia()
        {
            return RedirectToAction("Index", "TacGia");
        }

        public IActionResult NhaXuatBan()
        {
            return RedirectToAction("Index", "NhaXuatBan");
        }

        public IActionResult TaiLieuSo()
        {
            return RedirectToAction("Index", "TaiLieuSo");
        }
    }
}