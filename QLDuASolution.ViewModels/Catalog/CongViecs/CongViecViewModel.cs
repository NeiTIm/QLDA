using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QLDuASolution.ViewModels.Catalog.CongViecs
{
    public class CongViecViewModel
    {
        public int IdCongViec { get; set; }
        public string TenCongViec { get; set; }
        public DateTime NgayBDCV { get; set; }
        public DateTime NgayKTCV { get; set; }
        public string MoTa { get; set; }
        public int TrangThai { get; set; }
        public int IdGiaiDoan { get; set; }
        public bool IsAssigned { get; set; }
    }
}
