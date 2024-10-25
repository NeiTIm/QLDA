using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using QLDuAnSolution.Data.EF;
using QLDuASolution.ViewModels.Catalog.GiaDoans;
using System.Reflection;
using System.Text;

namespace QLDuAnSolution.WebApp.Controllers
{
    public class PeriodController : Controller
    {
        private readonly QLDuAnDBContext _context;
        private readonly Uri baseAddress = new Uri("https://localhost:7186/api");
        private readonly HttpClient _httpClient;
        public PeriodController(QLDuAnDBContext context)
        {
            _context = context;
            _httpClient = new HttpClient
            {
                BaseAddress = baseAddress
            };
        }

        [HttpGet]
        public async Task<IActionResult> Index(int IdDuAn, int IdNhanVien)
        {
            var idTaiKhoan = HttpContext.Session.GetInt32("IdTaiKhoan");
            var nhanVien = await _context.NhanViens.FirstOrDefaultAsync(nv => nv.IdTaiKhoan == idTaiKhoan);
            var idNhanVien = nhanVien?.IdNhanVien; // Tránh null reference
            List<GiaiDoanViewModel> periodViewModels = new List<GiaiDoanViewModel>();

            try
            {
                // Gọi API lấy danh sách giai đoạn của dự án
                HttpResponseMessage httpResponse = await _httpClient.GetAsync($"{_httpClient.BaseAddress}/GiaiDoan/{IdDuAn}/giaidoan");

                if (httpResponse.IsSuccessStatusCode)
                {
                    string data = await httpResponse.Content.ReadAsStringAsync();
                    periodViewModels = JsonConvert.DeserializeObject<List<GiaiDoanViewModel>>(data);

                    // Kiểm tra nếu không có giai đoạn nào
                    if (periodViewModels == null || !periodViewModels.Any())
                    {
                        ViewBag.ErrorMessage = "No periods found for this project.";
                    }
                    else
                    {
                        // Gọi API lấy tiến độ cho từng giai đoạn
                        foreach (var period in periodViewModels)
                        {
                            // Gọi API lấy tiến độ cho từng giai đoạn
                            HttpResponseMessage progressResponse = await _httpClient.GetAsync($"{_httpClient.BaseAddress}/GiaiDoan/giaidoan/{period.IdGiaiDoan}/progress");

                            if (progressResponse.IsSuccessStatusCode)
                            {
                                string progressData = await progressResponse.Content.ReadAsStringAsync();
                                period.GiaiDoanProgress = JsonConvert.DeserializeObject<int>(progressData); // Gán tiến độ vào model
                            }
                            else
                            {
                                period.GiaiDoanProgress = 0; // Nếu không có tiến độ, gán giá trị mặc định
                            }
                        }
                    }
                }
                else
                {
                    ViewBag.ErrorMessage = $"API Error: {httpResponse.StatusCode} - {httpResponse.ReasonPhrase}";
                }
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = $"An error occurred: {ex.Message}";
            }

            ViewBag.IdNhanVien = idNhanVien;
            return View(periodViewModels); // Trả về view với danh sách giai đoạn và tiến độ
        }


    }
}
