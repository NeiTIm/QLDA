using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QLDuAnSolution.Data.Entities
{
    public class TaiKhoan
    {
        public int IdTaiKhoan { get; set; }
        public string Email { get; set; }
        public string MatKhau { get; set; }
        public int PhanQuyen { get; set; }
    }
}
