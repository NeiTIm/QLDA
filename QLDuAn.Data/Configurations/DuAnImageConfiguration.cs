using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using QLDuAnSolution.Data.Entities;

namespace QLDuAnSolution.Data.Configurations
{
    public class DuAnImageConfiguration : IEntityTypeConfiguration<DuAnImage>
    {
        public void Configure(EntityTypeBuilder<DuAnImage> builder)
        {
            // Đặt tên bảng
            builder.ToTable("DuAnImages");

            // Khóa chính
            builder.HasKey(x => x.IdImage);

            // Thiết lập thuộc tính IdImage tự động tăng
            builder.Property(x => x.IdImage).UseIdentityColumn();

            // Ràng buộc không cho phép ImagePath để trống
            builder.Property(x => x.ImagePath)
                   .IsRequired()
                   .HasMaxLength(200);

            // Thiết lập quan hệ 1-1 với DuAn
            builder.HasOne(x => x.DuAn)
                   .WithMany(da => da.duAnImage)  // Cần thêm thuộc tính DuAnImage vào DuAn
                   .HasForeignKey(x => x.IdDuAn); // Khóa ngoại nằm ở DuAnImage
        }
    }
}
