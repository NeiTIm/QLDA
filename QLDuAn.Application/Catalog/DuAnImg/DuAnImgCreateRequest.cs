using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QLDuAnSolution.Application.Catalog.DuAnImg
{
    public class DuAnImgCreateRequest
    {
        public int IdDuAn { get; set; }


        public IFormFile ImageFile { get; set; }
    }
}
