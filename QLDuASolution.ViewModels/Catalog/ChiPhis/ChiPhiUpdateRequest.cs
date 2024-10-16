using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QLDuASolution.ViewModels.Catalog.ChiPhis
{
    public class ChiPhiUpdateRequest
    {

        public decimal SoTienDuAn { get; set; }
        public DateTime NgayGioCapNhat { get; set; }
        public int IdChiPhi { get; set; }
        public int IdDuAn { get; set; }
    }
}