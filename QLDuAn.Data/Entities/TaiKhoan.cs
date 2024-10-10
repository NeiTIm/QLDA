using System.ComponentModel.DataAnnotations;

namespace QLDuAnSolution.Data.Entities
{
    public class TaiKhoan
    {
        [Key]
        public int IdTaiKhoan { get; set; }  // Khóa chính của bạn
       
        [Required]
        public string Email { get; set; }
        [Required]
        public string MatKhau { get; set; }
        public int PhanQuyen { get; set; }


        public NhanVien NhanVien { get; set; }  // Mối quan hệ với lớp NhanVien
    }
}
