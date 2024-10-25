using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using QLDuAnSolution.Application.Catalog.BaoCao;
using QLDuAnSolution.Application.Catalog.BaoCaoTienDo;
using QLDuAnSolution.Application.Catalog.DuAns;
using QLDuAnSolution.Data.EF;
using QLDuASolution.ViewModels.Catalog.BaoCao;
using QLDuASolution.ViewModels.Catalog.BaoCaoTienDo;

namespace QLDuAnSolution.Backend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BaoCaoTienDoController : ControllerBase
    {
        private readonly QLDuAnDBContext _context;
        private readonly IBaoCaoTienDoService _baoCaoTienDoService;
        private readonly IManageDuAnService _duAnServicce;

        public BaoCaoTienDoController(IBaoCaoTienDoService baoCaoTienDoService, QLDuAnDBContext context, IManageDuAnService duAnService)
        {
            _baoCaoTienDoService = baoCaoTienDoService;
            _context = context;
            _duAnServicce = duAnService;
        }

        [HttpGet]
        public IActionResult Get()
        {
            try
            {
                var baocaotiendos = _context.BaoCaoTienDos.ToList();
                if (baocaotiendos.Count == 0)
                {
                    return NotFound("Bao cao khong ton tai");
                }
                return Ok(baocaotiendos);
            }
            catch (Exception ex)
            {

                return BadRequest(ex.Message);
            }
        }

        [HttpGet("BaoCaoTienDo/{id}")]
        public IActionResult Get(int id)
        {
            try
            {
                var baocaotiendo = _context.BaoCaoTienDos.Find(id);
                if (baocaotiendo == null)
                {
                    return NotFound($"Bao cao co id {id} khong ton tai");
                }
                return Ok(baocaotiendo);
            }
            catch (Exception ex)
            {

                return BadRequest(ex.Message);
            }
        }

        [HttpGet("ThanhVien/{idThanhVien}/BaoCaoTienDo")]
        public async Task<IActionResult> GetBaoCaoTienDoByDuAn(int idThanhVien)
        {
            try
            {
                var baoCaoTienDos = await _baoCaoTienDoService.GetBaoCaoTienDoByIdThanhVien(idThanhVien);
                if (baoCaoTienDos == null || !baoCaoTienDos.Any())
                {
                    return NotFound(new { Message = "Không tìm thấy báo cáo tiến độ nào." });
                }
                return Ok(baoCaoTienDos);
            }
            catch (Exception ex)
            {
                // Ghi log chi tiết lỗi
                Console.WriteLine($"Lỗi API GetBaoCaoTienDoByDuAn: {ex.Message} \n StackTrace: {ex.StackTrace}");
                return StatusCode(StatusCodes.Status500InternalServerError, new { Message = $"Lỗi khi lấy dữ liệu: {ex.Message}" });
            }
        }
        [HttpGet("CongViec/{idCongViec}/ThanhVien/{idThanhVien}/BaoCaoTienDo")]
        public async Task<IActionResult> GetBaoCaoTienDoByCongViec(int idCongViec, int idThanhVien)
        {
            try
            {
                var baoCaoTienDos = await _baoCaoTienDoService.GetBaoCaoTienDoByIdCongViec(idCongViec, idThanhVien);
                if (baoCaoTienDos == null || !baoCaoTienDos.Any())
                {
                    return NotFound(new { Message = "Không tìm thấy báo cáo tiến độ nào." });
                }
                return Ok(baoCaoTienDos);
            }
            catch (Exception ex)
            {
                // Ghi log chi tiết lỗi
                Console.WriteLine($"Lỗi API GetBaoCaoTienDoByCongViec: {ex.Message} \n StackTrace: {ex.StackTrace}");
                return StatusCode(StatusCodes.Status500InternalServerError, new { Message = $"Lỗi khi lấy dữ liệu: {ex.Message}" });
            }
        }
        [HttpGet("CongViec/{idCongViec}/BaoCaoTienDo")]
        public async Task<IActionResult> GetBaoCaoTienDo(int idCongViec)
        {
            try
            {
                var baoCaoTienDos = await _baoCaoTienDoService.GetBaoCaoTienDo(idCongViec);
                if (baoCaoTienDos == null || !baoCaoTienDos.Any())
                {
                    return NotFound(new { Message = "Không tìm thấy báo cáo tiến độ nào." });
                }
                return Ok(baoCaoTienDos);
            }
            catch (Exception ex)
            {
                // Ghi log chi tiết lỗi
                Console.WriteLine($"Lỗi API GetBaoCaoTienDo: {ex.Message} \n StackTrace: {ex.StackTrace}");
                return StatusCode(StatusCodes.Status500InternalServerError, new { Message = $"Lỗi khi lấy dữ liệu: {ex.Message}" });
            }
        }

        [HttpPost]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> Post([FromForm] BaoCaoTienDoCreateRequest request)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                var IdBaoCaoTienDo = await _baoCaoTienDoService.Create(request);

                if (IdBaoCaoTienDo == null)
                {
                    return BadRequest(new { Message = "Failed to create BaoCao. Please try again later." });
                }

                var baoCaoDetails = await _baoCaoTienDoService.Get(IdBaoCaoTienDo);

                if (baoCaoDetails == null)
                {
                    return NotFound(new { Message = $"BaoCao with Id {IdBaoCaoTienDo} not found." });
                }

                return CreatedAtAction(nameof(Get), new { IdBaoCaoTienDo }, baoCaoDetails);
            }
            catch (Exception ex)
            {

                return BadRequest(ex.Message);
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteBaoCaoTienDo(int id)
        {
            try
            {
                // Tìm báo cáo tiến độ theo ID
                var baoCaoTienDo = await _context.BaoCaoTienDos.FindAsync(id);
                if (baoCaoTienDo == null)
                {
                    return NotFound(new { message = "Báo cáo tiến độ không tồn tại." });
                }

                // Xóa báo cáo
                _context.BaoCaoTienDos.Remove(baoCaoTienDo);
                await _context.SaveChangesAsync();

                return Ok(new { message = "Đã xóa thành công." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Có lỗi xảy ra: " + ex.Message });
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateBaoCaoTienDo([FromForm] BaoCaoTienDoUpdateRequest request, int id)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var baoCaoExist = await _baoCaoTienDoService.Get(id);
            if (baoCaoExist == null)
            {
                return NotFound(new { Message = "Báo cáo không tồn tại." });
            }

            try
            {
                // Cập nhật báo cáo
                var result = await _baoCaoTienDoService.Update(request, id);

                if (result)
                {
                    return Ok(new { Message = "Cập nhật báo cáo thành công." });
                }
                else
                {
                    return BadRequest(new { Message = "Cập nhật báo cáo thất bại." });
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Message = "Đã xảy ra lỗi: " + ex.Message });
            }
        }
    }
}