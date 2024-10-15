using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QLDuASolution.ViewModels.Catalog.BaoCao
{
    public class BaoCaoCreateRequest
    {
        public string TieuDe { get; set; }
        public string NoiDung { get; set; }
        public DateTime NgayGioTao { get; set; }
        [FromForm]
        public IFormFile FileBaoCao { get; set; }
        public string FileNameBaoCao { get; set; }

        public int IdNhanVien_Leader { get; set; }
        public int IdDuAn { get; set; }

    }
}
