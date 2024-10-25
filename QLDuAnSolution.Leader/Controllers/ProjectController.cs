using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using QLDuASolution.ViewModels.Catalog.BaoCao;
using QLDuASolution.ViewModels.Catalog.DuAns;
using QLDuASolution.ViewModels.Catalog.GiaDoans;
using QLDuASolution.ViewModels.Catalog.NhomPhatTrien;
using QLDuASolution.ViewModels.Catalog.TaiKhoan;
using System.Text;
using Microsoft.Extensions.Logging; // Thêm dòng này để sử dụng ILogger

namespace QLDuAnSolution.WebApp.Controllers
{
    public class ProjectController : Controller
    {
        private readonly Uri baseAddress = new Uri("https://localhost:7186/api");
        private readonly HttpClient _httpClient;
        private readonly ILogger<ProjectController> _logger; // Thêm logger vào field

        public ProjectController(ILogger<ProjectController> logger)
        {
            _logger = logger;
            _httpClient = new HttpClient
            {
                BaseAddress = baseAddress
            };
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            List<DuAnViewModel> duAnList = new List<DuAnViewModel>();
            List<GiaiDoanViewModel> giaiDoanList = new List<GiaiDoanViewModel>();
            List<NhomPhatTrienViewModel> nhomPhatTrienList = new List<NhomPhatTrienViewModel>();
            List<BaoCaoViewModel> baoCaoList = new List<BaoCaoViewModel>();

            try
            {
                // Lấy dữ liệu dự án
                HttpResponseMessage duAnResponse = await _httpClient.GetAsync(_httpClient.BaseAddress + "/DuAn");
                if (duAnResponse.IsSuccessStatusCode)
                {
                    string duAnData = await duAnResponse.Content.ReadAsStringAsync();
                    duAnList = JsonConvert.DeserializeObject<List<DuAnViewModel>>(duAnData);
                }


                // Lấy dữ liệu giai đoạn
                HttpResponseMessage giaiDoanResponse = await _httpClient.GetAsync(_httpClient.BaseAddress + "/GiaiDoan");
                if (giaiDoanResponse.IsSuccessStatusCode)
                {
                    string giaiDoanData = await giaiDoanResponse.Content.ReadAsStringAsync();
                    giaiDoanList = JsonConvert.DeserializeObject<List<GiaiDoanViewModel>>(giaiDoanData);
                }

                // Lấy dữ liệu nhóm phát triển
                HttpResponseMessage nhomResponse = await _httpClient.GetAsync(_httpClient.BaseAddress + "/NhomPhatTrien");
                if (nhomResponse.IsSuccessStatusCode)
                {
                    string nhomData = await nhomResponse.Content.ReadAsStringAsync();
                    nhomPhatTrienList = JsonConvert.DeserializeObject<List<NhomPhatTrienViewModel>>(nhomData);
                }

                // Lấy dữ liệu báo cáo
                HttpResponseMessage baoCaoResponse = await _httpClient.GetAsync(_httpClient.BaseAddress + "/BaoCao");
                if (baoCaoResponse.IsSuccessStatusCode)
                {
                    string baoCaoData = await baoCaoResponse.Content.ReadAsStringAsync();
                    baoCaoList = JsonConvert.DeserializeObject<List<BaoCaoViewModel>>(baoCaoData);
                }
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = "Đã có lỗi xảy ra: " + ex.Message;
            }



            // Truyền tất cả danh sách vào ViewBag
            ViewBag.GiaiDoanList = giaiDoanList;
            ViewBag.NhomPhatTrienList = nhomPhatTrienList;
            ViewBag.BaoCaoList = baoCaoList;

            return View(duAnList);
        }



    }
}
