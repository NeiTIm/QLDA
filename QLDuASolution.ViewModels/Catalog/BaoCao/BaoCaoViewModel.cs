using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QLDuASolution.ViewModels.Catalog.BaoCao
{
    public class BaoCaoViewModel
    {
        public int IdBaoCao {  get; set; }
        public string TieuDe { get; set; }
        public string NoiDung { get; set; }
        public DateTime NgayGioTao { get; set; } = DateTime.Now;
        public byte[] FileBaoCao { get; set; }
        [NotMapped]
        public IFormFile UploadedFile { get; set; }
        public string FileNameBaoCao { get; set; }

        public int IdNhanVien_Leader { get; set; }
        public int IdDuAn { get; set; }
    }
}
