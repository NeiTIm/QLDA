using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using QLDuAnSolution.Application.Catalog.DuAns;
using QLDuASolution.ViewModels.Catalog.DuAns;
using System.Threading.Tasks;
using System.Collections.Generic;
using QLDuAnSolution.Application.Catalog.DuAnImg;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using QLDuAnSolution.Data.EF;

namespace QLDuAnSolution.Backend.Controllers
{
    //[Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class DuAnController : ControllerBase
    {
        private readonly IPublicDuAnService _publicDuAnService;
        private readonly IManageDuAnService _manageDuAnService;

        private readonly QLDuAnDBContext _dbContext; // Khai báo DbContext
        public DuAnController(IPublicDuAnService publicDuAnService, IManageDuAnService manageDuAnService, QLDuAnDBContext dbContext)
        {
            _publicDuAnService = publicDuAnService;
            _manageDuAnService = manageDuAnService;
            _dbContext = dbContext;
        }

        [HttpGet]
        public async Task<ActionResult> Get()
        {
            var duan = await _publicDuAnService.GetAll();
            return Ok(duan);
        }

        [HttpGet("duans/{IdDuAn}")]
        public async Task<ActionResult> GetById(int IdDuAn)
        {
            try
            {
                var duan = await _manageDuAnService.GetById(IdDuAn);
                if (duan == null)
                    return NotFound($"Cannot find DuAn with Id {IdDuAn}");
                return Ok(duan);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, $"Error retrieving data from the server: {ex.Message}");
            }
        }

