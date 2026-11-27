using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using QuanLyThuVien.Data;
using QuanLyThuVien.Models;

namespace QuanLyThuVien.Controllers
{
    public class SachController : Controller
    {
        private readonly ApplicationDbContext _db;
        private readonly IWebHostEnvironment _env;

        public SachController(ApplicationDbContext db, IWebHostEnvironment env)
        {
            _db = db;
            _env = env;
        }

        public async Task<IActionResult> Index(string? q, int? danhMucId, int? tacGiaId, int? nxbId)
        {
            var query = _db.Sach
                .Include(s => s.DanhMuc)
                .Include(s => s.TacGia)
                .Include(s => s.NhaXuatBan)
                .Include(s => s.SachTheLoais).ThenInclude(st => st.TheLoai)
                .AsNoTracking()
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(q))
            {
                q = q.Trim();
                query = query.Where(s => s.TenSach.Contains(q)
                    || (s.ISBN != null && s.ISBN.Contains(q))
                    || (s.ViTriKe != null && s.ViTriKe.Contains(q)));
            }

            if (danhMucId.HasValue) query = query.Where(s => s.MaDanhMuc == danhMucId.Value);
            if (tacGiaId.HasValue) query = query.Where(s => s.MaTacGia == tacGiaId.Value);
            if (nxbId.HasValue) query = query.Where(s => s.MaNhaXuatBan == nxbId.Value);

            ViewBag.Q = q;
            ViewBag.DanhMucId = danhMucId;
            ViewBag.TacGiaId = tacGiaId;
            ViewBag.NxbId = nxbId;

            ViewBag.DanhMucs = new SelectList(await _db.DanhMuc.ToListAsync(), "MaDanhMuc", "TenDanhMuc", danhMucId);
            ViewBag.TacGias = new SelectList(await _db.TacGia.ToListAsync(), "MaTacGia", "TenTacGia", tacGiaId);
            ViewBag.NhaXuatBans = new SelectList(await _db.NhaXuatBan.ToListAsync(), "MaNhaXuatBan", "TenNhaXuatBan", nxbId);

            var list = await query.OrderByDescending(s => s.MaSach).ToListAsync();
            return View(list);
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            await NapDuLieuDropdown();
            return View(new Sach { SoLuongTong = 1, SoLuongCon = 1, TrangThai = true });
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Sach model, IFormFile? anhBia, int[]? selectedTheLoais)
        {
            KiemTraHopLe(model);

            if (ModelState.IsValid)
            {
                if (anhBia != null && anhBia.Length > 0)
                {
                    model.HinhAnh = await LuuAnhBia(anhBia);
                }

                _db.Sach.Add(model);
                await _db.SaveChangesAsync();

                if (selectedTheLoais != null && selectedTheLoais.Length > 0)
                {
                    foreach (var maTl in selectedTheLoais)
                    {
                        _db.SachTheLoai.Add(new SachTheLoai { MaSach = model.MaSach, MaTheLoai = maTl });
                    }
                    await _db.SaveChangesAsync();
                }

                TempData["Success"] = "Thêm sách mới thành công.";
                return RedirectToAction(nameof(Index));
            }

            await NapDuLieuDropdown(model.MaDanhMuc, model.MaTacGia, model.MaNhaXuatBan, selectedTheLoais);
            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var sach = await _db.Sach
                .Include(s => s.SachTheLoais)
                .FirstOrDefaultAsync(s => s.MaSach == id);

            if (sach == null) return NotFound();

            var selectedIds = sach.SachTheLoais.Select(x => x.MaTheLoai).ToArray();
            await NapDuLieuDropdown(sach.MaDanhMuc, sach.MaTacGia, sach.MaNhaXuatBan, selectedIds);
            return View(sach);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Sach model, IFormFile? anhBia, int[]? selectedTheLoais)
        {
            if (id != model.MaSach) return BadRequest();

            KiemTraHopLe(model);

            var sachDb = await _db.Sach.Include(s => s.SachTheLoais).FirstOrDefaultAsync(s => s.MaSach == id);
            if (sachDb == null) return NotFound();

            if (ModelState.IsValid)
            {
                sachDb.TenSach = model.TenSach;
                sachDb.ISBN = model.ISBN;
                sachDb.MaDanhMuc = model.MaDanhMuc;
                sachDb.MaTacGia = model.MaTacGia;
                sachDb.MaNhaXuatBan = model.MaNhaXuatBan;
                sachDb.NamXuatBan = model.NamXuatBan;
                sachDb.SoLuongTong = model.SoLuongTong;
                sachDb.SoLuongCon = model.SoLuongCon;
                sachDb.ViTriKe = model.ViTriKe;
                sachDb.MoTa = model.MoTa;
                sachDb.TrangThai = model.TrangThai;

                if (anhBia != null && anhBia.Length > 0)
                {
                    sachDb.HinhAnh = await LuuAnhBia(anhBia);
                }

                _db.SachTheLoai.RemoveRange(sachDb.SachTheLoais);
                if (selectedTheLoais != null && selectedTheLoais.Length > 0)
                {
                    foreach (var maTl in selectedTheLoais)
                    {
                        _db.SachTheLoai.Add(new SachTheLoai { MaSach = id, MaTheLoai = maTl });
                    }
                }

                await _db.SaveChangesAsync();
                TempData["Success"] = "Cập nhật thông tin sách thành công.";
                return RedirectToAction(nameof(Index));
            }

            model.HinhAnh = sachDb.HinhAnh;
            await NapDuLieuDropdown(model.MaDanhMuc, model.MaTacGia, model.MaNhaXuatBan, selectedTheLoais);
            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            var sach = await _db.Sach
                .Include(s => s.DanhMuc)
                .Include(s => s.TacGia)
                .Include(s => s.NhaXuatBan)
                .FirstOrDefaultAsync(s => s.MaSach == id);

            if (sach == null) return NotFound();
            return View(sach);
        }

