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
            var idNhanVien = nhanVien?.IdNhanVien; // Thêm dấu hỏi để tránh null reference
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

                    // Check if data was successfully retrieved
                    if (periodViewModels == null || !periodViewModels.Any())
                    {
                        ViewBag.ErrorMessage = "No periods found for this project.";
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
            return View(periodViewModels);
        }

    }
}
