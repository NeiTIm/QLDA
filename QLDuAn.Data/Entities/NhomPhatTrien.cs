using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QLDuAnSolution.Data.Entities
{
    public class NhomPhatTrien
    {
        public int IdNhomPhatTrien { get; set; }
        public string TenNhom { get; set; }
        public int IdDuAn { get; set; }

        public DuAn DuAn { get; set; }
        public List<NhanVien> nhanViens { get; set; }

      
    }
}
