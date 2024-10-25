using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using QLDuASolution.ViewModels.Catalog.BaoCao;
using QLDuASolution.ViewModels.Catalog.DuAns;
using QLDuASolution.ViewModels.Catalog.GiaDoans;
using QLDuASolution.ViewModels.Catalog.NhomPhatTrien;
using QLDuASolution.ViewModels.Catalog.TaiKhoan;
using System.Text;
using Microsoft.Extensions.Logging; // Thêm dòng này để sử dụng ILogger\
using QLDuAnSolution.Data.EF;

namespace QLDuAnSolution.WebApp.Controllers
{
    public class ProjectController : Controller
    {
        private readonly Uri baseAddress = new Uri("https://localhost:7186/api");
        private readonly HttpClient _httpClient;
        private readonly ILogger<ProjectController> _logger; // Thêm logger vào field
        private readonly QLDuAnDBContext _context;

        public ProjectController(QLDuAnDBContext context, ILogger<ProjectController> logger)
        {
            _context = context;
            _logger = logger;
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
            if (idTaiKhoan == null && Request.Query.ContainsKey("IdTaiKhoan"))
            {
                idTaiKhoan = int.Parse(Request.Query["IdTaiKhoan"]);
                HttpContext.Session.SetInt32("IdTaiKhoan", idTaiKhoan.Value); // Lưu vào session để sử dụng sau
            }

            if (idTaiKhoan == null)
            {
                ViewBag.ErrorMessage = "Không tìm thấy Id tài khoản. Vui lòng đăng nhập lại.";
                return View(new List<DuAnViewModel>());
            }



            List<DuAnViewModel> duAnViewModels = new List<DuAnViewModel>();

            try
            {
                var tenNhanVien = _context.NhanViens
                                    .Where(nv => nv.IdTaiKhoan == idTaiKhoan)
                                    .Select(nv => nv.HoTenNV)  // Giả sử HoTenNV là cột chứa tên nhân viên
                                    .FirstOrDefault();

                // Gán giá trị vào TempData
                TempData["TenNhanVien"] = tenNhanVien;
                var idNhanVien = _context.NhanViens
                                      .Where(nv => nv.IdTaiKhoan == idTaiKhoan)
                                      .Select(nv => nv.IdNhanVien)  // Giả sử IdNhanVien là cột chứa tên nhân viên
                                      .FirstOrDefault();


                ViewBag.IdNhanVien = idNhanVien;


                // Gọi API để lấy danh sách dự án của nhân viên theo IdTaiKhoan
                HttpResponseMessage httpResponse = await _httpClient.GetAsync($"api/NhanVien/{idTaiKhoan}/duans");

                if (httpResponse.IsSuccessStatusCode)
                {
                    string data = await httpResponse.Content.ReadAsStringAsync();
                    duAnViewModels = JsonConvert.DeserializeObject<List<DuAnViewModel>>(data);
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

            // Truyền dữ liệu vào View
            return View(duAnViewModels);
        }



    }
}
