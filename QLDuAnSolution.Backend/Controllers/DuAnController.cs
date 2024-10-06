using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using QLDuAnSolution.Application.Catalog.DuAns;
using QLDuASolution.ViewModels.Catalog.DuAns;

namespace QLDuAnSolution.Backend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DuAnController : ControllerBase
    {
        private readonly IPublicDuAnService _publicDuAnService;
        public DuAnController(IPublicDuAnService publicDuAnService) { 
            _publicDuAnService = publicDuAnService;
            }
        [HttpGet]
       
            public async Task<ActionResult<List<DuAnViewModel>>> Get()
            {
                try
                {
                    var duan = await _publicDuAnService.GetAll();
                    return Ok(duan);
                }
                catch (Exception ex)
                {
                    // Log lỗi nếu cần
                    return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
                }
            }

    }
}
