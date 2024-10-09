using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using QLDuASolution.ViewModels.Catalog.DuAns;
using QLDuASolution.ViewModels.Catalog.TaiKhoan;

namespace QLDuAnSolution.Admin.Controllers
{
    public class DuAnController : Controller
    {
        private readonly Uri baseAddress = new Uri("https://localhost:7186/api");
        private readonly HttpClient _httpClient;
        public DuAnController()
        {
            _httpClient = new HttpClient
            {
                BaseAddress = baseAddress
            };
        }

        [HttpGet]
        public IActionResult Index()
        {
            List<DuAnViewModel> duAnViewModels = new List<DuAnViewModel>();
            try
            {
                //HttpResponseMessage httpResponse = _httpClient.GetAsync(_httpClient.BaseAddress + "/api/User").Result;
                HttpResponseMessage httpResponse = _httpClient.GetAsync(_httpClient.BaseAddress + "/DuAn").Result;



                if (httpResponse.IsSuccessStatusCode)
                {
                    string data = httpResponse.Content.ReadAsStringAsync().Result;
                    duAnViewModels = JsonConvert.DeserializeObject<List<DuAnViewModel>>(data);
                }
                else
                {
                    // Nếu API trả về lỗi
                    ViewBag.ErrorMessage = "Lỗi từ API: " + httpResponse.StatusCode;
                }
            }
            catch (Exception ex)
            {
                // Nếu có ngoại lệ
                ViewBag.ErrorMessage = "Đã có lỗi xảy ra: " + ex.Message;
            }

            // Truyền dữ liệu vào View
            return View(duAnViewModels);
        }
    }
}
