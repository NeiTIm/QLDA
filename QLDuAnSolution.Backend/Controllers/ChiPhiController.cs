using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using QLDuAnSolution.Application.Catalog.ChiPhi;
using QLDuAnSolution.Application.Catalog.GiaiDoan;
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

        [HttpPost("{IdDuAn}/chiphis")]
        public async Task<ActionResult> Create([FromForm] ChiPhiCreateRequest request)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                var IdChiPhi = await _chiPhiService.Create(request);
                if (IdChiPhi == 0)
                    return BadRequest("Creation failed.");

                var chiphi = await _chiPhiService.GetById(IdChiPhi);
                return CreatedAtAction(nameof(GetById), new { IdChiPhi = IdChiPhi }, chiphi);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, $"Error creating DuAn: {ex.Message}");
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
    }
}
