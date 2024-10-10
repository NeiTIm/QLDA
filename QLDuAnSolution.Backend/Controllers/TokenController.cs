using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using QLDuAnSolution.Application.System.User; // Đảm bảo import đúng namespace
using QLDuAnSolution.Data.Entities;
 // Nếu bạn có xử lý lỗi tùy chỉnh
using System.Threading.Tasks;

namespace QLDuAnSolution.Backend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TokenController : ControllerBase
    {
        private readonly TokenService _tokenService;

        public TokenController(TokenService tokenService)
        {
            _tokenService = tokenService;
        }

        [HttpPost("login")]
        public IActionResult Login([FromBody] LoginModel model)
        {
            // Xác thực người dùng ở đây
            var userId = 1; // Giả sử bạn đã xác thực và lấy được ID người dùng
            var token = _tokenService.GenerateToken(userId);
            return Ok(new { Token = token });
        }
    }

}

