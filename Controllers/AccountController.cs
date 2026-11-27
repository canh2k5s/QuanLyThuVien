using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QuanLyThuVien.Data;
using QuanLyThuVien.Models;

namespace QuanLyThuVien.Controllers
{
    public class AccountController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AccountController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult Register() => View();

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(
            string HoTen, string TenDangNhap, string Email, string SoDienThoai, string MatKhau, string XacNhanMatKhau)
        {
            HoTen       = (HoTen ?? "").Trim();
            TenDangNhap = (TenDangNhap ?? "").Trim();
            Email       = (Email ?? "").Trim();
            SoDienThoai = (SoDienThoai ?? "").Trim();

            ViewBag.HoTen       = HoTen;
            ViewBag.TenDangNhap = TenDangNhap;
            ViewBag.Email       = Email;
            ViewBag.SoDienThoai = SoDienThoai;

            if (string.IsNullOrWhiteSpace(HoTen) || string.IsNullOrWhiteSpace(TenDangNhap) ||
                string.IsNullOrWhiteSpace(Email) || string.IsNullOrWhiteSpace(MatKhau))
            {
                ViewBag.Error = "Vui lòng nhập đầy đủ thông tin.";
                return View();
            }

            if (MatKhau.Length < 6)
            {
                ViewBag.Error = "Mật khẩu phải có ít nhất 6 ký tự.";
                return View();
            }

            if (MatKhau != XacNhanMatKhau)
            {
                ViewBag.Error = "Mật khẩu xác nhận không khớp.";
                return View();
            }

            bool daTonTai = await _context.NguoiDung.AnyAsync(x => x.TenDangNhap == TenDangNhap || x.Email == Email);
            if (daTonTai)
            {
                ViewBag.Error = "Tên đăng nhập hoặc email đã được sử dụng.";
                return View();
            }

            var nguoiDung = new NguoiDung
            {
                HoTen       = HoTen,
                TenDangNhap = TenDangNhap,
                Email       = Email,
                SoDienThoai = string.IsNullOrWhiteSpace(SoDienThoai) ? null : SoDienThoai,
                MatKhau     = MatKhau,
                MaVaiTro    = 3,              // 3 = Sinh viên
                TrangThai   = true
            };

            _context.NguoiDung.Add(nguoiDung);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Đăng ký thành công. Vui lòng đăng nhập.";
            return RedirectToAction("Login");
        }

        // ===== ĐĂNG NHẬP =====
        [HttpGet]
        public IActionResult Login() => View();

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(string TaiKhoan, string MatKhau)
        {
            TaiKhoan = (TaiKhoan ?? "").Trim();
            MatKhau  = MatKhau ?? "";
            ViewBag.TaiKhoan = TaiKhoan;

            if (string.IsNullOrWhiteSpace(TaiKhoan) || string.IsNullOrWhiteSpace(MatKhau))
            {
                ViewBag.Error = "Vui lòng nhập tài khoản và mật khẩu.";
                return View();
            }

            var nguoiDung = await _context.NguoiDung
                .FirstOrDefaultAsync(x => (x.TenDangNhap == TaiKhoan || x.Email == TaiKhoan) && x.MatKhau == MatKhau);

            if (nguoiDung == null)
            {
                ViewBag.Error = "Tài khoản hoặc mật khẩu không chính xác.";
                return View();
            }

            if (!nguoiDung.TrangThai)
            {
                ViewBag.Error = "Tài khoản đã bị khóa. Vui lòng liên hệ quản lí.";
                return View();
            }

            HttpContext.Session.SetInt32("MaNguoiDung", nguoiDung.MaNguoiDung);
            HttpContext.Session.SetString("HoTen", nguoiDung.HoTen);

            if (nguoiDung.MaVaiTro == 1) // 1 = Admin
            {
                HttpContext.Session.SetString("VaiTro", "Admin");
                return RedirectToAction("Index", "Admin");
            }

            HttpContext.Session.SetString("VaiTro", "SinhVien");
            return RedirectToAction("Index", "Home");
        }

        // ===== ĐĂNG XUẤT =====
        [HttpGet]
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Index", "Home");
        }
    }
}