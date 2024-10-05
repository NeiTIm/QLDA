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
    public class ChiPhiConfiguration : IEntityTypeConfiguration<ChiPhi>
    {
        public void Configure(EntityTypeBuilder<ChiPhi> builder)
        {
            builder.ToTable("ChiPhi");

            builder.HasKey(x => x.IdChiPhi);

            builder.Property(x => x.SoTienDuAn)
                .HasColumnType("DECIMAL(18,2)")
                .IsRequired();

            builder.Property(x => x.NgayGioCapNhat)
                .HasColumnType("DATETIME")
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .IsRequired();

            builder.HasOne(cp => cp.DuAn)
                .WithMany(da => da.chiPhis)
                .HasForeignKey(cp => cp.MaDuAn)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
