using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QuanLyThuVien.Data;
using QuanLyThuVien.Models;

namespace QuanLyThuVien.Controllers;

public class NguoiDungController : Controller
{
    private readonly ApplicationDbContext _db;
    private const int PageSize = 10;

    public NguoiDungController(ApplicationDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    public async Task<IActionResult> Index(string? q, int? vaiTro, int page = 1)
    {
        q = (q ?? "").Trim();
        if (q.Length > 100) q = q[..100];

        var all = _db.NguoiDung.AsNoTracking();
        var filtered = all;

        if (!string.IsNullOrEmpty(q))
        {
            filtered = filtered.Where(x => x.HoTen.Contains(q)
                || x.TenDangNhap.Contains(q)
                || (x.Email != null && x.Email.Contains(q))
                || (x.SoDienThoai != null && x.SoDienThoai.Contains(q)));
        }

        if (vaiTro.HasValue && vaiTro.Value > 0)
        {
            int vt = vaiTro.Value;
            filtered = filtered.Where(x => x.MaVaiTro == vt);
        }

        int total = await all.CountAsync();
        int active = await all.CountAsync(x => x.TrangThai);
        int found = await filtered.CountAsync();
        int pages = Math.Max(1, (found + PageSize - 1) / PageSize);
        page = Math.Clamp(page, 1, pages);

        var items = await filtered
            .OrderByDescending(x => x.MaNguoiDung)
            .Skip((page - 1) * PageSize)
            .Take(PageSize)
            .Select(x => new NguoiDungRow
            {
                Id = x.MaNguoiDung,
                HoTen = x.HoTen,
                TenDangNhap = x.TenDangNhap,
                Email = x.Email,
                SoDienThoai = x.SoDienThoai,
                MaVaiTro = x.MaVaiTro,
                TrangThai = x.TrangThai
            })
            .ToListAsync();

        var model = new NguoiDungList
        {
            Items = items,
            Total = total,
            Active = active,
            Locked = total - active,
            Q = q,
            FilterVaiTro = vaiTro,
            Page = page,
            Pages = pages
        };

        return View(model);
    }

    [HttpGet]
    public IActionResult Create()
    {
        ViewData["Id"] = null;
        return View("Form", new NguoiDungInput());
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(NguoiDungInput input)
    {
        ChuanHoaDuLieu(input);

        if (string.IsNullOrWhiteSpace(input.MatKhau))
            ModelState.AddModelError(nameof(input.MatKhau), "Mật khẩu không được để trống.");

        if (ModelState.IsValid && await _db.NguoiDung.AnyAsync(x => x.TenDangNhap == input.TenDangNhap))
            ModelState.AddModelError(nameof(input.TenDangNhap), "Tên đăng nhập đã tồn tại.");

        if (ModelState.IsValid)
        {
            var nguoiDung = new NguoiDung
            {
                HoTen = input.HoTen,
                TenDangNhap = input.TenDangNhap,
                MatKhau = input.MatKhau!,
                Email = input.Email,
                SoDienThoai = input.SoDienThoai,
                MaVaiTro = input.MaVaiTro,
                TrangThai = input.TrangThai
            };

            _db.NguoiDung.Add(nguoiDung);
            try
            {
                await _db.SaveChangesAsync();
                TempData["Success"] = "Thêm người dùng thành công.";
                return RedirectToAction(nameof(Index));
            }
            catch (DbUpdateException)
            {
                ModelState.AddModelError("", "Không thể lưu dữ liệu.");
            }
        }

        ViewData["Id"] = null;
        return View("Form", input);
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var item = await _db.NguoiDung.FindAsync(id);
        if (item == null) return NotFound();

        ViewData["Id"] = id;
        var model = new NguoiDungInput
        {
            HoTen = item.HoTen,
            TenDangNhap = item.TenDangNhap,
            Email = item.Email,
            SoDienThoai = item.SoDienThoai,
            MaVaiTro = item.MaVaiTro,
            TrangThai = item.TrangThai
        };

        return View("Form", model);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, NguoiDungInput input)
    {
        var item = await _db.NguoiDung.FindAsync(id);
        if (item == null) return NotFound();

        ViewData["Id"] = id;
        ChuanHoaDuLieu(input);

        if (ModelState.IsValid && await _db.NguoiDung.AnyAsync(x => x.MaNguoiDung != id && x.TenDangNhap == input.TenDangNhap))
            ModelState.AddModelError(nameof(input.TenDangNhap), "Tên đăng nhập đã tồn tại.");

        var currentId = HttpContext.Session.GetInt32("MaNguoiDung");
        if (currentId == id && !input.TrangThai)
            ModelState.AddModelError(nameof(input.TrangThai), "Không thể khóa tài khoản đang đăng nhập.");
        if (currentId == id && input.MaVaiTro != 1)
            ModelState.AddModelError(nameof(input.MaVaiTro), "Không thể tự hạ quyền.");

        if (ModelState.IsValid)
        {
            item.HoTen = input.HoTen;
            item.TenDangNhap = input.TenDangNhap;
            item.Email = input.Email;
            item.SoDienThoai = input.SoDienThoai;
            item.MaVaiTro = input.MaVaiTro;
            item.TrangThai = input.TrangThai;

            if (!string.IsNullOrWhiteSpace(input.MatKhau))
                item.MatKhau = input.MatKhau;

            try
            {
                await _db.SaveChangesAsync();
                TempData["Success"] = "Cập nhật thành công.";
                return RedirectToAction(nameof(Index));
            }
            catch (DbUpdateException)
            {
                ModelState.AddModelError("", "Không thể cập nhật dữ liệu.");
            }
        }

        return View("Form", input);
    }

    [HttpGet]
    public async Task<IActionResult> Delete(int id)
    {
        var item = await _db.NguoiDung.AsNoTracking()
            .Where(x => x.MaNguoiDung == id)
            .Select(x => new NguoiDungRow
            {
                Id = x.MaNguoiDung,
                HoTen = x.HoTen,
                TenDangNhap = x.TenDangNhap,
                Email = x.Email,
                SoDienThoai = x.SoDienThoai,
                MaVaiTro = x.MaVaiTro,
                TrangThai = x.TrangThai
            })
            .FirstOrDefaultAsync();

        if (item == null) return NotFound();
        return View(item);
    }

    [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var item = await _db.NguoiDung.FindAsync(id);
        if (item == null) return NotFound();

        if (HttpContext.Session.GetInt32("MaNguoiDung") == id)
        {
            TempData["Error"] = "Không thể xóa tài khoản đang đăng nhập.";
            return RedirectToAction(nameof(Index));
        }

        _db.NguoiDung.Remove(item);
        try
        {
            await _db.SaveChangesAsync();
            TempData["Success"] = "Xóa thành công.";
        }
        catch (DbUpdateException)
        {
            TempData["Error"] = "Không thể xóa do đang có dữ liệu liên quan.";
        }

        return RedirectToAction(nameof(Index));
    }

    private static void ChuanHoaDuLieu(NguoiDungInput input)
    {
        input.HoTen = (input.HoTen ?? "").Trim();
        input.TenDangNhap = (input.TenDangNhap ?? "").Trim();
        input.Email = string.IsNullOrWhiteSpace(input.Email) ? null : input.Email.Trim();
        input.SoDienThoai = string.IsNullOrWhiteSpace(input.SoDienThoai) ? null : input.SoDienThoai.Trim();
        if (string.IsNullOrWhiteSpace(input.MatKhau)) input.MatKhau = null;
    }
}