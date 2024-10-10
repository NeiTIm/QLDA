using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QLDuASolution.ViewModels.Catalog.NhanVien
{
    public class NhanVienUpdateRequest
    {
        public int IdNhanVien { get; set; }
        public string HoTenNV { get; set; }
        public DateOnly NgaySinh { get; set; }
        public DateOnly NgayGiaNhap { get; set; }
        public int VaiTro { get; set; }
        public int SoNamKinhNghiem { get; set; }
        public int IdNhomPhatTrien { get; set; }
        public int IdTaiKhoan { get; set; }
    }
}
