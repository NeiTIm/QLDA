using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using QLDuASolution.ViewModels.Catalog.NhomPhatTrien;
using QLDuASolution.ViewModels.Catalog.TaiKhoan;

namespace QLDuAnSolution.Admin.Controllers
{
    public class NhomPhatTrienController : Controller
    {
        private readonly Uri baseAddress = new Uri("https://localhost:7186/api");
        private readonly HttpClient _httpClient;
        public NhomPhatTrienController()
        {
            _httpClient = new HttpClient
            {
                BaseAddress = baseAddress
            };
        }

        [HttpGet]
        public IActionResult Index()
        {
            List<NhomPhatTrienViewModel> phatTrienViewModels = new List<NhomPhatTrienViewModel>();
            try
            {
                //HttpResponseMessage httpResponse = _httpClient.GetAsync(_httpClient.BaseAddress + "/api/User").Result;
                HttpResponseMessage httpResponse = _httpClient.GetAsync(_httpClient.BaseAddress + "/NhomPhatTrien").Result;



                if (httpResponse.IsSuccessStatusCode)
                {
                    string data = httpResponse.Content.ReadAsStringAsync().Result;
                    phatTrienViewModels = JsonConvert.DeserializeObject<List<NhomPhatTrienViewModel>>(data);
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
            return View(phatTrienViewModels);
        }
    }
}
