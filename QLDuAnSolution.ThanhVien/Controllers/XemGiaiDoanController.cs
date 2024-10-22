using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using QLDuAnSolution.Data.EF;
using QLDuAnSolution.Data.Entities;
using QLDuASolution.ViewModels.Catalog.CongViecs;
using QLDuASolution.ViewModels.Catalog.GiaDoans;

namespace QLDuAnSolution.ThanhVien.Controllers
{

    public class XemGiaiDoanController : Controller
    {
        private readonly QLDuAnDBContext _context;
        private readonly Uri baseAddress = new Uri("https://localhost:7186/api");
        private readonly HttpClient _httpClient;
        public XemGiaiDoanController(QLDuAnDBContext context)
        {
            _context = context;
            _httpClient = new HttpClient
            {
                BaseAddress = baseAddress
            };
        }
        [HttpGet]
        public async Task<IActionResult> XemCongViec(int IdNhanVien,int IdGiaiDoan)
        {
            List<CongViecViewModel> congViecViewModels = new List<CongViecViewModel>();
            var idTaiKhoan = HttpContext.Session.GetInt32("IdTaiKhoan");
            try
            {
                var hoTenNV = _context.NhanViens
                                   .Where(nv => nv.IdTaiKhoan == idTaiKhoan)
                                   .Select(nv => nv.HoTenNV)  // Giả sử IdNhanVien là cột chứa tên nhân viên
                                   .FirstOrDefault();
                ViewBag.HoTenNV = hoTenNV;
                var idNhanVien = _context.NhanViens
                                  .Where(nv => nv.IdTaiKhoan == idTaiKhoan)
                                  .Select(nv => nv.IdNhanVien)  // Giả sử IdNhanVien là cột chứa tên nhân viên
                                  .FirstOrDefault();
                ViewBag.IdNhanVien = idNhanVien;
                Console.WriteLine($"Nhân viên ID: {IdNhanVien}");
                Console.WriteLine($"Giai đoạn ID: {IdGiaiDoan}");

                HttpResponseMessage httpResponse = await _httpClient.GetAsync($"api/NhanVien/{IdNhanVien}/giaidoan/{IdGiaiDoan}/congviec");
                //HttpResponseMessage httpResponse = await _httpClient.GetAsync($"api/NhanVien/3/giaidoan/1/congviec");
                if (httpResponse.IsSuccessStatusCode)
                {
                    string data = await httpResponse.Content.ReadAsStringAsync();
                    congViecViewModels = JsonConvert.DeserializeObject<List<CongViecViewModel>>(data);

                    if (congViecViewModels == null || !congViecViewModels.Any())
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

            return View(congViecViewModels);
        }
    }
}
