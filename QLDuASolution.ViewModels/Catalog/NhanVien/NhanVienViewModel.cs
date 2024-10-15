using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QLDuASolution.ViewModels.Catalog.NhanVien
{
    public class NhanVienViewModel
    {
        public int IdNhanVien { get; set; }
        public string HoTenNV { get; set; }
        public DateTime NgaySinh { get; set; }
        public DateTime NgayGiaNhap { get; set; }
        public int VaiTro { get; set; }
        public int SoNamKinhNghiem { get; set; }

        public int? IdNhomPhatTrien { get; set; } // Đảm bảo đây là int?
        public int? IdTaiKhoan { get; set; } // Đảm bảo đây là int?
    }
}
