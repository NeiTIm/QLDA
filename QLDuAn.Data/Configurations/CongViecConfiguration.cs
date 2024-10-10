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
    public class CongViecConfiguration : IEntityTypeConfiguration<CongViec>
    {
        public void Configure(EntityTypeBuilder<CongViec> builder)
        {
            builder.ToTable("CongViec");

            builder.HasKey(x => x.IdCongViec);

            builder.Property(x => x.TenCongViec)
                .HasMaxLength(255)
                .IsRequired();

            builder.Property(x => x.NgayBDCV)
                .HasColumnType("DATETIME")
                .IsRequired();

            builder.Property(x => x.NgayKTCV)
                .HasColumnType("DATETIME")
                .IsRequired();

            builder.Property(x => x.MoTa)
                .HasColumnType("TEXT")
                .IsRequired();

            builder.Property(x => x.TrangThai)
                .HasMaxLength(50)
                .IsRequired();

            builder.HasOne(cv => cv.GiaiDoan)
                .WithMany(gd => gd.CongViecs)
                .HasForeignKey(cv => cv.IdGiaiDoan)
                    .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
