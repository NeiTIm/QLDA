using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QLDuAnSolution.Data.Entities
{
    public class NhanVien
    {
        public int IdNhanVien { get; set; }
        public string HoTenNV { get; set; }
        public DateTime NgaySinh { get; set; }
        public DateTime NgayGiaNhap { get; set; }
        public int VaiTro { get; set; }
        public int SoNamKinhNghiem { get; set; }

        public int ?IdNhomPhatTrien { get; set; }
        public int ?IdTaiKhoan { get; set; }
        public TaiKhoan TaiKhoan { get; set; }
        public NhomPhatTrien NhomPhatTrien { get;  set; }

        public List<BaoCao> baoCaos { get; set; }
        public List<BaoCaoTienDo> baoCaosTienDo { get; set; }

        public List<PhanCongCongViec> phanCongCongViecs { get; set; }
    }
}
