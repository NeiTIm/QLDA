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
    public class PhanCongCongViecConfiguration : IEntityTypeConfiguration<PhanCongCongViec>
    {
        public void Configure(EntityTypeBuilder<PhanCongCongViec> builder)
        {
            builder.ToTable("PhanCongCongViec");

            builder.HasKey(x => new { x.IdNV_Leader, x.IdNV_ThanhVien, x.CongViecId });

            builder.Property(x => x.NgayPhanCong)
                   .IsRequired()
                   .HasColumnType("DATETIME");

            builder.HasOne(nv => nv.NhanVien)
                  .WithMany(tk => tk.PhanCongCongViecs)
                  .HasForeignKey(nv => nv.IdNV_ThanhVien);

            builder.HasOne(nv => nv.NhanVien)
                  .WithMany(tk => tk.PhanCongCongViecs)
                  .HasForeignKey(nv => nv.IdNV_Leader);

            builder.HasOne(nv => nv.CongViec)
                 .WithMany(tk => tk.phanCongCongViecs)
                 .HasForeignKey(nv => nv.CongViecId);
        }
    }
}
