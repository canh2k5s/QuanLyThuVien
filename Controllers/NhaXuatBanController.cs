using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QuanLyThuVien.Data;
using QuanLyThuVien.Models;

namespace QuanLyThuVien.Controllers
{
    public class NhaXuatBanController : Controller
    {
        private readonly ApplicationDbContext _db;

        public NhaXuatBanController(ApplicationDbContext db)
        {
            _db = db;
        }

        public async Task<IActionResult> Index(string? q, bool? trangThai)
        {
            var query = _db.NhaXuatBan.AsNoTracking().AsQueryable();

            if (!string.IsNullOrWhiteSpace(q))
            {
                q = q.Trim();
                query = query.Where(x => x.TenNhaXuatBan.Contains(q)
                    || (x.DiaChi != null && x.DiaChi.Contains(q))
                    || (x.Email != null && x.Email.Contains(q)));
            }

            if (trangThai.HasValue)
            {
                query = query.Where(x => x.TrangThai == trangThai.Value);
            }

            ViewBag.Q = q;
            ViewBag.TrangThai = trangThai;
            ViewBag.SoSachTheoNxb = await _db.Sach
                .Where(s => s.MaNhaXuatBan != null)
                .GroupBy(s => s.MaNhaXuatBan!.Value)
                .Select(g => new { MaNxb = g.Key, SoLuong = g.Count() })
                .ToDictionaryAsync(x => x.MaNxb, x => x.SoLuong);

            var list = await query.OrderByDescending(x => x.MaNhaXuatBan).ToListAsync();
            return View(list);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View(new NhaXuatBan());
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(NhaXuatBan model)
        {
            model.TenNhaXuatBan = (model.TenNhaXuatBan ?? "").Trim();

            if (await _db.NhaXuatBan.AnyAsync(x => x.TenNhaXuatBan == model.TenNhaXuatBan))
            {
                ModelState.AddModelError("TenNhaXuatBan", "Tên nhà xuất bản đã tồn tại.");
            }

            if (ModelState.IsValid)
            {
                _db.NhaXuatBan.Add(model);
                await _db.SaveChangesAsync();
                TempData["Success"] = "Thêm nhà xuất bản thành công.";
                return RedirectToAction(nameof(Index));
            }
            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var item = await _db.NhaXuatBan.FindAsync(id);
            if (item == null) return NotFound();
            return View(item);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, NhaXuatBan model)
        {
            if (id != model.MaNhaXuatBan) return BadRequest();
            model.TenNhaXuatBan = (model.TenNhaXuatBan ?? "").Trim();

            if (await _db.NhaXuatBan.AnyAsync(x => x.MaNhaXuatBan != id && x.TenNhaXuatBan == model.TenNhaXuatBan))
            {
                ModelState.AddModelError("TenNhaXuatBan", "Tên nhà xuất bản đã tồn tại.");
            }

            if (ModelState.IsValid)
            {
                _db.Update(model);
                await _db.SaveChangesAsync();
                TempData["Success"] = "Cập nhật nhà xuất bản thành công.";
                return RedirectToAction(nameof(Index));
            }
            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            var item = await _db.NhaXuatBan.FindAsync(id);
            if (item == null) return NotFound();
            ViewBag.SoSach = await _db.Sach.CountAsync(x => x.MaNhaXuatBan == id);
            return View(item);
        }

        [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var item = await _db.NhaXuatBan.FindAsync(id);
            if (item == null) return NotFound();

            bool coSach = await _db.Sach.AnyAsync(x => x.MaNhaXuatBan == id);
            if (coSach)
            {
                // Giống logic sp_XoaNhaXuatBan trong SQL: đã có sách thì chuyển sang ngừng hoạt động
                item.TrangThai = false;
                await _db.SaveChangesAsync();
                TempData["Success"] = "Nhà xuất bản đang có sách nên đã chuyển sang trạng thái Ngừng hoạt động.";
            }
            else
            {
                _db.NhaXuatBan.Remove(item);
                await _db.SaveChangesAsync();
                TempData["Success"] = "Đã xóa nhà xuất bản.";
            }
            return RedirectToAction(nameof(Index));
        }
    }
}