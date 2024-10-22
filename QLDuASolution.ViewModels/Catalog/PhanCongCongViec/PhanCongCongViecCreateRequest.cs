using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QLDuASolution.ViewModels.Catalog.PhanCongCongViec
{
    public class PhanCongCongViecCreateRequest
    {
        public int IdNV_Leader { get; set; }
        public int IdNV_ThanhVien { get; set; }
        public DateTime NgayPhanCong { get; set; }

        public int CongViecId { get; set; }


    }
}
