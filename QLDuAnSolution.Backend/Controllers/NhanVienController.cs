using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using QLDuAnSolution.Application.Catalog.GiaiDoan;
using QLDuAnSolution.Application.Catalog.NhanVien;
using QLDuASolution.ViewModels.Catalog.DuAns;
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
        public async Task<ActionResult<IEnumerable<NhanVienViewModel>>> Get()
        {
            var nhanVienList = await _nhanVienService.GetAll();
            return Ok(nhanVienList);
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

        [HttpGet("{IdTaiKhoan}/nhanviens")]
        public async Task<ActionResult<NhanVienViewModel>> GetByTaiKhoanId(int IdTaiKhoan)

        {
            try
            {
                var nhanvien = await _nhanVienService.GetById(IdTaiKhoan);
                if (nhanvien == null)
                    return NotFound($"Cannot find NhanVien with Id {IdTaiKhoan}");
                return Ok(nhanvien);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, $"Error retrieving data from the server: {ex.Message}");
            }
        }

        [HttpPost]
        public async Task<ActionResult> Create([FromBody] NhanVienCreateRequest request)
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

        [HttpGet("{IdTaiKhoan}/duans")]
        public async Task<ActionResult<List<DuAnViewModel>>> GetDuAnByIdTaiKhoan(int IdTaiKhoan)
        
            {
            try
            {
                // Gọi dịch vụ để lấy danh sách dự án theo IdTaiKhoan
                var duAnList = await _nhanVienService.GetDuAnByIdTaiKhoan(IdTaiKhoan);

                if (duAnList == null || !duAnList.Any())
                    return NotFound($"Cannot find any DuAn for IdTaiKhoan {IdTaiKhoan}");

                return Ok(duAnList);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, $"Error retrieving data from the server: {ex.Message}");
            }
        }



    }
}
