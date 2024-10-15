using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QLDuASolution.ViewModels.Catalog.NhanVien
{
    public class NhanVienCreateRequest
    {
     
        public string HoTenNV { get; set; }
        public DateTime NgaySinh { get; set; }
        public DateTime NgayGiaNhap { get; set; }
        public int VaiTro { get; set; }
        public int SoNamKinhNghiem { get; set; }
        public int IdTaiKhoan { get; set; } = 0; // Mặc định là 0 nếu không có giá trị
        public int IdNhomPhatTrien { get; set; } = 0; // Mặc định là 0 nếu không có giá trị
    }
}
