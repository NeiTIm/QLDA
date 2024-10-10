using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using QLDuAnSolution.Data.Configurations;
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
        public QLDuAnDBContext(DbContextOptions<QLDuAnDBContext> options) : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfiguration(new TaiKhoanConfiguration());
            modelBuilder.Entity<LoginModel>().HasNoKey();
            modelBuilder.ApplyConfiguration(new NhanVienConfiguration());
          
            modelBuilder.ApplyConfiguration(new DuAnCofiguration());
            modelBuilder.ApplyConfiguration(new ChiPhiConfiguration());
            modelBuilder.ApplyConfiguration(new GiaiDoanConfiguration());
            modelBuilder.ApplyConfiguration(new CongViecConfiguration());
            modelBuilder.ApplyConfiguration(new NhomPhatTrienConfiguration());
            modelBuilder.ApplyConfiguration(new DuAnImageConfiguration());
            modelBuilder.ApplyConfiguration(new PhanCongCongViecConfiguration());
            modelBuilder.ApplyConfiguration(new BaoCaoTienDoConfiguration());
            modelBuilder.ApplyConfiguration(new BaoCaoConfiguration());
            base.OnModelCreating(modelBuilder);
        }

        public DbSet<TaiKhoan> TaiKhoans { get; set; }
        public DbSet<LoginModel> Users { get; set; }
        public DbSet<NhanVien> NhanViens { get; set; }
        public DbSet<DuAnImage> DuAnImages { get; set; }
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
