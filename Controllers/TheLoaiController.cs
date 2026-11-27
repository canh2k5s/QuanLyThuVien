using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QuanLyThuVien.Data;

using QuanLyThuVien.Models;

namespace QuanLyThuVien.Controllers
{
    public class TheLoaiController : Controller
    {
        private readonly ApplicationDbContext _context;

        public TheLoaiController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: TheLoai
        // Hiển thị danh sách thể loại sách kèm tìm kiếm và phân trang
        public async Task<IActionResult> Index(string? q, int page = 1)
        {
            q = (q ?? "").Trim();
            int pageSize = 10;

            var query = _context.TheLoai.AsNoTracking().AsQueryable();

            if (!string.IsNullOrEmpty(q))
            {
                query = query.Where(x => x.TenTheLoai.Contains(q) || (x.MoTa != null && x.MoTa.Contains(q)));
            }

            int total = await _context.TheLoai.CountAsync();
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
                .OrderBy(x => x.TenTheLoai)
                .ThenBy(x => x.MaTheLoai)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(x => new TheLoaiItemViewModel
                {
                    MaTheLoai = x.MaTheLoai,
                    TenTheLoai = x.TenTheLoai,
                    MoTa = x.MoTa,
                    SoLuongSach = _context.SachTheLoai.Count(s => s.MaTheLoai == x.MaTheLoai)
                })
                .ToListAsync();

            int used = await _context.TheLoai.CountAsync(x => _context.SachTheLoai.Any(s => s.MaTheLoai == x.MaTheLoai));

            var viewModel = new TheLoaiListViewModel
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

        // GET: TheLoai/Create
        // Mở form thêm mới thể loại
        public IActionResult Create()
        {
            return View(new TheLoai());
        }

        // POST: TheLoai/Create
        // Xử lý thêm mới thể loại vào CSDL
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(TheLoai theLoai)
        {
            theLoai.TenTheLoai = (theLoai.TenTheLoai ?? "").Trim();
            theLoai.MoTa = string.IsNullOrWhiteSpace(theLoai.MoTa) ? null : theLoai.MoTa.Trim();

            if (string.IsNullOrEmpty(theLoai.TenTheLoai))
            {
                ModelState.AddModelError("TenTheLoai", "Tên thể loại không được để trống.");
            }

            if (ModelState.IsValid)
            {
                bool tonTai = await _context.TheLoai.AnyAsync(x => x.TenTheLoai == theLoai.TenTheLoai);
                if (tonTai)
                {
                    ModelState.AddModelError("TenTheLoai", "Tên thể loại đã tồn tại.");
                    return View(theLoai);
                }

                _context.TheLoai.Add(theLoai);
                try
                {
                    await _context.SaveChangesAsync();
                    TempData["Success"] = "Thêm thể loại thành công.";
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateException)
                {
                    ModelState.AddModelError("", "Không thể lưu dữ liệu. Kiểm tra tên trùng hoặc kết nối CSDL.");
                }
            }

            return View(theLoai);
        }

        // GET: TheLoai/Edit/5
        // Mở form chỉnh sửa thể loại theo mã
        public async Task<IActionResult> Edit(int id)
        {
            var theLoai = await _context.TheLoai.FindAsync(id);
            if (theLoai == null)
            {
                return NotFound();
            }

            return View(theLoai);
        }

        // POST: TheLoai/Edit/5
        // Cập nhật thông tin thể loại vào CSDL
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, TheLoai theLoai)
        {
            if (id != theLoai.MaTheLoai)
            {
                return NotFound();
            }

            var item = await _context.TheLoai.FindAsync(id);
            if (item == null)
            {
                return NotFound();
            }

            theLoai.TenTheLoai = (theLoai.TenTheLoai ?? "").Trim();
            theLoai.MoTa = string.IsNullOrWhiteSpace(theLoai.MoTa) ? null : theLoai.MoTa.Trim();

            if (string.IsNullOrEmpty(theLoai.TenTheLoai))
            {
                ModelState.AddModelError("TenTheLoai", "Tên thể loại không được để trống.");
            }

            if (ModelState.IsValid)
            {
                bool tonTai = await _context.TheLoai.AnyAsync(x => x.MaTheLoai != id && x.TenTheLoai == theLoai.TenTheLoai);
                if (tonTai)
                {
                    ModelState.AddModelError("TenTheLoai", "Tên thể loại đã tồn tại.");
                    return View(theLoai);
                }

                item.TenTheLoai = theLoai.TenTheLoai;
                item.MoTa = theLoai.MoTa;

                try
                {
                    await _context.SaveChangesAsync();
                    TempData["Success"] = "Cập nhật thể loại thành công.";
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateException)
                {
                    ModelState.AddModelError("", "Không thể cập nhật. Dữ liệu có thể đã thay đổi.");
                }
            }

            return View(theLoai);
        }

        // GET: TheLoai/Delete/5
        // Hiển thị thông tin thể loại cần xác nhận xóa
        public async Task<IActionResult> Delete(int id)
        {
            var item = await _context.TheLoai
                .AsNoTracking()
                .Where(x => x.MaTheLoai == id)
                .Select(x => new TheLoaiItemViewModel
                {
                    MaTheLoai = x.MaTheLoai,
                    TenTheLoai = x.TenTheLoai,
                    MoTa = x.MoTa,
                    SoLuongSach = _context.SachTheLoai.Count(s => s.MaTheLoai == x.MaTheLoai)
                })
                .FirstOrDefaultAsync();

            if (item == null)
            {
                return NotFound();
            }

            return View(item);
        }

        // POST: TheLoai/Delete/5
        // Thực hiện xóa thể loại khỏi CSDL
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var item = await _context.TheLoai.FindAsync(id);
            if (item == null)
            {
                return NotFound();
            }

            bool coSach = await _context.SachTheLoai.AnyAsync(s => s.MaTheLoai == id);
            if (coSach)
            {
                TempData["Error"] = "Không thể xóa thể loại đang được sách sử dụng.";
                return RedirectToAction(nameof(Index));
            }

            _context.TheLoai.Remove(item);
            try
            {
                await _context.SaveChangesAsync();
                TempData["Success"] = "Xóa thể loại thành công.";
            }
            catch (DbUpdateException)
            {
                TempData["Error"] = "Không thể xóa. Dữ liệu đang được sử dụng hoặc đã thay đổi.";
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
