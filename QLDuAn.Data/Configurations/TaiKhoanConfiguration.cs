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
    public class TaiKhoanConfiguration : IEntityTypeConfiguration<TaiKhoan>
    {
        public void Configure(EntityTypeBuilder<TaiKhoan> builder)
        {
            builder.ToTable("TaiKhoan");
            builder.HasKey(x => x.IdTaiKhoan);
            builder.Property(x => x.Email)
                   .IsRequired()
                   .HasMaxLength(255);
            builder.Property(x => x.MatKhau)
                   .IsRequired()
                   .HasMaxLength(255);
            builder.Property(x => x.PhanQuyen)
                   .IsRequired();
        }
    }
}
