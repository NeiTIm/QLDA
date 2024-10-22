using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QLDuAnSolution.Data.Entities
{
    public class BaoCaoTienDo
    {
        public int IdBaoCaoTienDo { get; set; }
        public DateTime TGNop { get; set; }
        public DateOnly NgayBD { get; set; }
        public DateOnly NgayKT { get; set; }
        public string TrangThai { get; set; }
        public string Note { get; set; }
        public byte[] FileTienDo { get; set; }
        public string FileNameTienDo { get; set; }

        public int IdNV_ThanhVien { get; set; }
        public int IdCongViec { get; set; }

        public NhanVien NhanVien { get; set; }
        public CongViec CongViec { get; set; }
    }
}
