    using Microsoft.AspNetCore.Http;
    using Microsoft.AspNetCore.Mvc;
    using QLDuAnSolution.Application.Catalog.GiaiDoan;
using QLDuASolution.ViewModels.Catalog.DuAns;
    using QLDuASolution.ViewModels.Catalog.GiaDoans;

    namespace QLDuAnSolution.Backend.Controllers
    {
        [Route("api/[controller]")]
        [ApiController]
        public class GiaiDoanController : ControllerBase
        {
            private readonly IGiaiDoanService _giaiDoanService;

            public GiaiDoanController(IGiaiDoanService giaidoanService)
            {
                _giaiDoanService = giaidoanService;
            }

            [HttpGet]
            public async Task<ActionResult> Get()
            {
                var giaidoan = await _giaiDoanService.GetAll();
                return Ok(giaidoan);
            }

            [HttpGet("{IdDuAn}/giaidoans/{IdGiaiDoan}")]
            public async Task<ActionResult<GiaiDoanUpdateRequest>> GetById(int IdGiaiDoan)

            {
                try
                {
                    var giaidoan = await _giaiDoanService.GetById(IdGiaiDoan);
                    if (giaidoan == null)
                        return NotFound($"Cannot find GiaiDoan with Id {IdGiaiDoan}");
                    return Ok(giaidoan);
                }
                catch (Exception ex)
                {
                    return StatusCode(StatusCodes.Status500InternalServerError, $"Error retrieving data from the server: {ex.Message}");
                }
            }



            [HttpGet("{IdDuAn}/giaidoan")]
            public async Task<ActionResult<List<GiaiDoanViewModel>>> GetByIdDuAn(int IdDuAn)
            {
                try
                {
                    var giaiDoans = await _giaiDoanService.GetByIdDuAn(IdDuAn);
                    if (giaiDoans == null || !giaiDoans.Any())
                        return NotFound($"Cannot find GiaiDoan(s) for DuAn with Id {IdDuAn}");

                    return Ok(giaiDoans);
                }
                catch (Exception ex)
                {
                    return StatusCode(StatusCodes.Status500InternalServerError, $"Error retrieving data from the server: {ex.Message}");
                }
            }
        [HttpGet("giaidoan/{IdGiaiDoan}")]
        public async Task<ActionResult<GiaiDoanViewModel>> GetByIdGiaiDoan(int IdGiaiDoan)
        {
            try
            {
                // Gọi phương thức service để lấy dữ liệu theo IdGiaiDoan
                var giaiDoan = await _giaiDoanService.GetByIdGiaiDoan(IdGiaiDoan);
                if (giaiDoan == null)
                    return NotFound($"Cannot find GiaiDoan with Id {IdGiaiDoan}");

                return Ok(giaiDoan);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, $"Error retrieving data from the server: {ex.Message}");
            }
        }





        [HttpPost("{IdDuAn}/giaidoans")]
            public async Task<ActionResult> Create([FromBody] GiaiDoanCreateRequest request)
            {
                try
                {
                    if (!ModelState.IsValid)
                        return BadRequest(ModelState);

                    var IdGiaiDoan = await _giaiDoanService.Create(request);
                    if (IdGiaiDoan == 0)
                        return BadRequest("Creation failed.");

                    var giaidoan = await _giaiDoanService.GetById(IdGiaiDoan);
                    return CreatedAtAction(nameof(GetById), new { IdGiaiDoan = IdGiaiDoan }, giaidoan);
                }
                catch (Exception ex)
                {
                    return StatusCode(StatusCodes.Status500InternalServerError, $"Error creating DuAn: {ex.Message}");
                }
            }


            [HttpPut ("{IdDuAn}/giaidoans/{IdGiaiDoan}")]
            public async Task<ActionResult> Update([FromBody] GiaiDoanUpdateRequest request)
            {
                try
                {
                    if (!ModelState.IsValid)
                        return BadRequest(ModelState);

                    var affectedResult = await _giaiDoanService.Update(request);
                    if (affectedResult == 0)
                        return NotFound($"Cannot update DuAn with Id {request.IdGiaiDoan}");

                    return Ok("Update successful");
                }
                catch (Exception ex)
                {
                    return StatusCode(StatusCodes.Status500InternalServerError, $"Error updating DuAn: {ex.Message}");
                }
            }

        [HttpDelete("giaidoan/{IdGiaiDoan}")]
        public async Task<ActionResult> Delete(int IdGiaiDoan)
        {
            try
            {
                var affectedResult = await _giaiDoanService.Delete(IdGiaiDoan);
                if (affectedResult == 0)
                    return NotFound($"Cannot delete GiaiDoan with Id {IdGiaiDoan}");

                return Ok("Delete successful");
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, $"Error deleting GiaiDoan: {ex.Message}");
            }
        }

        [HttpGet("giaidoan/{idGiaiDoan}/progress")]
        public async Task<IActionResult> GetGiaiDoanProgress(int idGiaiDoan)
        {
            var progress = await _giaiDoanService.CalculateProgress(idGiaiDoan);

            if (progress == 0)
            {
                return NotFound("No tasks found or progress is 0%");
            }

            return Ok(progress);
        }


    }
}
