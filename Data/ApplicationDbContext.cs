using Microsoft.EntityFrameworkCore;
using QuanLyThuVien.Models;

namespace QuanLyThuVien.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<NguoiDung> NguoiDung { get; set; }
        public DbSet<VaiTro> VaiTro { get; set; }
        public DbSet<Sach> Sach { get; set; }
        public DbSet<DanhMuc> DanhMuc { get; set; }
        public DbSet<TacGia> TacGia { get; set; }
        public DbSet<TheLoai> TheLoai { get; set; }
        public DbSet<SachTheLoai> SachTheLoai { get; set; }
        public DbSet<NhaXuatBan> NhaXuatBan { get; set; }
        public DbSet<TaiLieuSo> TaiLieuSo { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<DanhMuc>().ToTable("DanhMuc", "dbo");
            modelBuilder.Entity<TheLoai>().ToTable("TheLoai", "dbo");
            modelBuilder.Entity<Sach>().ToTable("Sach", "dbo");
            modelBuilder.Entity<TacGia>().ToTable("TacGia", "dbo");
            modelBuilder.Entity<SachTheLoai>().ToTable("SachTheLoai", "dbo");
            modelBuilder.Entity<NguoiDung>().ToTable("NguoiDung", "dbo");
            modelBuilder.Entity<VaiTro>().ToTable("VaiTro", "dbo");
            modelBuilder.Entity<NhaXuatBan>().ToTable("NhaXuatBan", "dbo");
            modelBuilder.Entity<TaiLieuSo>().ToTable("TaiLieuSo", "dbo");

            modelBuilder.Entity<DanhMuc>().Property(x => x.MaDanhMuc).UseIdentityColumn();
            modelBuilder.Entity<TheLoai>().Property(x => x.MaTheLoai).UseIdentityColumn();
            modelBuilder.Entity<NhaXuatBan>().Property(x => x.MaNhaXuatBan).UseIdentityColumn();
            modelBuilder.Entity<TaiLieuSo>().Property(x => x.TaiLieuSoId).UseIdentityColumn();
            modelBuilder.Entity<SachTheLoai>().HasKey(x => new { x.MaSach, x.MaTheLoai });

            modelBuilder.Entity<DanhMuc>().HasIndex(x => x.TenDanhMuc).IsUnique();
            modelBuilder.Entity<TheLoai>().HasIndex(x => x.TenTheLoai).IsUnique();
            modelBuilder.Entity<NhaXuatBan>().HasIndex(x => x.TenNhaXuatBan).IsUnique();

            modelBuilder.Entity<Sach>()
                .HasOne(x => x.DanhMuc)
                .WithMany()
                .HasForeignKey(x => x.MaDanhMuc)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Sach>()
                .HasOne(x => x.TacGia)
                .WithMany()
                .HasForeignKey(x => x.MaTacGia)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Sach>()
                .HasOne(x => x.NhaXuatBan)
                .WithMany()
                .HasForeignKey(x => x.MaNhaXuatBan)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<SachTheLoai>()
                .HasOne(x => x.Sach)
                .WithMany(x => x.SachTheLoais)
                .HasForeignKey(x => x.MaSach)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<SachTheLoai>()
                .HasOne(x => x.TheLoai)
                .WithMany()
                .HasForeignKey(x => x.MaTheLoai)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<TaiLieuSo>()
                .HasOne(x => x.Sach)
                .WithMany()
                .HasForeignKey(x => x.SachId)
                .OnDelete(DeleteBehavior.SetNull);
        }
    }
}