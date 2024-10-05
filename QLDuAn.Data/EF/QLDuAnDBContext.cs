using Microsoft.EntityFrameworkCore;
using QLDuAnSolution.Data.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QLDuAnSolution.Data.EF
{
    public class QLDuAnDBContext : DbContext
    {
        public QLDuAnDBContext(DbContextOptions options) : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            //modelBuilder.ApplyConfiguration(new TaiKhoanConfigurations());
            //modelBuilder.ApplyConfiguration(new KhachHangConfigurations());
            //modelBuilder.ApplyConfiguration(new NhanVienConfigurations());
            //modelBuilder.ApplyConfiguration(new QuanLyConfiguration());
            //modelBuilder.ApplyConfiguration(new DuAnConfiguration());
            //modelBuilder.ApplyConfiguration(new ChiPhiConfiguration());
            //modelBuilder.ApplyConfiguration(new GiaiDoanConfiguration());
            //modelBuilder.ApplyConfiguration(new CongViecConfiguration());
            //modelBuilder.ApplyConfiguration(new NhomPhatTrienConfiguration());
            //modelBuilder.ApplyConfiguration(new ThanhVienConfiguration());
            //modelBuilder.ApplyConfiguration(new PhanCongCongViecConfiguration());
            //modelBuilder.ApplyConfiguration(new BaoCaoTienDoConfiguration());
            //modelBuilder.ApplyConfiguration(new BaoCaoConfiguration());
            //base.OnModelCreating(modelBuilder);
        }

        public DbSet<TaiKhoan> TaiKhoans { get; set; }
        
        public DbSet<NhanVien> NhanViens { get; set; }
      
        public DbSet<DuAn> DuAns { get; set; }
        public DbSet<ChiPhi> ChiPhis { get; set; }
        public DbSet<GiaiDoan> GiaiDoans { get; set; }
        public DbSet<CongViec> CongViecs { get; set; }
        public DbSet<NhomPhatTrien> NhomPhatTriens { get; set; }
        public DbSet<PhanCongCongViec> PhanCongCongViecs { get; set; }
        public DbSet<BaoCaoTienDo> BaoCaoTienDos { get; set; }
        public DbSet<BaoCao> BaoCaos { get; set; }
    }
}
