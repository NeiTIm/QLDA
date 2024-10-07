using Microsoft.AspNetCore.Identity;

namespace QLDuAnSolution.Data.Entities
{
    public class CustomRole : IdentityRole<int>
    {
        // Thêm thuộc tính tùy chỉnh nếu cần
        public string Description { get; set; } // Ví dụ về thuộc tính mô tả
    }
}
