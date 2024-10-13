using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using QLDuAnSolution.Application.Catalog.CongViec;
using QLDuASolution.ViewModels.Catalog.CongViecs;
using QLDuASolution.ViewModels.Catalog.GiaDoans;

namespace QLDuAnSolution.Backend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CongViecsController : ControllerBase
    {
       private readonly ICongViecService _congViecService;

        public CongViecsController(ICongViecService congViecService)
        {
            _congViecService = congViecService;
        }


        [HttpGet]
        public async Task<ActionResult> Get()
        {
            var congviec = await _congViecService.GetAll();
            return Ok(congviec);
        }

        [HttpGet("{IdGiaiDoan}/congviecs/{IdCongViec}")]
        public async Task<ActionResult<CongViecViewModel>> GetById(int IdCongViec)

        {
            try
            {
                var congviec = await _congViecService.GetById(IdCongViec);
                if (congviec == null)
                    return NotFound($"Cannot find CongViec with Id {IdCongViec}");
                return Ok(congviec);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, $"Error retrieving data from the server: {ex.Message}");
            }
        }
        [HttpGet("{IdCongViec}/congviecs")]
        public async Task<ActionResult<CongViecViewModel>> GetByIdCongViec(int IdCongViec)

        {
            try
            {
                var congviec = await _congViecService.GetByIdCongViec(IdCongViec);
                if (congviec == null)
                    return NotFound($"Cannot find CongViec with Id {IdCongViec}");
                return Ok(congviec);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, $"Error retrieving data from the server: {ex.Message}");
            }
        }
        [HttpGet("{IdGiaiDoan}/congviec")]
        public async Task<ActionResult<List<CongViecViewModel>>> GetByIdGiaiDoan(int IdGiaiDoan)
        {
            try
            {
                // Lấy danh sách công việc từ service theo IdGiaiDoan
                var congviec = await _congViecService.GetByIdGiaiDoan(IdGiaiDoan);

                // Nếu không tìm thấy công việc nào thuộc giai đoạn
                if (congviec == null || !congviec.Any())
                    return NotFound($"No CongViec found for GiaiDoan with Id {IdGiaiDoan}");

                return Ok(congviec);
            }
            catch (Exception ex)
            {
                // Phản hồi lỗi server
                return StatusCode(StatusCodes.Status500InternalServerError,
                    $"Error retrieving data from the server: {ex.Message}");
            }
        }

        [HttpGet("{IdNhanVien}/phancong")]
        public async Task<ActionResult<List<CongViecViewModel>>> GetByIdNhanVien(int IdNhanVien)
        {
            try
            {
                // Lấy danh sách công việc từ service theo IdGiaiDoan
                var congviec = await _congViecService.GetByIdNhanVien(IdNhanVien);

                // Nếu không tìm thấy công việc nào thuộc giai đoạn
                if (congviec == null || !congviec.Any())
                    return NotFound($"No CongViec found for GiaiDoan with Id {IdNhanVien}");

                return Ok(congviec);
            }
            catch (Exception ex)
            {
                // Phản hồi lỗi server
                return StatusCode(StatusCodes.Status500InternalServerError,
                    $"Error retrieving data from the server: {ex.Message}");
            }
        }


        [HttpPost("{IdGiaiDoan}/congviecs")]
        public async Task<ActionResult> Create([FromBody] CongViecCreateRequest request)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                var IdCongViec = await _congViecService.Create(request);
                if (IdCongViec == 0)
                    return BadRequest("Creation failed.");

                var giaidoan = await _congViecService.GetById(IdCongViec);
                return CreatedAtAction(nameof(GetById), new { IdCongViec = IdCongViec }, giaidoan);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, $"Error creating DuAn: {ex.Message}");
            }
        }



        [HttpPut("{IdGiaiDoan}/congviecs/{IdCongViec}")]
        public async Task<ActionResult> Update([FromBody] CongViecUpdateRequest request)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                var affectedResult = await _congViecService.Update(request);
                if (affectedResult == 0)
                    return NotFound($"Cannot update DuAn with Id {request.IdCongViec}");

                return Ok("Update successful");
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, $"Error updating DuAn: {ex.Message}");
            }
        }

        [HttpDelete("{IdCongViec}/congviecs")]
        public async Task<ActionResult> Delete(int IdCongViec)
        {
            try
            {
                var affectedResult = await _congViecService.Delete(IdCongViec);
                if (affectedResult == 0)
                    return NotFound($"Cannot delete GiaiDoan with Id {IdCongViec}");

                return Ok("Delete successful");
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, $"Error deleting DuAn: {ex.Message}");
            }
        }
    }
}
