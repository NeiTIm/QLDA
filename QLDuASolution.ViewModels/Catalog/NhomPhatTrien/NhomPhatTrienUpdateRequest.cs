using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QLDuASolution.ViewModels.Catalog.NhomPhatTrien
{
    public class NhomPhatTrienUpdateRequest
    {
        public int IdNhomPhatTrien { get; set; }
        public string TenNhom { get; set; }
        public int IdDuAn { get; set; }
    }
}
