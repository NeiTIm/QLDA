using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;
using QLDuAnSolution.WebAdmin.Services;
using QLDuASolution.ViewModels.Catalog.TaiKhoan;


namespace QLDuAnSolution.WebAdmin.Controllers
{
    public class TaiKhoanController : Controller
    {
        private readonly ITaiKhoanApiClient _userApiClient;
        private readonly IConfiguration _configuration;
        public TaiKhoanController(ITaiKhoanApiClient userApiClient,
      
         IConfiguration configuration)
        {
            _userApiClient = userApiClient;
            _configuration = configuration;
         
        }

        public async Task<IActionResult> Index(string keyword, int pageIndex = 1, int pageSize = 10)
        {
            var request = new TaiKhoanPagingRequest()
            {
                Keyword = keyword,
                PageIndex = pageIndex,
                PageSize = pageSize
            };
            var data = await _userApiClient.GetTaiKhoanPagings(request);
            ViewBag.Keyword = keyword;
            if (TempData["result"] != null)
            {
                ViewBag.SuccessMsg = TempData["result"];
            }
            return View(data);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

      

    }
}
