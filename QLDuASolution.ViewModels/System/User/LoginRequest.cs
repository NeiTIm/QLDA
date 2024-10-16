using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QLDuASolution.ViewModels.System.User
{
    public class LoginRequest
        
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "Tên đăng nhập là bắt buộc.")]
        public string UserName { get; set; }

        [Required(ErrorMessage = "Mật khẩu là bắt buộc.")]
        public string Password { get; set; }
        public bool RememberMe { get; set; }
    }
}
