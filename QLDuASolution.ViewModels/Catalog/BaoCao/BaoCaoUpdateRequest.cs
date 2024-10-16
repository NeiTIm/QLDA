using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace QLDuASolution.ViewModels.Catalog.BaoCao
{
    public class BaoCaoUpdateRequest
    {
        public int MaBaoCao { get; set; }
        public string TieuDe { get; set; }
        public string NoiDung { get; set; }
        public DateTime NgayGioTao { get; set; }
        [FromForm]
        public IFormFile FileBaoCaos { get; set; }


        public string FileNameBaoCao { get; set; }
    }
}
