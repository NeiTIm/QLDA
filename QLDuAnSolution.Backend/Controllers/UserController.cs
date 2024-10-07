using Microsoft.AspNetCore.Mvc;
using QLDuAnSolution.Application.System.User;
using QLDuAnSolution.Data.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace QLDuAnSolution.Backend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly IUserService _userService;

        // Constructor nhận vào IUserService
        public UserController(IUserService userService)
        {
            _userService = userService;
        }
        [HttpPost]
        public async Task<IActionResult> CreateUser([FromBody] TaiKhoan taiKhoan)
        {
            var newUser = await _userService.CreateUserAsync(taiKhoan);
            return CreatedAtAction(nameof(GetUserById), new { id = newUser.IdTaiKhoan }, newUser);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetUserById(int id)
        {
            var user = await _userService.GetUserByIdAsync(id);
            if (user == null) return NotFound();

            return Ok(user);
        }

        [HttpGet]
        public async Task<IActionResult> GetAllUsers()
        {
            var users = await _userService.GetAllUsersAsync();
            return Ok(users);
        }

        [HttpPut]
        public async Task<IActionResult> UpdateUser([FromBody] TaiKhoan taiKhoan)
        {
            var result = await _userService.UpdateUserAsync(taiKhoan);
            if (!result) return NotFound();

            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteUser(int id)
        {
            var result = await _userService.DeleteUserAsync(id);
            if (!result) return NotFound();

            return NoContent();
        }
    }
}
