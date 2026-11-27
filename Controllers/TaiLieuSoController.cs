using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using QuanLyThuVien.Data;
using QuanLyThuVien.Models;

namespace QuanLyThuVien.Controllers
{
    public class TaiLieuSoController : Controller
    {
        private readonly ApplicationDbContext _db;
        private readonly IWebHostEnvironment _env;

        public TaiLieuSoController(ApplicationDbContext db, IWebHostEnvironment env)
        {
            _db = db;
            _env = env;
        }

        public async Task<IActionResult> Index(string? q, string? loai, int? sachId)
        {
            var query = _db.TaiLieuSo
                .Include(t => t.Sach)
                .AsNoTracking()
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(q))
            {
                q = q.Trim();
                query = query.Where(t => t.TenTaiLieu.Contains(q)
                    || (t.MoTa != null && t.MoTa.Contains(q)));
            }

            if (!string.IsNullOrWhiteSpace(loai))
            {
                query = query.Where(t => t.LoaiTaiLieu == loai);
            }

            if (sachId.HasValue)
            {
                query = query.Where(t => t.SachId == sachId.Value);
            }

            ViewBag.Q = q;
            ViewBag.Loai = loai;
            ViewBag.SachId = sachId;
            ViewBag.Sachs = new SelectList(await _db.Sach.ToListAsync(), "MaSach", "TenSach", sachId);
            ViewBag.LoaiList = await _db.TaiLieuSo
                .Where(t => t.LoaiTaiLieu != null)
                .Select(t => t.LoaiTaiLieu!)
                .Distinct()
                .ToListAsync();

            var list = await query.OrderByDescending(t => t.TaiLieuSoId).ToListAsync();
            return View(list);
        }

        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            var item = await _db.TaiLieuSo
                .Include(t => t.Sach)
                .AsNoTracking()
                .FirstOrDefaultAsync(t => t.TaiLieuSoId == id);

            if (item == null) return NotFound();

            bool fileTonTai = false;
            if (!string.IsNullOrWhiteSpace(item.DuongDan))
            {
                string relativePath = item.DuongDan.TrimStart('/').Replace('/', Path.DirectorySeparatorChar);
                string fullPath = Path.Combine(_env.WebRootPath, relativePath);
                fileTonTai = System.IO.File.Exists(fullPath);
            }

            ViewBag.FileTonTai = fileTonTai;
            return View(item);
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            ViewBag.Sachs = new SelectList(await _db.Sach.ToListAsync(), "MaSach", "TenSach");
            return View(new TaiLieuSo { TrangThai = true });
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(TaiLieuSo model, IFormFile? fileTaiLieu)
        {
            if (fileTaiLieu == null || fileTaiLieu.Length == 0)
            {
                ModelState.AddModelError("DuongDan", "Vui lòng chọn tệp tài liệu để tải lên (PDF, DOCX, EPUB...).");
            }

            if (ModelState.IsValid && fileTaiLieu != null)
            {
                var (duongDan, loaiFile) = await LuuFileTaiLieu(fileTaiLieu);
                model.DuongDan = duongDan;
                if (string.IsNullOrWhiteSpace(model.LoaiTaiLieu))
                {
                    model.LoaiTaiLieu = loaiFile;
                }
                model.NgayTaiLen = DateTime.Now;

                _db.TaiLieuSo.Add(model);
                await _db.SaveChangesAsync();
                TempData["Success"] = "Tải lên tài liệu số thành công.";
                return RedirectToAction(nameof(Index));
            }

            ViewBag.Sachs = new SelectList(await _db.Sach.ToListAsync(), "MaSach", "TenSach", model.SachId);
            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var item = await _db.TaiLieuSo.FindAsync(id);
            if (item == null) return NotFound();

            ViewBag.Sachs = new SelectList(await _db.Sach.ToListAsync(), "MaSach", "TenSach", item.SachId);
            return View(item);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, TaiLieuSo model, IFormFile? fileTaiLieu)
        {
            if (id != model.TaiLieuSoId) return BadRequest();

            var itemDb = await _db.TaiLieuSo.FindAsync(id);
            if (itemDb == null) return NotFound();

            if (ModelState.IsValid)
            {
                itemDb.TenTaiLieu = model.TenTaiLieu;
                itemDb.MoTa = model.MoTa;
                itemDb.SachId = model.SachId;
                itemDb.TrangThai = model.TrangThai;

                if (fileTaiLieu != null && fileTaiLieu.Length > 0)
                {
                    XoaFileVatLy(itemDb.DuongDan);
                    var (duongDan, loaiFile) = await LuuFileTaiLieu(fileTaiLieu);
                    itemDb.DuongDan = duongDan;
                    itemDb.LoaiTaiLieu = string.IsNullOrWhiteSpace(model.LoaiTaiLieu) ? loaiFile : model.LoaiTaiLieu;
                    itemDb.NgayTaiLen = DateTime.Now;
                }
                else if (!string.IsNullOrWhiteSpace(model.LoaiTaiLieu))
                {
                    itemDb.LoaiTaiLieu = model.LoaiTaiLieu;
                }

                await _db.SaveChangesAsync();
                TempData["Success"] = "Cập nhật tài liệu số thành công.";
                return RedirectToAction(nameof(Index));
            }

            model.DuongDan = itemDb.DuongDan;
            ViewBag.Sachs = new SelectList(await _db.Sach.ToListAsync(), "MaSach", "TenSach", model.SachId);
            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            var item = await _db.TaiLieuSo
                .Include(t => t.Sach)
                .FirstOrDefaultAsync(t => t.TaiLieuSoId == id);
            if (item == null) return NotFound();

            return View(item);
        }

        [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var item = await _db.TaiLieuSo.FindAsync(id);
            if (item == null) return NotFound();

            XoaFileVatLy(item.DuongDan);
            _db.TaiLieuSo.Remove(item);
            await _db.SaveChangesAsync();

            TempData["Success"] = "Đã xóa tài liệu số.";
            return RedirectToAction(nameof(Index));
        }

        private async Task<(string duongDan, string loaiFile)> LuuFileTaiLieu(IFormFile file)
        {
            string folder = Path.Combine(_env.WebRootPath, "uploads", "tailieu");
            if (!Directory.Exists(folder)) Directory.CreateDirectory(folder);

            string ext = Path.GetExtension(file.FileName);
            string fileName = Guid.NewGuid().ToString("N")[..10] + ext;
            string fullPath = Path.Combine(folder, fileName);

            using (var stream = new FileStream(fullPath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            string loai = ext.TrimStart('.').ToUpper();
            return ($"/uploads/tailieu/{fileName}", loai);
        }

        private void XoaFileVatLy(string? duongDan)
        {
            if (string.IsNullOrWhiteSpace(duongDan)) return;
            string relativePath = duongDan.TrimStart('/').Replace('/', Path.DirectorySeparatorChar);
            string fullPath = Path.Combine(_env.WebRootPath, relativePath);
            if (System.IO.File.Exists(fullPath))
            {
                System.IO.File.Delete(fullPath);
            }
        }
    }
}