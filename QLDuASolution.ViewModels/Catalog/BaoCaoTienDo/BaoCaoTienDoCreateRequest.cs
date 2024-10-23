using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QLDuASolution.ViewModels.Catalog.BaoCaoTienDo
{
    public class BaoCaoTienDoCreateRequest
    {
        public int Id { get; set; }
        public DateTime TGNop { get; set; }
        public DateOnly NgayBD { get; set; }
        public DateOnly NgayKT { get; set; }
        public string TrangThai { get; set; }
        public string Note { get; set; }
        [FromBody]
        //[Required]
        public IFormFile FileTienDo { get; set; }
        public string FileNameTienDo { get; set; }

        public int IdNV_ThanhVien { get; set; }
        public int IdCongViec { get; set; }


        /*
         
        public int Id { get; set; }
        public DateTime TGNop { get; set; }
        public DateOnly NgayBD { get; set; }
        public DateOnly NgayKT { get; set; }
        public string TrangThai { get; set; }
        public string Note { get; set; }
        --------------------------------------------
        public byte[] FileTienDo { get; set; }
        [NotMapped]
        public IFormFile UploadedFile { get; set; }
        --------------------------------------------
        public string FileNameTienDo { get; set; }

        public int IdNV_ThanhVien { get; set; }
        public int IdCongViec { get; set; }
         
         */
    }
}