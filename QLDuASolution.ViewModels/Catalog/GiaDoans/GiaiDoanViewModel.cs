using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QLDuASolution.ViewModels.Catalog.GiaDoans
{
    public class GiaiDoanViewModel
    {
        public int IdGiaiDoan { get; set; }
        public string TrangThai { get; set; }
        public string TenGiaiDoan { get; set; }
        public string Note { get; set; }
        public DateTime NgayBatDau { get; set; }
        public DateTime NgayKetThuc { get; set; }
        public int GiaiDoanProgress { get; set; }




    }
}
