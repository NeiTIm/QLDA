using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QLDuASolution.ViewModels.Catalog.TaiKhoan
{
    public class TaiKhoanViewModel
    {
        public int IdTaiKhoan { get; set; }
     
        public string Email { get; set; }
        public string MatKhau { get; set; }
        public int PhanQuyen { get; set; }
    }
}
