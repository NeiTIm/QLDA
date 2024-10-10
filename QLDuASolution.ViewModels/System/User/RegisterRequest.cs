using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QLDuASolution.ViewModels.System.User
{
    public class RegisterRequest
    {
        public int IdTaiKhoan { get; set; }
        public string Email { get; set; }
        public string MatKhau { get; set; }
        public int PhanQuyen { get; set; }

        public string ConfirmPasswword {  get; set; }
    }
}
