using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using QLDuAnSolution.Data.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QLDuAnSolution.Data.Configurations
{
    public class NhanVienConfiguration : IEntityTypeConfiguration<NhanVien>
    {
        public void Configure(EntityTypeBuilder<NhanVien> builder)
        {
            builder.ToTable("NhanVien");

            builder.HasKey(x => x.IdNhanVien);

            builder.Property(x => x.HoTenNV)
                   .IsRequired()
                   .HasColumnType("VARCHAR(255)");

            builder.Property(x => x.VaiTro)
                   .IsRequired();
                 

            builder.Property(x => x.NgaySinh)
                   .IsRequired()
                   .HasColumnType("DATE");

           

            builder.Property(x => x.NgayGiaNhap)
                   .IsRequired()
                   .HasColumnType("DATE");

            builder.Property(x => x.SoNamKinhNghiem)
                   .IsRequired()
                   .HasColumnType("INT");

            builder.HasOne(nv => nv.TaiKhoan)
                  .WithOne(tk => tk.NhanVien)
                  .HasForeignKey<NhanVien>(nv => nv.IdTaiKhoan);

            builder.HasOne(cp => cp.NhomPhatTrien)
                .WithMany(da => da.nhanViens)
                .HasForeignKey(cp => cp.IdNhomPhatTrien)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
