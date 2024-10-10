using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using QLDuASolution.ViewModels.Catalog.GiaDoans;
using QLDuASolution.ViewModels.Catalog.NhomPhatTrien;

namespace QLDuAnSolution.Admin.Controllers
{
    public class GiaiDoanController : Controller
    {
        private readonly Uri baseAddress = new Uri("https://localhost:7186/api");
        private readonly HttpClient _httpClient;
        public GiaiDoanController()
        {
            _httpClient = new HttpClient
            {
                BaseAddress = baseAddress
            };
        }

        [HttpGet]
        public IActionResult Index()
        {
            List<GiaiDoanViewModel> giaiDoanViewModels = new List<GiaiDoanViewModel>();
            try
            {
                //HttpResponseMessage httpResponse = _httpClient.GetAsync(_httpClient.BaseAddress + "/api/User").Result;
                HttpResponseMessage httpResponse = _httpClient.GetAsync(_httpClient.BaseAddress + "/GiaiDoan").Result;



                if (httpResponse.IsSuccessStatusCode)
                {
                    string data = httpResponse.Content.ReadAsStringAsync().Result;
                    giaiDoanViewModels = JsonConvert.DeserializeObject<List<GiaiDoanViewModel>>(data);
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
            return View(giaiDoanViewModels);
        }
    }
}