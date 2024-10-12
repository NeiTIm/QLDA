using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using QLDuAnSolution.Data.Entities;

public class TaiKhoanConfiguration : IEntityTypeConfiguration<TaiKhoan>
{
    public void Configure(EntityTypeBuilder<TaiKhoan> builder)
    {
        builder.ToTable("TaiKhoan");
        builder.HasKey(x => x.IdTaiKhoan);

        // Email đã được định nghĩa trong IdentityUser
        builder.Property(x => x.Email)
               .IsRequired()
               .HasMaxLength(255);

        builder.Property(x => x.PhanQuyen)
               .IsRequired();
    }
}
