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
    public class GiaiDoanConfiguration : IEntityTypeConfiguration<GiaiDoan>
    {
        public void Configure(EntityTypeBuilder<GiaiDoan> builder)
        {
            builder.ToTable("GiaiDoan");

            builder.HasKey(x => x.IdGiaiDoan);

            builder.Property(x => x.TrangThai)
                .IsRequired()
                .HasMaxLength(50);

            builder.Property(x => x.TenGiaiDoan)
                .IsRequired()
                .HasMaxLength(50);

            builder.Property(x => x.Note)
                .HasColumnType("TEXT");


            builder.Property(x => x.NgayBatDau)
                .IsRequired()
                .HasColumnType("DATETIME");

            builder.Property(x => x.NgayKetThuc)
                .IsRequired()
                .HasColumnType("DATETIME");

            builder.HasOne(nv => nv.DuAn)
                .WithMany(tk => tk.giaiDoans)
                .HasForeignKey(nv => nv.MaDuAn);
        }
    }
}
