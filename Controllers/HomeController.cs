using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QuanLyThuVien.Data;
using QuanLyThuVien.Models;

namespace QuanLyThuVien.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;
    private readonly ApplicationDbContext _context;

    public HomeController(ILogger<HomeController> logger, ApplicationDbContext context)
    {
        _logger = logger;
        _context = context;
    }

    public async Task<IActionResult> Index(string? q)
    {
        var query = _context.Sach
            .Include(s => s.DanhMuc)
            .Include(s => s.TacGia)
            .Include(s => s.SachTheLoais).ThenInclude(st => st.TheLoai)
            .Where(s => s.TrangThai)
            .AsQueryable();

        var taiLieuQuery = _context.TaiLieuSo
            .Include(t => t.Sach)
            .Where(t => t.TrangThai)
            .AsNoTracking()
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(q))
        {
            q = q.Trim();
            query = query.Where(s => s.TenSach.Contains(q)
                || (s.TacGia != null && s.TacGia.TenTacGia.Contains(q))
                || (s.DanhMuc != null && s.DanhMuc.TenDanhMuc.Contains(q))
                || s.SachTheLoais.Any(st => st.TheLoai != null && st.TheLoai.TenTheLoai.Contains(q)));

            taiLieuQuery = taiLieuQuery.Where(t => t.TenTaiLieu.Contains(q)
                || (t.MoTa != null && t.MoTa.Contains(q))
                || (t.LoaiTaiLieu != null && t.LoaiTaiLieu.Contains(q)));
        }

        ViewData["q"] = q;
        ViewBag.TaiLieuSos = await taiLieuQuery.OrderByDescending(t => t.TaiLieuSoId).ToListAsync();

        return View(await query.OrderBy(s => s.MaSach).ToListAsync());
    }

    [HttpGet]
    public async Task<IActionResult> ChiTietSach(int id)
    {
        var sach = await _context.Sach
            .Include(s => s.DanhMuc)
            .Include(s => s.TacGia)
            .Include(s => s.NhaXuatBan)
            .Include(s => s.SachTheLoais).ThenInclude(st => st.TheLoai)
            .AsNoTracking()
            .FirstOrDefaultAsync(s => s.MaSach == id && s.TrangThai);

        if (sach == null) return NotFound();

        ViewBag.TaiLieuDinhKem = await _context.TaiLieuSo
            .Where(t => t.SachId == id && t.TrangThai)
            .AsNoTracking()
            .ToListAsync();

        return View(sach);
    }

    [HttpGet]
    public async Task<IActionResult> DocTaiLieu(int id)
    {
        var taiLieu = await _context.TaiLieuSo
            .Include(t => t.Sach)
            .AsNoTracking()
            .FirstOrDefaultAsync(t => t.TaiLieuSoId == id && t.TrangThai);

        if (taiLieu == null) return NotFound();

        return View(taiLieu);
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}