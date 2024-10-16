
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QLDuASolution.ViewModels.Catalog.DuAns
{
    public class DuAnCreateRequest
    {
        public string TenDuAn { get; set; }
        public int TrangThai { get; set; }
        public DateTime ThoiHan { get; set; }
        public int SoLuongNhanVien { get; set; }
        public string TenCongNghe { get; set; }
        public string PhienBan { get; set; }

        //public IFormFile ThumbnailImage { get; set; }

    }
}
