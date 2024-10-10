using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QLDuAnSolution.Data.Entities
{
    public class BaoCao
    {
        public string base64String;

        public int IdBaoCao { get; set; }
        public string TieuDe { get; set; }
        public string NoiDung { get; set; }
        public DateTime NgayGioTao { get; set; }
        public byte[] FileBaoCao { get; set; }
        public string FileNameBaoCao { get; set; }

        public int IdNhanVien_Leader { get; set; }
        public int IdDuAn { get; set; }

        public NhanVien NhanVien { get; set; }
        public DuAn DuAn { get; set; }

        public string GetBase64String()
        {
            return FileBaoCao != null ? Convert.ToBase64String(FileBaoCao) : null;
        }
    }
}
