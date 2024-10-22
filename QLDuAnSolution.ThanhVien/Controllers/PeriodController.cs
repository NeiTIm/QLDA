using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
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

            return View(periodViewModels);
        }

    }
}