        [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var sach = await _db.Sach.Include(s => s.SachTheLoais).FirstOrDefaultAsync(s => s.MaSach == id);
            if (sach == null) return NotFound();

            try
            {
                _db.SachTheLoai.RemoveRange(sach.SachTheLoais);
                _db.Sach.Remove(sach);
                await _db.SaveChangesAsync();
                TempData["Success"] = "Đã xóa sách khỏi hệ thống.";
            }
            catch (DbUpdateException)
            {
                sach.TrangThai = false;
                await _db.SaveChangesAsync();
                TempData["Success"] = "Sách đã phát sinh giao dịch mượn/trả nên đã chuyển sang trạng thái Ngừng phục vụ.";
            }

            return RedirectToAction(nameof(Index));
        }

        private void KiemTraHopLe(Sach model)
        {
            if (model.SoLuongCon > model.SoLuongTong)
            {
                ModelState.AddModelError("SoLuongCon", "Số lượng còn không được lớn hơn tổng số lượng.");
            }

            if (!string.IsNullOrWhiteSpace(model.ISBN))
            {
                model.ISBN = model.ISBN.Trim();
                string digitsOnly = model.ISBN.Replace("-", "");
                bool hopLe = System.Text.RegularExpressions.Regex.IsMatch(model.ISBN, @"^[0-9\-]+$")
                             && (digitsOnly.Length == 10 || digitsOnly.Length == 13);

                if (!hopLe)
                {
                    ModelState.AddModelError("ISBN", "Mã ISBN không hợp lệ (phải gồm 10 hoặc 13 chữ số, ví dụ: 978-604-2-12345-6).");
                }
            }
        }

        private async Task NapDuLieuDropdown(int? dm = null, int? tg = null, int? nxb = null, int[]? selectedTheLoais = null)
        {
            ViewBag.DanhMucs = new SelectList(await _db.DanhMuc.ToListAsync(), "MaDanhMuc", "TenDanhMuc", dm);
            ViewBag.TacGias = new SelectList(await _db.TacGia.ToListAsync(), "MaTacGia", "TenTacGia", tg);
            ViewBag.NhaXuatBans = new SelectList(await _db.NhaXuatBan.Where(x => x.TrangThai || x.MaNhaXuatBan == nxb).ToListAsync(), "MaNhaXuatBan", "TenNhaXuatBan", nxb);
            ViewBag.TheLoais = await _db.TheLoai.ToListAsync();
            ViewBag.SelectedTheLoais = selectedTheLoais ?? Array.Empty<int>();
        }

        private async Task<string> LuuAnhBia(IFormFile file)
        {
            string folder = Path.Combine(_env.WebRootPath, "img", "Sach");
            if (!Directory.Exists(folder)) Directory.CreateDirectory(folder);

            string fileName = Guid.NewGuid().ToString("N")[..10] + Path.GetExtension(file.FileName);
            string fullPath = Path.Combine(folder, fileName);

            using (var stream = new FileStream(fullPath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }
            return fileName;
        }
    }
}