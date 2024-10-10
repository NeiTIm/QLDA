using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using QLDuAnSolution.Application.Catalog.GiaiDoan;
using QLDuAnSolution.Application.Catalog.NhomPhatTrien;
using QLDuASolution.ViewModels.Catalog.GiaDoans;
using QLDuASolution.ViewModels.Catalog.NhomPhatTrien;

namespace QLDuAnSolution.Backend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class NhomPhatTrienController : ControllerBase
    {
        private readonly INhomPhatTrienService _nhomPhatTrienService;

        public NhomPhatTrienController(INhomPhatTrienService nhomPhatTrienService)
        {
            _nhomPhatTrienService = nhomPhatTrienService;
        }

        [HttpGet]
        public async Task<ActionResult> Get()
        {
            var giaidoan = await _nhomPhatTrienService.GetAll();
            return Ok(giaidoan);
        }

        [HttpGet("{IdDuAn}/nhoms/{IdNhomPhatTrien}")]
        public async Task<ActionResult<NhomPhatTrienViewModel>> GetById(int IdNhomPhatTrien)

        {
            try
            {
                var nhom = await _nhomPhatTrienService.GetById(IdNhomPhatTrien);
                if (nhom == null)
                    return NotFound($"Cannot find Nhom with Id {IdNhomPhatTrien}");
                return Ok(nhom);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, $"Error retrieving data from the server: {ex.Message}");
            }
        }

        [HttpPost("{IdDuAn}/nhoms")]
        public async Task<ActionResult> Create([FromForm] NhomPhatTrienCreateRequest request)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                var IdNhomPhatTrien = await _nhomPhatTrienService.Create(request);
                if (IdNhomPhatTrien == 0)
                    return BadRequest("Creation failed.");

                var nhom = await _nhomPhatTrienService.GetById(IdNhomPhatTrien);
                return CreatedAtAction(nameof(GetById), new { IdNhomPhatTrien = IdNhomPhatTrien }, nhom);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, $"Error creating DuAn: {ex.Message}");
            }
        }

        [HttpPut("{IdDuAn}/nhoms/{IdNhomPhatTrien}")]
        public async Task<ActionResult> Update([FromBody] NhomPhatTrienUpdateRequest request)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                var affectedResult = await _nhomPhatTrienService.Update(request);
                if (affectedResult == 0)
                    return NotFound($"Cannot update Nhom with Id {request.IdNhomPhatTrien}");

                return Ok("Update successful");
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, $"Error updating DuAn: {ex.Message}");
            }
        }

        [HttpDelete("{IdDuAn}/nhoms/{IdNhomPhatTrien}")]
        public async Task<ActionResult> Delete(int IdNhomPhatTrien)
        {
            try
            {
                var affectedResult = await _nhomPhatTrienService.Delete(IdNhomPhatTrien);
                if (affectedResult == 0)
                    return NotFound($"Cannot delete Nhom with Id {IdNhomPhatTrien}");

                return Ok("Delete successful");
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, $"Error deleting Nhom: {ex.Message}");
            }
        }
    }
}
