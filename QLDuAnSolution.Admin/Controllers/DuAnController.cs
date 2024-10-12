using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using QLDuASolution.ViewModels.Catalog.DuAns;
using QLDuASolution.ViewModels.Catalog.GiaDoans;
using QLDuASolution.ViewModels.Catalog.TaiKhoan;
using System.Text;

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
        public async Task<IActionResult> Index()
        {
            List<DuAnViewModel> duAnViewModels = new List<DuAnViewModel>();
            try
            {
                HttpResponseMessage httpResponse = await _httpClient.GetAsync(_httpClient.BaseAddress + "/DuAn");

                if (httpResponse.IsSuccessStatusCode)
                {
                    string data = await httpResponse.Content.ReadAsStringAsync();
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

        [HttpGet]
        public IActionResult Create(int id)  // Tham số 'id' nhận từ URL
        {
            // Logic để tạo GiaiDoan
            ViewBag.IdDuAn = id;
            return View();
        }
      
        //[HttpGet]
        //public async Task<IActionResult> IndexGiaiDoan(int IdDuAn)
        //{
        //    List<GiaiDoanViewModel> giaiDoanViewModels = new List<GiaiDoanViewModel>();
        //    try
        //    {
        //        // Gọi API lấy các giai đoạn của dự án với IdDuAn
        //        string requestUrl = $"{_httpClient.BaseAddress}/DuAn/{IdDuAn}/giaidoan";
        //        Console.WriteLine("Request URL: " + requestUrl);  // In ra URL để kiểm tra
        //        HttpResponseMessage httpResponse = await _httpClient.GetAsync(requestUrl);

        //        if (httpResponse.IsSuccessStatusCode)
        //        {
        //            // Đọc dữ liệu JSON từ API
        //            string data = await httpResponse.Content.ReadAsStringAsync();
        //            // Chuyển đổi dữ liệu JSON thành List<GiaiDoanViewModel>
        //            giaiDoanViewModels = JsonConvert.DeserializeObject<List<GiaiDoanViewModel>>(data);
        //        }
        //        else
        //        {
        //            // Nếu API trả về lỗi
        //            ViewBag.ErrorMessage = "Lỗi từ API: " + httpResponse.StatusCode;
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        // Nếu có ngoại lệ trong quá trình gọi API
        //        ViewBag.ErrorMessage = "Đã có lỗi xảy ra: " + ex.Message;
        //    }

        //    // Truyền IdDuAn vào View
        //    ViewBag.IdDuAn = IdDuAn;

        //    // Truyền dữ liệu vào View
        //    return View(giaiDoanViewModels);
        //}


    }
}
