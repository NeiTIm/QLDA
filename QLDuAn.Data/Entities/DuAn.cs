using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QLDuAnSolution.Data.Entities
{
    public class DuAn
    {
        public int IdDuAn {  get; set; }
        public string TenDuAn { get; set; }
        public int TrangThai  { get; set; }
        public DateTime ThoiHan {  get; set; }
        public int SoLuongNhanVien { get; set; }
        public string TenCongNghe { get; set; }
        public string PhienBan { get; set; }

        public List<NhomPhatTrien>  nhomPhatTriens { get; set; }
        public List <ChiPhi> chiPhis { get; set; }
        public List<BaoCao> baoCao { get; set; }
        public List<GiaiDoan> giaiDoans { get; set; }
        public List<DuAnImage> duAnImage { get; set; }
    }
}
