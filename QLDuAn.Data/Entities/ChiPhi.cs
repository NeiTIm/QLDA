using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QLDuAnSolution.Data.Entities
{
    public class ChiPhi 
    {
        public int IdChiPhi { get; set; }
        public decimal SoTienDuAn { get; set; }
        public DateTime NgayGioCapNhat { get; set; }
        public int MaDuAn { get; set; }

        public DuAn DuAn { get; set; }

    }
}
