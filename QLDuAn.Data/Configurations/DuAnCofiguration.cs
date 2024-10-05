using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using QLDuAnSolution.Data.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QLDuAnSolution.Data.Configurations
{
    public class DuAnCofiguration : IEntityTypeConfiguration<DuAn>
    {
        public void Configure(EntityTypeBuilder<DuAn> builder)
        {
            builder.ToTable("DuAn");
            builder.HasKey(x=>x.IdDuAn);

            builder.Property(x => x.TenDuAn)
               .HasMaxLength(255)
               .IsRequired();

            builder.Property(x => x.TrangThai)
                .HasMaxLength(50)
                .IsRequired();

            builder.Property(x => x.ThoiHan)
                .HasColumnType("DATE")
                .IsRequired();

            builder.Property(x => x.SoLuongNhanVien)
                .IsRequired();

            builder.Property(x => x.TenCongNghe)
                .HasMaxLength(255)
                .IsRequired();

            builder.Property(x => x.PhienBan)
                .HasMaxLength(50)
                .IsRequired();

           
        }
    }
}
