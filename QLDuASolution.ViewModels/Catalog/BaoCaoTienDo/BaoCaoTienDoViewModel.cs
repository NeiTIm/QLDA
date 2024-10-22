using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QLDuASolution.ViewModels.Catalog.BaoCaoTienDo
{
    public class BaoCaoTienDoViewModel
    {
        public int IdBaoCaoTienDo { get; set; }
        public DateTime TGNop { get; set; }
        public DateOnly NgayBD { get; set; }
        public DateOnly NgayKT { get; set; }
        public string TrangThai { get; set; }
        public string Note { get; set; }
        public byte[] FileTienDo { get; set; }
        [NotMapped]
        public IFormFile UploadedFile { get; set; }
        public string FileNameTienDo { get; set; }

        public int IdNV_ThanhVien { get; set; }
        public int IdCongViec { get; set; }
    }
}
