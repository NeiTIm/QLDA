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
    public class NhomPhatTrienConfiguration : IEntityTypeConfiguration<NhomPhatTrien>
    {
        public void Configure(EntityTypeBuilder<NhomPhatTrien> builder)
        {
            builder.ToTable("NhomPhatTrien");

            builder.HasKey(x => x.IdNhomPhatTrien);

            builder.Property(x => x.TenNhom)
                   .IsRequired()
                   .HasColumnType("VARCHAR(255)");

            builder.HasOne(nv => nv.DuAn)
                 .WithMany(tk => tk.nhomPhatTriens)
                 .HasForeignKey(nv => nv.IdDuAn);
        }
    }
}
