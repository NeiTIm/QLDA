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
    internal class BaoCaoTienDoConfiguration : IEntityTypeConfiguration<BaoCaoTienDo>
    {
        public void Configure(EntityTypeBuilder<BaoCaoTienDo> builder)
        {
            builder.ToTable("BaoCaoTienDo");

            builder.HasKey(x => x.IdBaoCaoTienDo);

            builder.Property(x => x.IdBaoCaoTienDo)
                .HasColumnType("INT")
                .ValueGeneratedOnAdd();

            builder.Property(x => x.TGNop)
                .HasColumnType("DATETIME")
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .IsRequired();

            builder.Property(x => x.NgayBD)
                .HasColumnType("DATE")
                .IsRequired();

            builder.Property(x => x.NgayKT)
                .HasColumnType("DATE")
                .IsRequired();

            builder.Property(x => x.TrangThai)
                .HasMaxLength(50)
                .IsRequired();

            builder.Property(x => x.Note)
                .HasColumnType("TEXT");

            builder.Property(x => x.FileTienDo)
                .HasColumnType("VARBINARY(MAX)");

            builder.Property(x => x.FileNameTienDo)
                .HasMaxLength(255);

            builder.HasOne(bctd => bctd.NhanVien)
                .WithMany(nv => nv.baoCaosTienDo)
                .HasForeignKey(bctd => bctd.IdNV_ThanhVien)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(bctd => bctd.CongViec)
                .WithMany(cv => cv.baoCaos)
                .HasForeignKey(bctd => bctd.IdCongViec)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
