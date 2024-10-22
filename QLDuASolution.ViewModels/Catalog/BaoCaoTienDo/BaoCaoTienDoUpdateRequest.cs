using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QLDuASolution.ViewModels.Catalog.BaoCaoTienDo
{
    public class BaoCaoTienDoUpdateRequest
    {
        public int Id { get; set; }
        public DateTime TGNop { get; set; }
        public DateOnly NgayBD { get; set; }
        public DateOnly NgayKT { get; set; }
        public string TrangThai { get; set; }
        public string Note { get; set; }
        [FromForm]
        public IFormFile FileTienDos { get; set; }

        public string FileNameTienDo { get; set; }
    }
}
