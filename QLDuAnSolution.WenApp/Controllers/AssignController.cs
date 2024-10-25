using Azure.Core;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using QLDuAnSolution.Data.EF;
using QLDuAnSolution.Data.Entities;
using QLDuASolution.ViewModels.Catalog.CongViecs;
using QLDuASolution.ViewModels.Catalog.PhanCongCongViec;
using System.Text;

namespace QLDuAnSolution.WebApp.Controllers
{
    public class AssignController : Controller
    {
        private readonly QLDuAnDBContext _context;
        private readonly Uri baseAddress = new Uri("https://localhost:7186/api");
        private readonly HttpClient _httpClient;

        public AssignController(QLDuAnDBContext context)
        {
            _context = context;
            _httpClient = new HttpClient
            {
                BaseAddress = baseAddress
            };
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> Create(int idCongViec, int idThanhVien)
        {
            var idTaiKhoan = HttpContext.Session.GetInt32("IdTaiKhoan");
            var nhanVien = await _context.NhanViens.FirstOrDefaultAsync(nv => nv.IdTaiKhoan == idTaiKhoan);

            if (nhanVien == null)
            {
                return StatusCode(StatusCodes.Status404NotFound, "Không tìm thấy nhân viên tương ứng.");
            }

            var idLeader = nhanVien.IdNhanVien;

            ViewBag.IdLeader = idLeader;
            ViewBag.IdCongViec = idCongViec;
            ViewBag.IdThanhVien = idThanhVien; // Lưu IdThanhVien vào ViewBag

            return View();
        }


        [HttpPost]
        public async Task<IActionResult> Create(PhanCongCongViecCreateRequest model)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    // Lấy IdCongViec từ model
                    var idCongViec = model.CongViecId;

                    var idLeader = model.IdNV_Leader;
                 
                    var idThanhVien = model.IdNV_ThanhVien;

                    // Lấy IdNhanVien từ model
                    var idNhanVien = model.IdNV_ThanhVien;

                    // Chuẩn bị nội dung JSON để gửi tới API
                    var jsonContent = JsonConvert.SerializeObject(model);
                    var content = new StringContent(jsonContent, Encoding.UTF8, "application/json");

                    // Gửi yêu cầu POST tới API
                    HttpResponseMessage httpResponse = _httpClient.PostAsync(_httpClient.BaseAddress +
                        $"/PhanCongCongViec/{idCongViec}/leader/{idLeader}/nhanvien/{idNhanVien}", content).Result;

                    // Kiểm tra phản hồi từ API
                    if (httpResponse.IsSuccessStatusCode)
                    {
                        TempData["successMessage"] = "Phân công đã được tạo thành công.";
                        return RedirectToAction("Index", "Project");
                    }
                    else
                    {
                        // Đọc thông báo lỗi từ API nếu có
                        var errorContent = await httpResponse.Content.ReadAsStringAsync();
                        TempData["errorMessage"] = $"Lỗi từ API: {httpResponse.StatusCode} - {errorContent}";
                    }
                }
                else
                {
                    TempData["errorMessage"] = "Dữ liệu không hợp lệ.";
                }
            }
            catch (Exception ex)
            {
                TempData["errorMessage"] = "Đã xảy ra lỗi: " + ex.Message;
            }

            // Trả lại view với model nếu có lỗi
            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> Details(int IdCongViec)
        {
            try
            {
                // Gọi API để lấy chi tiết phân công công việc theo IdCongViec
                var response = await _httpClient.GetAsync($"/api/PhanCongCongViec/{IdCongViec}/phancongs");

                if (!response.IsSuccessStatusCode)
                {
                    ViewBag.ErrorMessage = $"Lỗi từ API: {response.StatusCode} - {response.ReasonPhrase}";
                    return View();
                }

                // Đọc và chuyển đổi dữ liệu JSON thành đối tượng
                var data = await response.Content.ReadAsStringAsync();
                var phanCong = JsonConvert.DeserializeObject<PhanCongCongViecViewModel>(data);

                if (phanCong == null)
                {
                    ViewBag.ErrorMessage = "Không tìm thấy phân công công việc.";
                    return View();
                }

                // Trả về view cùng với model chứa thông tin phân công công việc
                return View(phanCong);
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = $"Đã xảy ra lỗi: {ex.Message}";
                return View();
            }
        }




    }
}
