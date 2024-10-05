using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QLDuAnSolution.Data.Entities
{
    public class PhanCongCongViec
    {
        public int IdNV_Leader { get; set; }
        public int NV_ThanhVien { get; set; }
        public DateTime NgayPhanCong { get; set; }

        public int CongViecId { get; set; }
    }
}
