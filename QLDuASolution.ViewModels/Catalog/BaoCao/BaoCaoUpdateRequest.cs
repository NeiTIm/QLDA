using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QLDuASolution.ViewModels.Catalog.BaoCao
{
    public class BaoCaoUpdateRequest
    {
        public int MaBaoCao { get; set; }
        public string TieuDe { get; set; }
        public string NoiDung { get; set; }
        public DateTime NgayGioTao { get; set; }
        public byte[] FileBaoCao { get; set; }
        public string FileNameBaoCao { get; set; }
    }
}
