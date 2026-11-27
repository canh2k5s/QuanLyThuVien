using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QuanLyThuVien.Data;
using QuanLyThuVien.Models;

namespace QuanLyThuVien.Controllers
{
    public class TacGiaController : Controller
    {
        private readonly ApplicationDbContext _db;

        public TacGiaController(ApplicationDbContext db)
        {
            _db = db;
        }

        public async Task<IActionResult> Index(string? q)
        {
            var query = _db.TacGia.AsNoTracking().AsQueryable();

            if (!string.IsNullOrWhiteSpace(q))
            {
                q = q.Trim();
                query = query.Where(x => x.TenTacGia.Contains(q)
                    || (x.QuocTich != null && x.QuocTich.Contains(q)));
            }

            ViewBag.Q = q;
            ViewBag.SoSachTheoTacGia = await _db.Sach
                .GroupBy(s => s.MaTacGia)
                .Select(g => new { MaTg = g.Key, SoLuong = g.Count() })
                .ToDictionaryAsync(x => x.MaTg, x => x.SoLuong);

            var list = await query.OrderByDescending(x => x.MaTacGia).ToListAsync();
            return View(list);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View(new TacGia());
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(TacGia model)
        {
            model.TenTacGia = (model.TenTacGia ?? "").Trim();

            if (ModelState.IsValid)
            {
                _db.TacGia.Add(model);
                await _db.SaveChangesAsync();
                TempData["Success"] = "Thêm tác giả thành công.";
                return RedirectToAction(nameof(Index));
            }
            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var item = await _db.TacGia.FindAsync(id);
            if (item == null) return NotFound();
            return View(item);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, TacGia model)
        {
            if (id != model.MaTacGia) return BadRequest();
            model.TenTacGia = (model.TenTacGia ?? "").Trim();

            if (ModelState.IsValid)
            {
                _db.Update(model);
                await _db.SaveChangesAsync();
                TempData["Success"] = "Cập nhật tác giả thành công.";
                return RedirectToAction(nameof(Index));
            }
            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            var item = await _db.TacGia.FindAsync(id);
            if (item == null) return NotFound();
            ViewBag.SoSach = await _db.Sach.CountAsync(x => x.MaTacGia == id);
            return View(item);
        }

        [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var item = await _db.TacGia.FindAsync(id);
            if (item == null) return NotFound();

            if (await _db.Sach.AnyAsync(x => x.MaTacGia == id))
            {
                TempData["Error"] = "Không thể xóa tác giả này vì đang có sách thuộc tác giả trong thư viện.";
                return RedirectToAction(nameof(Index));
            }

            _db.TacGia.Remove(item);
            await _db.SaveChangesAsync();
            TempData["Success"] = "Đã xóa tác giả.";
            return RedirectToAction(nameof(Index));
        }
    }
}