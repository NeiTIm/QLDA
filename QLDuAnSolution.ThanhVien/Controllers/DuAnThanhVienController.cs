using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using QLDuAnSolution.Data.EF;
using QLDuASolution.ViewModels.Catalog.DuAns;

namespace QLDuAnSolution.ThanhVien.Controllers
{
    public class DuAnThanhVienController : Controller
    {
        private readonly Uri baseAddress = new Uri("https://localhost:7186/api");
        private readonly HttpClient _httpClient;
        public DuAnThanhVienController()
        {
            _httpClient = new HttpClient
            {
                BaseAddress = baseAddress
            };
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            // Lấy IdTaiKhoan từ session
            var idTaiKhoan = HttpContext.Session.GetInt32("IdTaiKhoan");

            if (idTaiKhoan == null)
            {
                // Nếu không có IdTaiKhoan trong session, yêu cầu người dùng đăng nhập lại
                ViewBag.ErrorMessage = "Không tìm thấy Id tài khoản. Vui lòng đăng nhập lại.";
                return View(new List<DuAnViewModel>());
            }

            List<DuAnViewModel> duAnViewModels = new List<DuAnViewModel>();

            try
            {
                // Gọi API để lấy danh sách dự án của nhân viên theo IdTaiKhoan
                HttpResponseMessage httpResponse = await _httpClient.GetAsync($"api/NhanVien/{idTaiKhoan}/duans");

                if (httpResponse.IsSuccessStatusCode)
                {
                    string data = await httpResponse.Content.ReadAsStringAsync();
                    duAnViewModels = JsonConvert.DeserializeObject<List<DuAnViewModel>>(data);
                }
                else
                {
                    // Xử lý nếu API trả về lỗi
                    ViewBag.ErrorMessage = "Lỗi từ API: " + httpResponse.StatusCode;
                }
            }
            catch (Exception ex)
            {
                // Xử lý ngoại lệ
                ViewBag.ErrorMessage = "Đã có lỗi xảy ra: " + ex.Message;
            }

            // Truyền dữ liệu vào View
            return View(duAnViewModels);
        }
    }
}
