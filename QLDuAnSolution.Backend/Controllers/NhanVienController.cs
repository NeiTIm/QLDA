using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using QLDuAnSolution.Application.Catalog.GiaiDoan;
using QLDuAnSolution.Application.Catalog.NhanVien;
using QLDuASolution.ViewModels.Catalog.GiaDoans;
using QLDuASolution.ViewModels.Catalog.NhanVien;

namespace QLDuAnSolution.Backend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class NhanVienController : ControllerBase
    {
        private readonly INhanVienService _nhanVienService;
        public NhanVienController(INhanVienService nhanVienService)
        {
            _nhanVienService = nhanVienService;
        }

        [HttpGet]
        public async Task<ActionResult> Get()
        {
            var nhanvien = await _nhanVienService.GetAll();
            return Ok(nhanvien);
        }
        [HttpGet("{IdTaiKhoan}/nhanviens/{IdNhanVien}")]
        public async Task<ActionResult<NhanVienViewModel>> GetById(int IdNhanVien)

        {
            try
            {
                var nhanvien = await _nhanVienService.GetById(IdNhanVien);
                if (nhanvien == null)
                    return NotFound($"Cannot find NhanVien with Id {IdNhanVien}");
                return Ok(nhanvien);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, $"Error retrieving data from the server: {ex.Message}");
            }
        }

        [HttpPost("{IdTaiKhoan}/nhanviens")]
        public async Task<ActionResult> Create([FromForm] NhanVienCreateRequest request)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                var IdNhanVien = await _nhanVienService.Create(request);
                if (IdNhanVien == 0)
                    return BadRequest("Creation failed.");

                var giaidoan = await _nhanVienService.GetById(IdNhanVien);
                return CreatedAtAction(nameof(GetById), new { IdNhanVien = IdNhanVien }, giaidoan);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, $"Error creating NhanVien: {ex.Message}");
            }
        }

        [HttpPut("{IdTaiKhoan}/nhanviens/{IdNhanVien}")]
        public async Task<ActionResult> Update([FromBody] NhanVienUpdateRequest request)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                var affectedResult = await _nhanVienService.Update(request);
                if (affectedResult == 0)
                    return NotFound($"Cannot update NhanVien with Id {request.IdNhanVien}");

                return Ok("Update successful");
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, $"Error updating Nhanvien: {ex.Message}");
            }
        }

        [HttpDelete ("{IdTaiKhoan}/nhanviens/{IdNhanVien}")]
        public async Task<ActionResult> Delete(int IdNhanVien)
        {
            try
            {
                var affectedResult = await _nhanVienService.Delete(IdNhanVien);
                if (affectedResult == 0)
                    return NotFound($"Cannot delete NhanVien with Id {IdNhanVien}");

                return Ok("Delete successful");
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, $"Error deleting NhanVien: {ex.Message}");
            }
        }

    }
}
