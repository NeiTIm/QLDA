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
    public class BaoCaoConfiguration : IEntityTypeConfiguration<BaoCao>
    {
        public void Configure(EntityTypeBuilder<BaoCao> builder)
        {
            builder.ToTable("BaoCao");

            builder.HasKey(x => x.IdBaoCao);


            builder.Property(x => x.TieuDe)
                .HasMaxLength(255)
                .IsRequired();

            builder.Property(x => x.NoiDung)
                .HasColumnType("TEXT")
                .IsRequired();

            builder.Property(x => x.NgayGioTao)
                .HasColumnType("DATETIME")
                .IsRequired();

            builder.Property(x => x.FileBaoCao)
                .HasColumnType("VARBINARY(MAX)");

            builder.Property(x => x.FileNameBaoCao)
                .HasMaxLength(255);

            // Cấu hình khóa ngoại trỏ đến bảng DuAn
            builder.HasOne(bc => bc.DuAn)
                .WithMany(da => da.baoCao)
                .HasForeignKey(bc => bc.IdDuAn)
                .OnDelete(DeleteBehavior.Cascade);

            // Cấu hình khóa ngoại trỏ đến bảng NhanVien hoặc NhanVien
            builder.HasOne(bc => bc.NhanVien)
      .WithMany(nv => nv.BaoCaos)
      .HasForeignKey(bc => bc.IdNhanVien_Leader)
      .OnDelete(DeleteBehavior.Restrict);


        }
    }
}
