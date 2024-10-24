using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using QLDuAnSolution.Data.EF;
using QLDuASolution.ViewModels.Catalog.GiaDoans;
using QLDuASolution.ViewModels.Catalog.NhanVien;
using QLDuASolution.ViewModels.Catalog.NhomPhatTrien;
using QLDuASolution.ViewModels.Catalog.TaiKhoan;
using System.Text;

namespace QLDuAnSolution.WebApp.Controllers
{
    public class TeamController : Controller
    {
        private readonly QLDuAnDBContext _context;
        private readonly Uri baseAddress = new Uri("https://localhost:7186/api");
        private readonly HttpClient _httpClient;
        public TeamController(QLDuAnDBContext context)
        {
            _context = context;
            _httpClient = new HttpClient
            {
                BaseAddress = baseAddress
            };
        }

        [HttpGet]
        public async Task<IActionResult> Index(int IdNhanVien)
        {
            var idTaiKhoan = HttpContext.Session.GetInt32("IdTaiKhoan");
            var nhanVien = await _context.NhanViens.FirstOrDefaultAsync(nv => nv.IdTaiKhoan == idTaiKhoan);
            var idNhanVien = nhanVien?.IdNhanVien; // Thêm dấu hỏi để tránh null reference
            List<NhomPhatTrienViewModel> nhomPhatTrienViewModels = new List<NhomPhatTrienViewModel>();

            try
            {
                HttpResponseMessage httpResponse = await _httpClient.GetAsync($"{_httpClient.BaseAddress}/NhanVien/{idNhanVien}/nhomthuocnhanvien");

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


            ViewBag.IdNhanVien = idNhanVien;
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

        [HttpGet]
        public async Task<IActionResult> IndexNhanVienChuaCoNhomLeader(int IdNhomPhatTrien)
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
        [HttpGet]
        public async Task<IActionResult> EditNhomLeader(int IdNhanVien, int IdNhomPhatTrien)
        {
            // Tạo một đối tượng ViewModel rỗng
            NhanVienViewModel nhanVienViewModel = new NhanVienViewModel();

            try
            {
                // Gửi yêu cầu GET tới API để lấy thông tin nhân viên
                HttpResponseMessage httpResponse = await _httpClient.GetAsync($"{_httpClient.BaseAddress}/NhanVien/{IdNhanVien}/nhanviens");

                // Kiểm tra nếu API trả về thành công
                if (httpResponse.IsSuccessStatusCode)
                {
                    // Đọc dữ liệu từ phản hồi API
                    string data = await httpResponse.Content.ReadAsStringAsync();

                    // Deserialize chuỗi JSON thành đối tượng NhanVienViewModel
                    nhanVienViewModel = JsonConvert.DeserializeObject<NhanVienViewModel>(data);
                }
                else
                {
                    // Nếu API trả về lỗi, gán thông báo lỗi vào ViewBag
                    ViewBag.ErrorMessage = "Lỗi từ API: " + httpResponse.StatusCode;
                }
            }
            catch (Exception ex)
            {
                // Nếu có ngoại lệ khi gọi API, gán thông báo lỗi vào ViewBag
                ViewBag.ErrorMessage = "Đã có lỗi xảy ra: " + ex.Message;
            }


            ViewBag.IdNhomPhatTrien = IdNhomPhatTrien;
            // Truyền NhanVienViewModel vào View
            return View(nhanVienViewModel);
        }

        [HttpPost]
        public async Task<IActionResult> EditNhomLeader(NhanVienViewModel model)
        {

            if (!ModelState.IsValid)
            {
                TempData["ErrorMessage"] = "Model data is invalid";
                return View(model);
            }

            // Chuyển đổi model thành JSON
            var json = JsonConvert.SerializeObject(model);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            // Gọi API để cập nhật tài khoản với ID của tài khoản
            HttpResponseMessage response = await _httpClient.PutAsync($"/api/NhanVien/nhanviens/{model.IdNhanVien}", content);

            if (response.IsSuccessStatusCode)
            {
                return RedirectToAction("Index", "Team");
            }

            TempData["ErrorMessage"] = "Unable to update TaiKhoan.";
            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> XoaKhoiNhom(int IdNhanVien, int idTaiKhoan)
        {
            // Tạo một đối tượng ViewModel rỗng
            NhanVienViewModel nhanVienViewModel = new NhanVienViewModel();

            try
            {
                // Gửi yêu cầu GET tới API để lấy thông tin nhân viên
                HttpResponseMessage httpResponse = await _httpClient.GetAsync($"{_httpClient.BaseAddress}/NhanVien/{IdNhanVien}/nhanviens");

                // Kiểm tra nếu API trả về thành công
                if (httpResponse.IsSuccessStatusCode)
                {
                    // Đọc dữ liệu từ phản hồi API
                    string data = await httpResponse.Content.ReadAsStringAsync();

                    // Deserialize chuỗi JSON thành đối tượng NhanVienViewModel
                    nhanVienViewModel = JsonConvert.DeserializeObject<NhanVienViewModel>(data);

                    // Đảm bảo trường IdNhomPhatTrien rỗng
                    nhanVienViewModel.IdNhomPhatTrien = null;  // Gán null hoặc "" nếu là string
                }
                else
                {
                    // Nếu API trả về lỗi, gán thông báo lỗi vào ViewBag
                    ViewBag.ErrorMessage = "Lỗi từ API: " + httpResponse.StatusCode;
                }
            }
            catch (Exception ex)
            {
                // Nếu có ngoại lệ khi gọi API, gán thông báo lỗi vào ViewBag
                ViewBag.ErrorMessage = "Đã có lỗi xảy ra: " + ex.Message;
            }

            // Gán giá trị idTaiKhoan vào ViewBag để truyền sang View
            ViewBag.IdTaiKhoan = idTaiKhoan;

            // Truyền NhanVienViewModel vào View
            return View(nhanVienViewModel);
        }



        //update TK
        [HttpPost]
        public async Task<IActionResult> XoaKhoiNhom(NhanVienViewModel model)
        {
            if (!ModelState.IsValid)
            {
                TempData["ErrorMessage"] = "Model data is invalid";
                return View(model);
            }

            // Chuyển đổi model thành JSON
            var json = JsonConvert.SerializeObject(model);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
          
            // Gọi API để cập nhật tài khoản với ID của tài khoản
            HttpResponseMessage response = await _httpClient.PutAsync($"/api/NhanVien/nhanviens/{model.IdNhanVien}", content);

            if (response.IsSuccessStatusCode)
            {
                return RedirectToAction("Index", "Team");
            }

            TempData["ErrorMessage"] = "Unable to update TaiKhoan.";
         
            return View(model);
        }


    }
}
