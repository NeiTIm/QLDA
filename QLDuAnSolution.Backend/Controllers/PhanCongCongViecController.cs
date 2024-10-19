using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using QLDuAnSolution.Application.Catalog.CongViec;
using QLDuAnSolution.Application.Catalog.PhanCongCongViec;
using QLDuASolution.ViewModels.Catalog.CongViecs;
using QLDuASolution.ViewModels.Catalog.PhanCongCongViec;

namespace QLDuAnSolution.Backend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PhanCongCongViecController : ControllerBase
    {
        private readonly IPhanCongCongViecService _phanCongCongViecService;

        public PhanCongCongViecController(IPhanCongCongViecService phanCongCongViecService)
        {
            _phanCongCongViecService = phanCongCongViecService;
        }
        [HttpGet("{IdCongViec}/phancongs")]
        public async Task<ActionResult<List<PhanCongCongViecViewModel>>> GetByIdPhanCongCongViec(int IdCongViec)
        {
            try
            {
                var congviec = await _phanCongCongViecService.GetByIdPhanCongCongViec(IdCongViec);

                // Kiểm tra nếu không có phân công công việc nào
                if (congviec == null || congviec.Count == 0)
                    return NotFound($"Cannot find any PhanCong for CongViec with Id {IdCongViec}");

                return Ok(congviec); // Trả về danh sách phân công công việc
            }
            catch (Exception ex)
            {
                // Trả về lỗi nếu có exception xảy ra
                return StatusCode(StatusCodes.Status500InternalServerError, $"Error retrieving data from the server: {ex.Message}");
            }
        }


        [HttpPost("{IdCongViec}/leader/{Id_Leader}/nhanvien/{Id_NhanVien}")]
        public async Task<ActionResult> Create(int IdCongViec, int Id_Leader, int Id_NhanVien, [FromBody] PhanCongCongViecCreateRequest request)
        {
            try
            {
                // Kiểm tra tính hợp lệ của ModelState
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                // Gán các giá trị vào request
                request.CongViecId = IdCongViec; // Gán IdCongViec từ route vào request
                request.IdNV_Leader = Id_Leader;  // Gán Id_Leader từ route vào request
                request.IdNV_ThanhVien = Id_NhanVien; // Gán Id_NhanVien từ route vào request

                // Tạo phân công công việc
                await _phanCongCongViecService.Create(request);

                // Trả về 201 Created với thông tin yêu cầu
                return CreatedAtAction(nameof(GetByIdPhanCongCongViec), new { IdCongViec = IdCongViec }, request);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, $"Error creating DuAn: {ex.Message}");
            }
        }


    }
}
