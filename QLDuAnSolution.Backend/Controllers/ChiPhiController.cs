using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using QLDuAnSolution.Application.Catalog.ChiPhi;
using QLDuAnSolution.Application.Catalog.GiaiDoan;
using QLDuAnSolution.Utilities.Exeptions;
using QLDuASolution.ViewModels.Catalog.ChiPhis;
using QLDuASolution.ViewModels.Catalog.GiaDoans;

namespace QLDuAnSolution.Backend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ChiPhiController : ControllerBase

    {

        private readonly IChiPhiService _chiPhiService;
        public ChiPhiController(IChiPhiService chiPhiService)
        {
            _chiPhiService = chiPhiService;
        }


        [HttpGet]
        public async Task<ActionResult> Get()
        {
            var chiphi = await _chiPhiService.GetAll();
            return Ok(chiphi);
        }

        [HttpGet("{IdDuAn}/chiphis/{IdChiPhi}")]
        public async Task<ActionResult<ChiPhiViewModel>> GetById(int IdChiPhi)

        {
            try
            {
                var chiphi = await _chiPhiService.GetById(IdChiPhi);
                if (chiphi == null)
                    return NotFound($"Cannot find CHiPhi with Id {IdChiPhi}");
                return Ok(chiphi);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, $"Error retrieving data from the server: {ex.Message}");
            }
        }

        [HttpGet("{idDuAn}/tongchiphi")]
        public async Task<IActionResult> GetTongChiPhiByDuAnId(int idDuAn)
        {
            try
            {
                var tongChiPhi = await _chiPhiService.GetTongChiPhiByDuAnId(idDuAn);
                return Ok(tongChiPhi);
            }
            catch (DuAnExeption ex)
            {
                return NotFound(new { Message = ex.Message });
            }
        }

        [HttpGet("{IdDuAn}/chiphi")]
        public async Task<ActionResult<List<ChiPhiViewModel>>> GetByIdDuAn(int IdDuAn)
        {
            try
            {
                // Call the service to get the list of ChiPhi by project ID (IdDuAn)
                var chiPhis = await _chiPhiService.GetByIdDuAn(IdDuAn);

                // Check if the result is null or empty
                if (chiPhis == null || !chiPhis.Any())
                    return NotFound($"Cannot find ChiPhi(s) for DuAn with Id {IdDuAn}");

                // Return the list of ChiPhi
                return Ok(chiPhis);
            }
            catch (Exception ex)
            {
                // In case of an error, return a 500 status code and the error message
                return StatusCode(StatusCodes.Status500InternalServerError, $"Error retrieving data from the server: {ex.Message}");
            }
        }


        [HttpPost("{IdDuAn}/chiphis")]
        public async Task<ActionResult> Create([FromBody] ChiPhiCreateRequest request)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    // Log or inspect the ModelState for debugging purposes
                    return BadRequest(ModelState);
                }

                // Make sure that the IdDuAn is correctly set in the request
                if (request.IdDuAn == 0)
                {
                    return BadRequest("Invalid project Id (IdDuAn).");
                }


                // Create the ChiPhi in the service layer
                var IdChiPhi = await _chiPhiService.Create(request);

                if (IdChiPhi == 0)
                {
                    // Something went wrong during creation
                    return BadRequest("Chi phí creation failed. Check service layer for issues.");
                }

                // Retrieve the newly created ChiPhi
                var chiphi = await _chiPhiService.GetById(IdChiPhi);

                // Return the created ChiPhi with a status 201 Created response
                return CreatedAtAction(nameof(GetById), new { IdChiPhi = IdChiPhi }, chiphi);
            }
            catch (Exception ex)
            {
                // Provide a more detailed error message
                return StatusCode(StatusCodes.Status500InternalServerError, $"Error creating ChiPhi: {ex.Message}");
            }
        }


        [HttpPut("{IdDuAn}/chiphis/{IdChiPhi}")]
        public async Task<ActionResult> Update([FromBody] ChiPhiUpdateRequest request)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                var affectedResult = await _chiPhiService.Update(request);
                if (affectedResult == 0)
                    return NotFound($"Cannot update ChiPhi with Id {request.IdChiPhi}");

                return Ok("Update successful");
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, $"Error updating DuAn: {ex.Message}");
            }
        }

        [HttpDelete("{IdDuAn}/chiphis/{IdChiPhi}")]
        public async Task<ActionResult> Delete(int IdChiPhi)
        {
            try
            {
                var affectedResult = await _chiPhiService.Delete(IdChiPhi);
                if (affectedResult == 0)
                    return NotFound($"Cannot delete CHIpHI with Id {IdChiPhi}");

                return Ok("Delete successful");
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, $"Error deleting DuAn: {ex.Message}");
            }
        }
        [HttpGet("thongke/thaydoichiphi")]
        public async Task<ActionResult> ThongKeThayDoiChiPhi()
        {
            try
            {
                // Gọi service để lấy dữ liệu thống kê số lần thay đổi chi phí theo dự án
                var thongKeChiPhi = await _chiPhiService.ThongKeThayDoiChiPhiAsync();

                // Kiểm tra xem kết quả có trống hay không
                if (thongKeChiPhi == null || !thongKeChiPhi.Any())
                    return NotFound("Không tìm thấy thay đổi chi phí cho các dự án");

                // Trả về kết quả thống kê
                return Ok(thongKeChiPhi);
            }
            catch (Exception ex)
            {
                // Trường hợp lỗi, trả về mã lỗi và thông báo
                return StatusCode(StatusCodes.Status500InternalServerError, $"Lỗi trong quá trình thống kê: {ex.Message}");
            }
        }

    }
}