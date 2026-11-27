using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QuanLyThuVien.Data;
using QuanLyThuVien.Models;

namespace QuanLyThuVien.Controllers
{
    public class DanhMucController : Controller
    {
        private readonly ApplicationDbContext _context;

        public DanhMucController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: DanhMuc
        // Hiển thị danh sách danh mục sách kèm tìm kiếm và phân trang
        public async Task<IActionResult> Index(string? q, int page = 1)
        {
            q = (q ?? "").Trim();
            int pageSize = 10;

            var query = _context.DanhMuc.AsNoTracking().AsQueryable();

            if (!string.IsNullOrEmpty(q))
            {
                query = query.Where(x => x.TenDanhMuc.Contains(q) || (x.MoTa != null && x.MoTa.Contains(q)));
            }

            int total = await _context.DanhMuc.CountAsync();
            int found = await query.CountAsync();
            int totalPages = Math.Max(1, (int)Math.Ceiling((double)found / pageSize));

            if (page < 1)
            {
                page = 1;
            }
            if (page > totalPages)
            {
                page = totalPages;
            }

            var items = await query
                .OrderBy(x => x.TenDanhMuc)
                .ThenBy(x => x.MaDanhMuc)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(x => new DanhMucItemViewModel
                {
                    MaDanhMuc = x.MaDanhMuc,
                    TenDanhMuc = x.TenDanhMuc,
                    MoTa = x.MoTa,
                    SoLuongSach = _context.Sach.Count(s => s.MaDanhMuc == x.MaDanhMuc)
                })
                .ToListAsync();

            int used = await _context.DanhMuc.CountAsync(x => _context.Sach.Any(s => s.MaDanhMuc == x.MaDanhMuc));

            var viewModel = new DanhMucListViewModel
            {
                Items = items,
                Total = total,
                Used = used,
                Q = q,
                Page = page,
                Pages = totalPages
            };

            return View(viewModel);
        }

        // GET: DanhMuc/Create
        // Mở form thêm mới danh mục
        public IActionResult Create()
        {
            return View(new DanhMuc());
        }

        // POST: DanhMuc/Create
        // Xử lý thêm mới danh mục vào CSDL
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(DanhMuc danhMuc)
        {
            danhMuc.TenDanhMuc = (danhMuc.TenDanhMuc ?? "").Trim();
            danhMuc.MoTa = string.IsNullOrWhiteSpace(danhMuc.MoTa) ? null : danhMuc.MoTa.Trim();

            if (string.IsNullOrEmpty(danhMuc.TenDanhMuc))
            {
                ModelState.AddModelError("TenDanhMuc", "Tên danh mục không được để trống.");
            }

            if (ModelState.IsValid)
            {
                bool tonTai = await _context.DanhMuc.AnyAsync(x => x.TenDanhMuc == danhMuc.TenDanhMuc);
                if (tonTai)
                {
                    ModelState.AddModelError("TenDanhMuc", "Tên danh mục đã tồn tại.");
                    return View(danhMuc);
                }

                _context.DanhMuc.Add(danhMuc);
                try
                {
                    await _context.SaveChangesAsync();
                    TempData["Success"] = "Thêm danh mục thành công.";
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateException)
                {
                    ModelState.AddModelError("", "Không thể lưu dữ liệu. Kiểm tra tên trùng hoặc kết nối CSDL.");
                }
            }

            return View(danhMuc);
        }

        // GET: DanhMuc/Edit/5
        // Mở form chỉnh sửa danh mục theo mã
        public async Task<IActionResult> Edit(int id)
        {
            var danhMuc = await _context.DanhMuc.FindAsync(id);
            if (danhMuc == null)
            {
                return NotFound();
            }

            return View(danhMuc);
        }

        // POST: DanhMuc/Edit/5
        // Cập nhật thông tin danh mục vào CSDL
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, DanhMuc danhMuc)
        {
            if (id != danhMuc.MaDanhMuc)
            {
                return NotFound();
            }

            var item = await _context.DanhMuc.FindAsync(id);
            if (item == null)
            {
                return NotFound();
            }

            danhMuc.TenDanhMuc = (danhMuc.TenDanhMuc ?? "").Trim();
            danhMuc.MoTa = string.IsNullOrWhiteSpace(danhMuc.MoTa) ? null : danhMuc.MoTa.Trim();

            if (string.IsNullOrEmpty(danhMuc.TenDanhMuc))
            {
                ModelState.AddModelError("TenDanhMuc", "Tên danh mục không được để trống.");
            }

            if (ModelState.IsValid)
            {
                bool tonTai = await _context.DanhMuc.AnyAsync(x => x.MaDanhMuc != id && x.TenDanhMuc == danhMuc.TenDanhMuc);
                if (tonTai)
                {
                    ModelState.AddModelError("TenDanhMuc", "Tên danh mục đã tồn tại.");
                    return View(danhMuc);
                }

                item.TenDanhMuc = danhMuc.TenDanhMuc;
                item.MoTa = danhMuc.MoTa;

                try
                {
                    await _context.SaveChangesAsync();
                    TempData["Success"] = "Cập nhật danh mục thành công.";
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateException)
                {
                    ModelState.AddModelError("", "Không thể cập nhật. Dữ liệu có thể đã thay đổi.");
                }
            }

            return View(danhMuc);
        }

        // GET: DanhMuc/Delete/5
        // Hiển thị thông tin danh mục cần xác nhận xóa
        public async Task<IActionResult> Delete(int id)
        {
            var item = await _context.DanhMuc
                .AsNoTracking()
                .Where(x => x.MaDanhMuc == id)
                .Select(x => new DanhMucItemViewModel
                {
                    MaDanhMuc = x.MaDanhMuc,
                    TenDanhMuc = x.TenDanhMuc,
                    MoTa = x.MoTa,
                    SoLuongSach = _context.Sach.Count(s => s.MaDanhMuc == x.MaDanhMuc)
                })
                .FirstOrDefaultAsync();

            if (item == null)
            {
                return NotFound();
            }

            return View(item);
        }

        // POST: DanhMuc/Delete/5
        // Thực hiện xóa danh mục khỏi CSDL
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var item = await _context.DanhMuc.FindAsync(id);
            if (item == null)
            {
                return NotFound();
            }

            bool coSach = await _context.Sach.AnyAsync(s => s.MaDanhMuc == id);
            if (coSach)
            {
                TempData["Error"] = "Không thể xóa danh mục đang được sách sử dụng.";
                return RedirectToAction(nameof(Index));
            }

            _context.DanhMuc.Remove(item);
            try
            {
                await _context.SaveChangesAsync();
                TempData["Success"] = "Xóa danh mục thành công.";
            }
            catch (DbUpdateException)
            {
                TempData["Error"] = "Không thể xóa. Dữ liệu đang được sử dụng hoặc đã thay đổi.";
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
