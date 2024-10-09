using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using QLDuAnSolution.Application.Catalog.BaoCao;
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

        public BaoCaoController(IBaoCaoService baoCaoService)
        {
            _baoCaoService = baoCaoService;
        }


        [HttpGet]
        public async Task<ActionResult> Get()
        {
            var baoCaos = await _baoCaoService.GetAll();
            return Ok(baoCaos);
        }

        [HttpGet("{IdDuAn}/baocaos/{IdBaoCao}")]
        public async Task<ActionResult<BaoCaoViewModel>> GetById(int IdBaoCao,int IdDuAn)

        {
            try
            {
                var baocao = await _baoCaoService.GetById(IdBaoCao,IdDuAn);
                if (baocao == null)
                    return NotFound($"Cannot find BaoCao with Id {IdBaoCao}");
                return Ok(baocao);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, $"Error retrieving data from the server: {ex.Message}");
            }
        }

        [HttpPost("{IdDuAn}/baocaos")]
        public async Task<ActionResult> Create([FromForm] BaoCaoCreateRequest request, int IdDuAn)
        {
            // Validate the incoming request model
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            // Attempt to create the BaoCao (Report)
            var IdBaoCao = await _baoCaoService.Create(request);

            // Check if the creation failed (e.g., return value is 0)
            if (IdBaoCao == 0)
            {
                return BadRequest("Failed to create BaoCao. Please try again later.");
            }

            // Retrieve the newly created BaoCao details
            var giaidoan = await _baoCaoService.GetById(IdBaoCao, IdDuAn);

            // If the BaoCao was not found, return a 404
            if (giaidoan == null)
            {
                return NotFound($"BaoCao with Id {IdBaoCao} not found.");
            }

            // Return the Created response with the location and data
            return CreatedAtAction(nameof(GetById), new { IdBaoCao = IdBaoCao }, giaidoan);
        }
        [HttpPut("{IdDuAn}/baocaos/{IdBaoCao}")]
        public async Task<ActionResult> Update([FromBody] GiaiDoanUpdateRequest request)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                var affectedResult = await _baoCaoService.Update(request);
                if (affectedResult == 0)
                    return NotFound($"Cannot update BaoCao with Id {request.IdGiaiDoan}");

                return Ok("Update successful");
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, $"Error updating DuAn: {ex.Message}");
            }
        }

        [HttpDelete("{IdDuAn}/baocaos/{IdBaoCao}")]
        public async Task<ActionResult> Delete(int IdBaoCao,int IdDuAn)
        {
            try
            {
                var affectedResult = await _baoCaoService.Delete(IdBaoCao,IdDuAn);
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
