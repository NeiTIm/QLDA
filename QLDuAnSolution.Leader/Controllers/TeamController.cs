using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using QLDuASolution.ViewModels.Catalog.GiaDoans;
using QLDuASolution.ViewModels.Catalog.NhanVien;
using QLDuASolution.ViewModels.Catalog.NhomPhatTrien;
using QLDuASolution.ViewModels.Catalog.TaiKhoan;
using System.Text;

namespace QLDuAnSolution.WebApp.Controllers
{
    public class TeamController : Controller
    {
        private readonly Uri baseAddress = new Uri("https://localhost:7186/api");
        private readonly HttpClient _httpClient;
        public TeamController()
        {
            _httpClient = new HttpClient
            {
                BaseAddress = baseAddress
            };
        }

        [HttpGet]
        public async Task<IActionResult> Index(int IdDuAn)
        {
            List<NhomPhatTrienViewModel> nhomPhatTrienViewModels = new List<NhomPhatTrienViewModel>();

            try
            {
                HttpResponseMessage httpResponse = await _httpClient.GetAsync($"{_httpClient.BaseAddress}/NhomPhatTrien/{IdDuAn}/nhoms");

                if (httpResponse.IsSuccessStatusCode)
                {
                    string data = await httpResponse.Content.ReadAsStringAsync();
                    nhomPhatTrienViewModels = JsonConvert.DeserializeObject<List<NhomPhatTrienViewModel>>(data);

                    if (nhomPhatTrienViewModels == null || !nhomPhatTrienViewModels.Any())
                    {
                        ViewBag.ErrorMessage = "Không có nhóm cho dự án này.";
                    }
                }
                else
                {
                    ViewBag.ErrorMessage = $"Lỗi từ API: {httpResponse.StatusCode} - {httpResponse.ReasonPhrase}";
                }
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = $"Đã có lỗi xảy ra: {ex.Message}";
            }

            return View(nhomPhatTrienViewModels);
        }



        [HttpGet]
        public async Task<IActionResult> IndexStaffWithoutTeam(int IdNhomPhatTrien)
        {
            List<NhanVienViewModel> nhanVienViewModels = new List<NhanVienViewModel>();
            ViewBag.IdNhomPhatTrien = IdNhomPhatTrien;
            try
            {
                HttpResponseMessage httpResponse = await _httpClient.GetAsync($"{_httpClient.BaseAddress}/NhanVien/{IdNhomPhatTrien}/nhanvienchuaconhom");

                if (httpResponse.IsSuccessStatusCode)
                {
                    string data = await httpResponse.Content.ReadAsStringAsync();
                    nhanVienViewModels = JsonConvert.DeserializeObject<List<NhanVienViewModel>>(data);
                }
                else
                {
                    ViewBag.ErrorMessage = "Lỗi từ API: " + httpResponse.StatusCode + " - " + await httpResponse.Content.ReadAsStringAsync();
                }
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = "Đã có lỗi xảy ra: " + ex.Message;
            }

            return View(nhanVienViewModels);
        }


    }
}
