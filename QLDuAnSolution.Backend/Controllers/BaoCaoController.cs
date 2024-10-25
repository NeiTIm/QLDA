using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using QLDuAnSolution.Application.Catalog.BaoCao;
using QLDuAnSolution.Application.Catalog.DuAns;
using QLDuAnSolution.Application.Catalog.GiaiDoan;
using QLDuASolution.ViewModels.Catalog.BaoCao;
using QLDuASolution.ViewModels.Catalog.GiaDoans;

namespace QLDuAnSolution.Backend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BaoCaoController : ControllerBase
    {
        private readonly IBaoCaoService _baoCaoService;
        private readonly IManageDuAnService _duAnServicce;

        public BaoCaoController(IBaoCaoService baoCaoService, IManageDuAnService duAnService)
        {
            _baoCaoService = baoCaoService;
            _duAnServicce = duAnService;
        }


        [HttpGet]
        public async Task<ActionResult> Get()
        {
            var baoCaos = await _baoCaoService.GetAll();
            return Ok(baoCaos);
        }

        [HttpGet("DuAn/{IdDuAn}")]
        public async Task<ActionResult<List<BaoCaoViewModel>>> GetById(int IdDuAn)
        {
            try
            {
                // Bước 1: Kiểm tra xem dự án DuAn có tồn tại với IdDuAn được cung cấp hay không
                var duAn = await _duAnServicce.GetById(IdDuAn);
                if (duAn == null)
                {
                    return NotFound(new { Message = $"Không tìm thấy DuAn với Id {IdDuAn}" });
                }

                // Bước 2: Lấy danh sách BaoCao liên quan đến DuAn
                var baoCaoList = await _baoCaoService.GetById(IdDuAn);
                if (baoCaoList == null || baoCaoList.Count == 0)
                {
                    return NotFound(new { Message = $"Không tìm thấy báo cáo nào cho DuAn với Id {IdDuAn}" });
                }

                // Bước 3: Trả về danh sách BaoCao
                return Ok(baoCaoList);
            }
            catch (Exception ex)
            {
                // Ghi log chi tiết lỗi để dễ dàng debug
                Console.WriteLine($"Lỗi trong GetById: {ex.Message} \n StackTrace: {ex.StackTrace}");

                // Trả về lỗi 500 với thông báo lỗi từ máy chủ
                return StatusCode(StatusCodes.Status500InternalServerError, new { Message = $"Lỗi khi lấy dữ liệu từ máy chủ: {ex.Message}" });
            }
        }



        [HttpPost("{IdDuAn}")]
        public async Task<IActionResult> Create([FromForm] BaoCaoCreateRequest request, int IdDuAn)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var IdBaoCao = await _baoCaoService.Create(request);

            if (IdBaoCao <= 0)
            {
                return BadRequest(new { Message = "Failed to create BaoCao. Please try again later." });
            }

            var baoCaoDetails = await _baoCaoService.GetById(IdBaoCao);

            if (baoCaoDetails == null)
            {
                return NotFound(new { Message = $"BaoCao with Id {IdBaoCao} not found." });
            }

            return CreatedAtAction(nameof(GetById), new { IdBaoCao }, baoCaoDetails);
        }


        [HttpPut("{IdBaoCao}/duans/{IdDuAn}")]
        public async Task<ActionResult> Update([FromForm] BaoCaoUpdateRequest request)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                var affectedResult = await _baoCaoService.Update(request);
                if (affectedResult == 0)
                    return NotFound($"Cannot update BaoCao with Id {request.IdBaoCao}");

                return Ok("Update successful");
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, $"Error updating DuAn: {ex.Message}");
            }
        }

        [HttpDelete("{IdDuAn}/baocaos/{IdBaoCao}")]
        public async Task<ActionResult> Delete(int IdBaoCao, int IdDuAn)
        {
            try
            {
                // Kiểm tra sự tồn tại của dự án (DuAn) với IdDuAn
                var duAn = await _duAnServicce.GetById(IdDuAn);
                if (duAn == null)
                {
                    return NotFound($"Cannot find DuAn with Id {IdDuAn}");
                }

                var affectedResult = await _baoCaoService.Delete(IdBaoCao, IdDuAn);
                if (affectedResult == 0)
                    return NotFound($"Cannot delete BaoCao with Id {IdBaoCao}");

                return Ok("Delete successful");
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, $"Error deleting BaoCao: {ex.Message}");
            }
        }
    }
}
