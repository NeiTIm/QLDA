using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.JsonPatch.Helpers;
using Microsoft.AspNetCore.Mvc;
using QLDuAnSolution.Application.System.User;
using QLDuAnSolution.Data.Entities;
using QLDuASolution.ViewModels.Catalog.GiaDoans;
using QLDuASolution.ViewModels.Catalog.TaiKhoan;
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

        [HttpGet]
        public async Task<ActionResult> Get()
        {
            var taikhoan = await _userService.GetAll();
            return Ok(taikhoan);
        }
        [HttpGet("paging")]
        public async Task<ActionResult> GetAllPaging([FromQuery]TaiKhoanPagingRequest request)
        {
            var taikhoan = await _userService.GetUserPaging(request);
            return Ok(taikhoan);
        }

        [HttpGet("{IdTaiKhoan}")]
        public async Task<ActionResult<TaiKhoanViewModel>> GetById(int IdTaiKhoan)

        {
            try
            {
                var taikhoan = await _userService.GetById(IdTaiKhoan);
                if (taikhoan == null)
                    return NotFound($"Cannot find TaiKhoan with Id {IdTaiKhoan}");
                return Ok(taikhoan);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, $"Error retrieving data from the server: {ex.Message}");
            }
        }

        [HttpPost]
        public async Task<ActionResult> Create([FromBody] TaiKhoanCreateService request)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                var idTaiKhoan = await _userService.Create(request);

                if (idTaiKhoan == 0)
                    return BadRequest("Creation failed.");

                var taiKhoan = await _userService.GetById(idTaiKhoan);

                return CreatedAtAction(nameof(GetById), new { IdTaiKhoan = idTaiKhoan }, taiKhoan);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, $"Error creating TaiKhoan: {ex.Message}");
            }
        }


        [HttpPut("{IdTaiKhoan}")]
        public async Task<ActionResult> Update([FromBody] TaiKhoanUpdateService request)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                var affectedResult = await _userService.Update(request);
                if (affectedResult == 0)
                    return NotFound($"Cannot update TaiKhoan with Id {request.IdTaiKhoan}");

                return Ok("Update successful");
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, $"Error updating DuAn: {ex.Message}");
            }
        }

        [HttpDelete("{IdTaiKhoan}")]
        public async Task<ActionResult> Delete(int IdTaiKhoan)
        {
            try
            {
                var affectedResult = await _userService.Delete(IdTaiKhoan);
                if (affectedResult == 0)
                    return NotFound($"Cannot delete TaiKhoan with Id {IdTaiKhoan}");

                return Ok("Delete successful");
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, $"Error deleting DuAn: {ex.Message}");
            }
        }
    }
}

