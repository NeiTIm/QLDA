using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QLDuAnSolution.Data.Entities
{
    public class GiaiDoan
    {
        public int IdGiaiDoan { get; set; }
        public  int  TrangThai { get; set; }
        public string Note { get; set; }
        public DateTime NgayBatDau { get; set; }
        public DateTime NgayKetThuc { get; set; }
        public int MaDuAn { get; set; }
    }
}
