using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using System.Configuration;

namespace QLQA.Data
{
    internal class QLQADbContext : DbContext
    {
        //Vị trí và Menu
        public DbSet<BanAn> BanAn { get; set; }
        public DbSet<KhuVuc> KhuVuc { get; set; }
        public DbSet<MonAn> MonAn { get; set; }
        public DbSet<DanhMucMon> DanhMucMon { get; set; }

        //Nhân sự
        public DbSet<NhanVien> NhanVien { get; set; }
        public DbSet<ChucVu> ChucVu { get; set; }
        public DbSet<TaiKhoan> TaiKhoan { get; set; }

        //Bán hàng
        public DbSet<HoaDon> HoaDon { get; set; }
        public DbSet<ChiTietHoaDon> ChiTietHoaDon { get; set; }

        //Kho và nguyên liệu
        public DbSet<NguyenLieu> NguyenLieu { get; set; }
        public DbSet<NhaCungCap> NhaCungCap { get; set; }
        public DbSet<PhieuNhap> PhieuNhap { get; set; }
        public DbSet<ChiTietPhieuNhap> ChiTietPhieuNhap { get; set; }

        //Khách hàng
        public DbSet<KhachHang> KhachHang { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(ConfigurationManager.ConnectionStrings["QLQAConnection"].ConnectionString);
        }
    }
}