using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using QLDuAnSolution.Data.EF;
using QLDuAnSolution.Data.Entities;
using QLDuASolution.ViewModels.Catalog.DuAns;
using QLDuASolution.ViewModels.Catalog.GiaDoans;
using QLDuASolution.ViewModels.Catalog.NhanVien;
using QLDuASolution.ViewModels.Catalog.NhomPhatTrien;
using System.Security.Claims;

namespace QLDuAnSolution.ThanhVien.Controllers
{
    public class DuAnThanhVienController : Controller
    {
        private readonly Uri baseAddress = new Uri("https://localhost:7186/api");
        private readonly HttpClient _httpClient;
        private readonly QLDuAnDBContext _context;
        public DuAnThanhVienController(QLDuAnDBContext context)
        {
            _context = context;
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

               
                    ViewBag.IdNhanVien= idNhanVien;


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


        [HttpGet]
        public async Task<IActionResult> XemNhom(int IdDuAn)
        {
            List<NhomPhatTrienViewModel> nhomPhatTrienViewModels = new List<NhomPhatTrienViewModel>();
            var idTaiKhoan = HttpContext.Session.GetInt32("IdTaiKhoan");
            try
            {

                var hoTenNV = _context.NhanViens
                                   .Where(nv => nv.IdTaiKhoan == idTaiKhoan)
                                   .Select(nv => nv.HoTenNV)  // Giả sử IdNhanVien là cột chứa tên nhân viên
                                   .FirstOrDefault();
                ViewBag.HoTenNV = hoTenNV;

                // Kiểm tra xem IdDuAn có đúng hay không
                Console.WriteLine($"Dự án ID: {IdDuAn}");

                // Gọi API hoặc truy vấn DB để lấy giai đoạn của dự án theo IdDuAn
                HttpResponseMessage httpResponse = await _httpClient.GetAsync($"api/NhomPhatTrien/{IdDuAn}/nhoms");

                if (httpResponse.IsSuccessStatusCode)
                {
                    string data = await httpResponse.Content.ReadAsStringAsync();
                    nhomPhatTrienViewModels = JsonConvert.DeserializeObject<List<NhomPhatTrienViewModel>>(data);

                    // Kiểm tra xem dữ liệu đã được lấy đúng chưa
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
        //[HttpGet("{IdNhanVien}/giaidoan/{IdGiaiDoan}/congviec")]
        [HttpGet]
        public async Task<IActionResult> XemGiaiDoan(int MaDuAn)
        {
            
            List<GiaiDoanViewModel> giaiDoanViewModels = new List<GiaiDoanViewModel>();
            // Lấy IdTaiKhoan từ session
            var idTaiKhoan = HttpContext.Session.GetInt32("IdTaiKhoan");

            try
            {
                var idNhanVien = _context.NhanViens
                                   .Where(nv => nv.IdTaiKhoan == idTaiKhoan)
                                   .Select(nv => nv.IdNhanVien)  // Giả sử IdNhanVien là cột chứa tên nhân viên
                                   .FirstOrDefault();


                ViewBag.IdNhanVien = idNhanVien;
                var hoTenNV = _context.NhanViens
                                   .Where(nv => nv.IdTaiKhoan == idTaiKhoan)
                                   .Select(nv => nv.HoTenNV)  // Giả sử IdNhanVien là cột chứa tên nhân viên
                                   .FirstOrDefault();
                ViewBag.HoTenNV = hoTenNV;
                // Kiểm tra xem MaDuAn có đúng hay không
                Console.WriteLine($"Dự án ID: {MaDuAn}");

                // Gọi API hoặc truy vấn DB để lấy giai đoạn của dự án theo MaDuAn
                HttpResponseMessage httpResponse = await _httpClient.GetAsync($"api/GiaiDoan/{MaDuAn}/giaidoan");
                if (httpResponse.IsSuccessStatusCode)
                {
                    string data = await httpResponse.Content.ReadAsStringAsync();
                    giaiDoanViewModels = JsonConvert.DeserializeObject<List<GiaiDoanViewModel>>(data);

                    if (giaiDoanViewModels == null || !giaiDoanViewModels.Any())
                    {
                        ViewBag.ErrorMessage = "Không có giai đoạn cho dự án này.";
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
          
            return View(giaiDoanViewModels);
        }

       
        [HttpGet]
        public async Task<IActionResult> XemBaoCaoCongViec(int IdDuAn)
        {
            List<GiaiDoanViewModel> giaiDoanViewModels = new List<GiaiDoanViewModel>();

            try
            {
                // Kiểm tra xem IdDuAn có đúng hay không
                Console.WriteLine($"Dự án ID: {IdDuAn}");

                // Gọi API hoặc truy vấn DB để lấy giai đoạn của dự án theo IdDuAn
                HttpResponseMessage httpResponse = await _httpClient.GetAsync($"{_httpClient.BaseAddress}/GiaiDoan/{IdDuAn}/giaidoan");

                if (httpResponse.IsSuccessStatusCode)
                {
                    string data = await httpResponse.Content.ReadAsStringAsync();
                    giaiDoanViewModels = JsonConvert.DeserializeObject<List<GiaiDoanViewModel>>(data);

                    // Kiểm tra xem dữ liệu đã được lấy đúng chưa
                    if (giaiDoanViewModels == null || !giaiDoanViewModels.Any())
                    {
                        ViewBag.ErrorMessage = "Không có giai đoạn cho dự án này.";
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

            return View(giaiDoanViewModels);
        }

    }
}
