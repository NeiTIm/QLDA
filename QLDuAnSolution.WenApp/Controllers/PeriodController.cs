using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using QLDuASolution.ViewModels.Catalog.CongViecs;
using QLDuASolution.ViewModels.Catalog.GiaDoans;
using System.Reflection;
using System.Text;

namespace QLDuAnSolution.WebApp.Controllers
{
    public class PeriodController : Controller
    {
        private readonly Uri baseAddress = new Uri("https://localhost:7186/api");
        private readonly HttpClient _httpClient;
        public PeriodController()
        {
            _httpClient = new HttpClient
            {
                BaseAddress = baseAddress
            };
        }

        [HttpGet]
        public async Task<IActionResult> Index(int IdDuAn)
        {
            List<GiaiDoanViewModel> periodViewModels = new List<GiaiDoanViewModel>();

            try
            {
                // Log the project ID
                Console.WriteLine($"Project ID: {IdDuAn}");

                // Fetch periods for the project by IdDuAn
                HttpResponseMessage httpResponse = await _httpClient.GetAsync($"{_httpClient.BaseAddress}/GiaiDoan/{IdDuAn}/giaidoan");

                if (httpResponse.IsSuccessStatusCode)
                {
                    string data = await httpResponse.Content.ReadAsStringAsync();
                    periodViewModels = JsonConvert.DeserializeObject<List<GiaiDoanViewModel>>(data);

                    // Kiểm tra dữ liệu có tồn tại không
                    if (periodViewModels == null || !periodViewModels.Any())
                    {
                        ViewBag.ErrorMessage = "No periods found for this project.";
                    }
                    else
                    {
                        // Tính toán phần trăm hoàn thành cho mỗi giai đoạn
                        foreach (var period in periodViewModels)
                        {
                            period.GiaiDoanProgress = await CalculateProgress(period.IdGiaiDoan);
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

            return View(periodViewModels);
        }

        private async Task<int> CalculateProgress(int idGiaiDoan)
        {
            // Gọi API để lấy danh sách các công việc thuộc giai đoạn
            HttpResponseMessage httpResponse = await _httpClient.GetAsync($"{_httpClient.BaseAddress}/CongViecs/{idGiaiDoan}/congviec");

            if (httpResponse.IsSuccessStatusCode)
            {
                string data = await httpResponse.Content.ReadAsStringAsync();
                var congViecs = JsonConvert.DeserializeObject<List<CongViecViewModel>>(data);

                if (congViecs != null && congViecs.Any())
                {
                    // Đếm số công việc đã hoàn thành
                    int completedTasks = congViecs.Count(cv => cv.TrangThai == 2); // 2 là trạng thái hoàn thành

                    // Tính phần trăm hoàn thành
                    return (int)((double)completedTasks / congViecs.Count() * 100);
                }
            }

            // Nếu không có công việc hoặc xảy ra lỗi, trả về tiến độ là 0%
            return 0;
        }

    }
}
