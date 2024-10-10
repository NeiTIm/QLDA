using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QLDuAnSolution.Data.Entities
{
    public class LoginModel
    {
        [Key]  // Đảm bảo thêm thuộc tính [Key] vào khóa chính
        public int Id { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }
    }


}
