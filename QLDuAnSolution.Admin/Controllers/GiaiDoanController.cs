using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using QLDuASolution.ViewModels.Catalog.GiaDoans;
using QLDuASolution.ViewModels.Catalog.NhomPhatTrien;
using System.Text;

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
                HttpResponseMessage httpResponse = _httpClient.GetAsync(_httpClient.BaseAddress + "/GiaiDoan").Result;

                if (httpResponse.IsSuccessStatusCode)
                {
                    string data = httpResponse.Content.ReadAsStringAsync().Result;
                    giaiDoanViewModels = JsonConvert.DeserializeObject<List<GiaiDoanViewModel>>(data);
                }
                else
                {
                    ViewBag.ErrorMessage = "Lỗi từ API: " + httpResponse.StatusCode;
                }
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = "Đã có lỗi xảy ra: " + ex.Message;
            }

            return View(giaiDoanViewModels);
        }

        [HttpGet]
        public IActionResult Create(int id)
        {
            ViewBag.IdDuAn = id;
            return View();
        }
        [HttpPost]
        public IActionResult Create(GiaiDoanCreateRequest model)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    var id = model.IdDuAn; // Ensure model contains the correct IdDuAn
                    var jsonContent = JsonConvert.SerializeObject(model);
                    var content = new StringContent(jsonContent, Encoding.UTF8, "application/json");

                    HttpResponseMessage httpResponse = _httpClient.PostAsync(_httpClient.BaseAddress + $"/GiaiDoan/{id}/giaidoans", content).Result;

                    if (httpResponse.IsSuccessStatusCode)
                    {
                        TempData["successMessage"] = "Giai đoạn đã được tạo thành công.";
                        return RedirectToAction("Index", "DuAn");
                    }
                    else
                    {
                        TempData["errorMessage"] = "Lỗi từ API: " + httpResponse.StatusCode;
                    }
                }
                else
                {
                    TempData["errorMessage"] = "Dữ liệu không hợp lệ.";
                }
            }
            catch (Exception ex)
            {
                TempData["errorMessage"] = "Đã xảy ra lỗi: " + ex.Message;
            }

            return View(model); // Trả lại view với model nếu có lỗi
        }



    }
}