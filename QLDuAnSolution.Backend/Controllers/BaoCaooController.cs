using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using QLDuAnSolution.Application.Catalog.BaoCao;
//using QLDuAnSolution.Application.Catalog.BaoCaoo;
using QLDuAnSolution.Application.Catalog.DuAns;
using QLDuAnSolution.Data.EF;
using QLDuAnSolution.Data.Entities;
using QLDuASolution.ViewModels.Catalog.BaoCao;


namespace QLDuAnSolution.Backend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BaoCaooController : ControllerBase
    {
        private readonly QLDuAnDBContext _context;
        private readonly IBaoCaoService _baoCaoService;
        private readonly IManageDuAnService _duAnServicce;

        public BaoCaooController(QLDuAnDBContext context, IBaoCaoService baoCaoService, IManageDuAnService duAnService)
        {
            _context = context;
            _baoCaoService = baoCaoService;
            _duAnServicce = duAnService;
        }

        [HttpGet]
        public IActionResult Get()
        {
            try
            {
                var baocaos = _context.BaoCaos.ToList();
                if (baocaos.Count == 0)
                {
                    return NotFound("Bao cao khong ton tai");
                }
                return Ok(baocaos);
            }
            catch (Exception ex)
            {

                return BadRequest(ex.Message);
            }
        }

        [HttpGet("BaoCao/{id}")]
        public IActionResult Get(int id)
        {
            try
            {
                var baocao = _context.BaoCaos.Find(id);
                if (baocao == null)
                {
                    return NotFound($"Bao cao co id {id} khong ton tai");
                }
                return Ok(baocao);
            }
            catch (Exception ex)
            {

                return BadRequest(ex.Message);
            }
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

        [HttpPost]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> Post([FromForm] BaoCaoCreateRequest request)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                var IdBaoCao = await _baoCaoService.Create(request);

                if (IdBaoCao == null || IdBaoCao <= 0)
                {
                    return BadRequest(new { Message = "Failed to create BaoCao. Please try again later." });
                }

                var baoCaoDetails = await _baoCaoService.Get(IdBaoCao);

                if (baoCaoDetails == null)
                {
                    return NotFound(new { Message = $"BaoCao with Id {IdBaoCao} not found." });
                }

                return CreatedAtAction(nameof(Get), new { IdBaoCao }, baoCaoDetails);
            }
            catch (Exception ex)
            {

                return BadRequest(ex.Message);
            }
        }

        [HttpPut]
        public async Task<ActionResult> Put([FromForm] BaoCaoUpdateRequest request)
        {
            if (request == null || request.IdBaoCao == 0)
            {
                if (request == null)
                {
                    return BadRequest("Du lieu khong hop le");
                }
                else if (request.IdBaoCao == 0)
                {
                    return BadRequest($"Bao cao co id {request.IdBaoCao} khong hop le");
                }
            }

            try
            {

                var baocao = await _context.BaoCaos.FindAsync(request.IdBaoCao);
                if (baocao == null)
                {
                    return NotFound($"Bao cao co id {request.IdBaoCao} khong ton tai");
                 
                }
                baocao.TieuDe = request.TieuDe;
                baocao.NoiDung = request.NoiDung;
                baocao.NgayGioTao = request.NgayGioTao;

                if (request.FileBaoCaos != null && request.FileBaoCaos.Length > 0)
                {
                    using (var memoryStream = new MemoryStream())
                    {
                        await request.FileBaoCaos.CopyToAsync(memoryStream);
                        baocao.FileBaoCao = memoryStream.ToArray(); // Chuyển file thành byte[]
                        baocao.FileNameBaoCao = request.FileBaoCaos.FileName; // Lưu tên tệp
                    }
                }
                _context.BaoCaos.Update(baocao);
                await _context.SaveChangesAsync();
                return Ok("Bao cao da duoc cap nhat");
            }
            catch (Exception ex)
            {

                return BadRequest(ex.Message);
            }
        }

        [HttpDelete]
        public IActionResult Delete(int id)
        {
            try
            {
                var baocao = _context.BaoCaos.Find(id);
                if (baocao == null)
                {
                    return NotFound($"Bao cao co id {id} khong ton tai");
                }
                _context.BaoCaos.Remove(baocao);
                _context.SaveChanges();
                return Ok("Bao cao da duoc xoa");
            }
            catch (Exception ex)
            {

                return BadRequest(ex.Message);
            }
        }
    }
}