        [HttpGet("public-paging")]
        public async Task<ActionResult<List<DuAnViewModel>>> Get([FromQuery] GetPublicDuAnPagingRequest request)
        {
            try
            {
                var duan = await _publicDuAnService.GetAllByIdDuAn(request);
                return Ok(duan);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, $"Error retrieving data: {ex.Message}");
            }
        }

        [HttpPost]
        public async Task<ActionResult> Create([FromBody] DuAnCreateRequest request)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                var IdDuAn = await _manageDuAnService.Create(request);
                if (IdDuAn == 0)
                    return BadRequest("Creation failed.");

                var duan = await _manageDuAnService.GetById(IdDuAn);
                return CreatedAtAction(nameof(GetById), new { IdDuAn = IdDuAn }, duan);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, $"Error creating DuAn: {ex.Message}");
            }
        }
        [HttpPut("{IdDuAn}/duans")]
        public async Task<ActionResult> Update([FromBody] DuAnUpdateRequest request)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                var affectedResult = await _manageDuAnService.Update(request);
                if (affectedResult == 0)
                    return NotFound($"Cannot update DuAn with Id {request.IdDuAn}");

                return Ok("Update successful");
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, $"Error updating DuAn: {ex.Message}");
            }
        }


        [HttpDelete("duans/{IdDuAn}")]
        public async Task<ActionResult> Delete(int IdDuAn)
        {
            try
            {
                var affectedResult = await _manageDuAnService.Delete(IdDuAn);
                if (affectedResult == 0)
                    return NotFound($"Cannot delete DuAn with Id {IdDuAn}");

                return Ok("Delete successful");
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, $"Error deleting DuAn: {ex.Message}");
            }
        }

        //image
        [HttpPost("{IdDuAn}/images")]
        public async Task<ActionResult> Create(int IdDuAn, [FromForm] DuAnImgCreateRequest request)
        {
            try
            {
                // Kiểm tra tính hợp lệ của model
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                // Thêm hình ảnh vào dự án
                var imageId = await _manageDuAnService.AddImages(IdDuAn, request);


                if (imageId == 0)
                    return BadRequest("Creation failed.");

                // Lấy thông tin hình ảnh vừa được tạo
                var image =  _manageDuAnService.GetImageById(IdDuAn, imageId);

                // Trả về response Created với thông tin hình ảnh
                return CreatedAtAction(nameof(GetImageById), new { IdImage = imageId }, image);
            }
            catch (Exception ex)
            {
                // Xử lý lỗi và trả về status code 500 với thông báo lỗi
                return StatusCode(StatusCodes.Status500InternalServerError, $"Error creating DuAn: {ex.Message}");
            }
        }


        [HttpGet("{IdDuAn}/images/{IdImage}")]
        public async Task<ActionResult> GetImageById(int IdDuAn, int IdImage)
        {
            try
            {
                var image = await  _manageDuAnService.GetImageById(IdDuAn, IdImage);
                if (image == null)
                    return NotFound($"Cannot find image with Id {IdImage}");
                return Ok(image);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, $"Error retrieving image data from the server: {ex.Message}");
            }
        }



        [HttpPut("{IdDuAn}/images/{IdImage}")]
        public async Task<ActionResult> UpdateImage(int IdImage, [FromBody] DuAnImgUpDateRequest request)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                // Gọi phương thức cập nhật hình ảnh trong dịch vụ
                var affectedResult = await _manageDuAnService.UpdateImages(IdImage, request);

                if (affectedResult == 0)
                    return NotFound($"Cannot update image with Id {IdImage}");

                return Ok("Update successful");
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, $"Error updating image: {ex.Message}");
            }
        }

        [HttpDelete("{IdDuAn}/images/{IdImage}")]
        public async Task<ActionResult> RemoveImages(int IdImage)
        {
            try
            {
                var affectedResult = await _manageDuAnService.RemoveImages  (IdImage);
                if (affectedResult == 0)
                    return NotFound($"Cannot delete DuAn with Id {IdImage}");

                return Ok("Delete successful");
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, $"Error deleting DuAn: {ex.Message}");
            }
        }

        [HttpGet("{IdDuAn}/giaidoan")]


        [HttpGet("GiaiDoan/{IdDuAn}")]
        public async Task<ActionResult> GetGiaiDoanById(int IdDuAn)
        {
            try
            {
                // Lấy thông tin GiaiDoan từ service
                var giaiDoan = await _manageDuAnService.GetGiaiDoan(IdDuAn);

                // Kiểm tra nếu không có dữ liệu
                if (giaiDoan == null || !giaiDoan.Any())
                {
                    return NotFound($"Cannot find GiaiDoan for DuAn with Id {IdDuAn}");
                }

                // Trả về dữ liệu nếu có
                return Ok(giaiDoan);
            }
            catch (Exception ex)
            {
                // Trả về lỗi server nếu có ngoại lệ
                return StatusCode(StatusCodes.Status500InternalServerError, $"Error retrieving data from the server: {ex.Message}");
            }
        }


        [HttpGet("NhomPhatTrien/{IdDuAn}")]
        public async Task<ActionResult> GetNhomPhatTrien(int IdDuAn)
        {
            try
            {
                // Lấy thông tin GiaiDoan từ service
                var giaiDoan = await _manageDuAnService.GetNhomPhatTrien(IdDuAn);

                // Kiểm tra nếu không có dữ liệu
                if (giaiDoan == null || !giaiDoan.Any())
                {
                    return NotFound($"Cannot find GiaiDoan for DuAn with Id {IdDuAn}");
                }

                // Trả về dữ liệu nếu có
                return Ok(giaiDoan);
            }
            catch (Exception ex)
            {
                // Trả về lỗi server nếu có ngoại lệ
                return StatusCode(StatusCodes.Status500InternalServerError, $"Error retrieving data from the server: {ex.Message}");
            }
        }


        [HttpGet("Search")]
        public async Task<IActionResult> Search(string query)
        {
            if (string.IsNullOrEmpty(query))
            {
                return BadRequest("Query cannot be empty.");
            }

            var duAnList = await _dbContext.DuAns
                .Where(d => d.TenDuAn.Contains(query)) // Tìm kiếm theo tên
                .ToListAsync();

            return Ok(duAnList);
        }


        [HttpGet("{IdDuAn}/progress")]
        public async Task<ActionResult<double>> GetProjectProgress(int IdDuAn)
        {
            try
            {
                // Gọi phương thức CalculateProjectProgress để tính tiến độ dự án
                double progress = await _manageDuAnService.CalculateProjectProgress(IdDuAn);

                // Trả về tiến độ dưới dạng phần trăm
                return Ok(progress);
            }
            catch (Exception ex)
            {
                // Xử lý lỗi và trả về status code 500 với thông báo lỗi
                return StatusCode(StatusCodes.Status500InternalServerError, $"Error calculating project progress: {ex.Message}");
            }
        }

    }


}
