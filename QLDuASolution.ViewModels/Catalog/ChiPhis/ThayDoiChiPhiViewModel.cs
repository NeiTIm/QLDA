using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QLDuASolution.ViewModels.Catalog.ChiPhis
{
        public class ThayDoiChiPhiViewModel
        {
        public int MaDuAn { get; set; }
        public string TenDuAn { get; set; }
        public int SoLanThayDoi { get; set; }
        public decimal SoTienThayDoi { get; set; } // Thêm trường này
        public DateTime NgayGioCapNhat { get; set; }

    }
}
