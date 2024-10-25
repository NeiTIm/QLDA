using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using QLDuAnSolution.Data.EF;
using QLDuAnSolution.Data.Entities;
using QLDuASolution.ViewModels.Catalog.CongViecs;
using QLDuASolution.ViewModels.Catalog.GiaDoans;
using QLDuASolution.ViewModels.Catalog.NhanVien;
using System.Text;

namespace QLDuAnSolution.WebApp.Controllers
{
    public class TaskController : Controller
    {
        private readonly QLDuAnDBContext _context;
        private readonly Uri baseAddress = new Uri("https://localhost:7186/api");
        private readonly HttpClient _httpClient;
        public TaskController(QLDuAnDBContext context)
        {
            _context = context;
            _httpClient = new HttpClient
            {
                BaseAddress = baseAddress
            };
        }

        [HttpGet]
        public async Task<IActionResult> Index(int IdGiaiDoan, int IdLeader, int IdCongViec)
        {
            List<CongViecViewModel> congViecViewModels = new List<CongViecViewModel>();

            try
            {
                // Kiểm tra xem IdDuAn có đúng hay không
                Console.WriteLine($"Dự án ID: {IdGiaiDoan}");

                // Gọi API hoặc truy vấn DB để lấy giai đoạn của dự án theo IdDuAn
                HttpResponseMessage httpResponse = await _httpClient.GetAsync($"{_httpClient.BaseAddress}/CongViecs/{IdGiaiDoan}/congviec");

                if (httpResponse.IsSuccessStatusCode)
                {
                    string data = await httpResponse.Content.ReadAsStringAsync();
                    congViecViewModels = JsonConvert.DeserializeObject<List<CongViecViewModel>>(data);

                    // Kiểm tra xem dữ liệu đã được lấy đúng chưa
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
            ViewBag.IdLeader = IdLeader;
            ViewBag.IdCongViec = IdCongViec;
            return View(congViecViewModels);
        }

        [HttpGet]
        public IActionResult Create(int id)
        {
            ViewBag.IdGiaiDoan = id;
            return View();
        }

        [HttpPost]
        public IActionResult Create(CongViecCreateRequest model)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    var id = model.IdGiaiDoan; // Ensure model contains the correct IdDuAn
                    var jsonContent = JsonConvert.SerializeObject(model);
                    var content = new StringContent(jsonContent, Encoding.UTF8, "application/json");

                    HttpResponseMessage httpResponse = _httpClient.PostAsync(_httpClient.BaseAddress + $"/CongViecs/{id}/congviecs", content).Result;

                    if (httpResponse.IsSuccessStatusCode)
                    {
                        TempData["successMessage"] = "Giai đoạn đã được tạo thành công.";
                        return RedirectToAction("Index", "Task", new { IdGiaiDoan = id });

                    }
                    else
                    {
                        TempData["errorMessage"] = "Lỗi từ API: " + httpResponse.StatusCode;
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

            return View(model); // Trả lại view với model nếu có lỗi
        }


        [HttpGet]
        public async Task<IActionResult> Edit(int IdGiaiDoan, int IdCongViec)
        {
            CongViecUpdateRequest giaidoan = new CongViecUpdateRequest();

            try
            {
                // Gọi API lấy dữ liệu giai đoạn
                HttpResponseMessage httpResponse = await _httpClient.GetAsync($"{_httpClient.BaseAddress}/CongViecs/{IdGiaiDoan}/congviecs/{IdCongViec}");

                if (httpResponse.IsSuccessStatusCode)
                {
                    string data = await httpResponse.Content.ReadAsStringAsync();

                    // Kiểm tra xem dữ liệu có rỗng không
                    if (string.IsNullOrEmpty(data))
                    {
                        ViewBag.ErrorMessage = "Không có giai đoạn cho dự án này.";
                    }
                    else
                    {
                        giaidoan = JsonConvert.DeserializeObject<CongViecUpdateRequest>(data);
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

            return View(giaidoan);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(CongViecUpdateRequest model)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    // Sử dụng cả IdDuAn và IdGiaiDoan trong POST request
                    var idGiaiDoan = model.IdGiaiDoan; // Id dự án
                    var idCongViec = model.IdCongViec; // Id giai đoạn

                    // Chuyển model thành JSON
                    var jsonContent = JsonConvert.SerializeObject(model);
                    var content = new StringContent(jsonContent, Encoding.UTF8, "application/json");

                    // Gửi request PUT, sử dụng cả IdDuAn và IdGiaiDoan trong URL
                    HttpResponseMessage httpResponse = await _httpClient.PutAsync(
                        _httpClient.BaseAddress + $"/CongViecs/{idGiaiDoan}/congviecs/{idCongViec}", content);

                    // Kiểm tra phản hồi từ API
                    if (httpResponse.IsSuccessStatusCode)
                    {
                        TempData["successMessage"] = "Giai đoạn đã được cập nhật thành công.";
                        return RedirectToAction("Index", "Task", new { IdGiaiDoan = idGiaiDoan });
                    }
                    else
                    {
                        // Log thêm thông tin phản hồi lỗi để dễ debug
                        string errorResponse = await httpResponse.Content.ReadAsStringAsync();
                        TempData["errorMessage"] = "Lỗi từ API: " + httpResponse.StatusCode + " - " + errorResponse;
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

            return View(model);
        }


        [HttpGet]
        public async Task<IActionResult> Delete(int IdCongViec)
        {
            try
            {
                // Gọi API để lấy thông tin giai đoạn cần xóa
                HttpResponseMessage httpResponse = await _httpClient.GetAsync($"{_httpClient.BaseAddress}/CongViecs/{IdCongViec}/congviecs");

                if (httpResponse.IsSuccessStatusCode)
                {
                    string data = await httpResponse.Content.ReadAsStringAsync();
                    var giaiDoan = JsonConvert.DeserializeObject<CongViecViewModel>(data);

                    if (giaiDoan == null)
                    {
                        ViewBag.ErrorMessage = "Không tìm thấy giai đoạn để xóa.";
                        return View();
                    }

                    return View(giaiDoan); // Trả về view để người dùng xác nhận xóa
                }
                else
                {
                    ViewBag.ErrorMessage = $"Lỗi từ API: {httpResponse.StatusCode} - {httpResponse.ReasonPhrase}";
                    return View();
                }
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = $"Đã xảy ra lỗi: {ex.Message}";
                return View();
            }
        }

        [HttpPost, ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            try
            {
                HttpResponseMessage httpResponse = await _httpClient.DeleteAsync($"{_httpClient.BaseAddress}/CongViecs/{id}/congviecs");

                if (httpResponse.IsSuccessStatusCode)
                {
                    TempData["successMessage"] = "Giai đoạn đã được xóa thành công.";
                    return RedirectToAction("Index", "Task");
                }
                else
                {
                    string errorResponse = await httpResponse.Content.ReadAsStringAsync();
                    TempData["errorMessage"] = $"Lỗi từ API: {httpResponse.StatusCode} - {errorResponse}";
                }
            }
            catch (Exception ex)
            {
                TempData["errorMessage"] = "Đã xảy ra lỗi: " + ex.Message;
            }

            return RedirectToAction("Index", "Task", new { IdGiaiDoan = id }); // Redirect even if there's an error to keep the flow.
        }


        [HttpGet]
        public async Task<IActionResult> GetIdNVChungNhomChuaCoCongViec(int IdLeader, int IdCongViec)
        {
            var idTaiKhoan = HttpContext.Session.GetInt32("IdTaiKhoan");

            // Kiểm tra nếu idTaiKhoan không có thì xử lý
            if (idTaiKhoan == null)
            {
                ViewBag.ErrorMessage = "IdTaiKhoan không hợp lệ.";
                return View(new List<NhanVienViewModel>());
            }

            var nhanVien = await _context.NhanViens.FirstOrDefaultAsync(nv => nv.IdTaiKhoan == idTaiKhoan);

            if (nhanVien != null)
            {
                ViewBag.IdLeader = nhanVien.IdNhanVien; // Lưu IdLeader vào ViewBag
            }

            ViewBag.IdCongViec = IdCongViec;
            List<NhanVienViewModel> nhanVienViewModels = new List<NhanVienViewModel>();

            try
            {
                // Truyền IdLeader từ ViewBag vào API
                int idLeaderFromViewBag = (int)ViewBag.IdLeader; // Ép kiểu từ ViewBag

                HttpResponseMessage httpResponse = await _httpClient.GetAsync($"{_httpClient.BaseAddress}/NhanVien/{IdCongViec}/congviec/{idLeaderFromViewBag}/nhanvien");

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
        public async Task<IActionResult> IndexCongViec(int IdGiaiDoan, int IdNhanVien, int IdCongViec)
        {
            var idTaiKhoan = HttpContext.Session.GetInt32("IdTaiKhoan");
            var nhanVien = await _context.NhanViens.FirstOrDefaultAsync(nv => nv.IdTaiKhoan == idTaiKhoan);
            var idNhanVien = nhanVien.IdNhanVien;
            List<CongViecViewModel> congViecViewModels = new List<CongViecViewModel>();

            try
            {
                // Kiểm tra xem IdDuAn có đúng hay không
                Console.WriteLine($"Dự án ID: {IdGiaiDoan}");
                ViewBag.IdNhanVien = idNhanVien;
                ViewBag.IdCongViec = IdCongViec;

                // Gọi API hoặc truy vấn DB để lấy giai đoạn của dự án theo IdDuAn
                HttpResponseMessage httpResponse = await _httpClient.GetAsync($"{_httpClient.BaseAddress}/NhanVien/{idNhanVien}/giaidoan/{IdGiaiDoan}/congviec");

                if (httpResponse.IsSuccessStatusCode)
                {
                    string data = await httpResponse.Content.ReadAsStringAsync();
                    congViecViewModels = JsonConvert.DeserializeObject<List<CongViecViewModel>>(data);

                    // Kiểm tra xem dữ liệu đã được lấy đúng chưa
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
        [HttpGet]
        public async Task<IActionResult> TaskLeader(int IdGiaiDoan, int IdNhanVien, int IdCongViec)
        {
            var idTaiKhoan = HttpContext.Session.GetInt32("IdTaiKhoan");
            var nhanVien = await _context.NhanViens.FirstOrDefaultAsync(nv => nv.IdTaiKhoan == idTaiKhoan);
            var idNhanVien = nhanVien.IdNhanVien;
            List<CongViecViewModel> congViecViewModels = new List<CongViecViewModel>();

            try
            {
                // Kiểm tra xem IdDuAn có đúng hay không
                Console.WriteLine($"Dự án ID: {IdGiaiDoan}");
                ViewBag.IdNhanVien = idNhanVien;
                ViewBag.IdCongViec = IdCongViec;

                // Gọi API hoặc truy vấn DB để lấy giai đoạn của dự án theo IdDuAn
                HttpResponseMessage httpResponse = await _httpClient.GetAsync($"{_httpClient.BaseAddress}/NhanVien/{idNhanVien}/giaidoan/{IdGiaiDoan}/congviec");

                if (httpResponse.IsSuccessStatusCode)
                {
                    string data = await httpResponse.Content.ReadAsStringAsync();
                    congViecViewModels = JsonConvert.DeserializeObject<List<CongViecViewModel>>(data);

                    // Kiểm tra xem dữ liệu đã được lấy đúng chưa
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



        [HttpGet]
        public async Task<IActionResult> EditTrangThaiCongViec(int IdGiaiDoan, int IdNhanVien, int IdCongViec)
        {
            var idTaiKhoan = HttpContext.Session.GetInt32("IdTaiKhoan");
            var nhanVien = await _context.NhanViens.FirstOrDefaultAsync(nv => nv.IdTaiKhoan == idTaiKhoan);
            var idNhanVien = nhanVien.IdNhanVien;
            CongViecUpdateRequest giaidoan = new CongViecUpdateRequest();
            ViewBag.IdGiaiDoan = IdGiaiDoan;
            ViewBag.IdCongViec = IdCongViec;
            try
            {

                // Gọi API lấy dữ liệu giai đoạn
                HttpResponseMessage httpResponse = await _httpClient.GetAsync($"{_httpClient.BaseAddress}/CongViecs/{IdGiaiDoan}/congviecs/{IdCongViec}");

                if (httpResponse.IsSuccessStatusCode)
                {
                    string data = await httpResponse.Content.ReadAsStringAsync();

                    // Kiểm tra xem dữ liệu có rỗng không
                    if (string.IsNullOrEmpty(data))
                    {
                        ViewBag.ErrorMessage = "Không có giai đoạn cho dự án này.";
                    }
                    else
                    {
                        giaidoan = JsonConvert.DeserializeObject<CongViecUpdateRequest>(data);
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
            giaidoan.IdGiaiDoan = IdGiaiDoan;
            giaidoan.IdCongViec = IdCongViec;

            return View(giaidoan);
        }

        [HttpPost]
        public async Task<IActionResult> EditTrangThaiCongViec(CongViecUpdateRequest model)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    var idGiaiDoan = model.IdGiaiDoan; // Lấy IdGiaiDoan từ model
                    var idCongViec = model.IdCongViec; // Lấy IdCongViec từ model

                    // Chuyển model thành JSON
                    var jsonContent = JsonConvert.SerializeObject(model);
                    var content = new StringContent(jsonContent, Encoding.UTF8, "application/json");

                    // Gửi request PUT, sử dụng cả IdDuAn và IdGiaiDoan trong URL
                    HttpResponseMessage httpResponse = await _httpClient.PutAsync(
                        _httpClient.BaseAddress + $"/CongViecs/{idGiaiDoan}/congviecs/{idCongViec}", content);

                    // Kiểm tra phản hồi từ API
                    if (httpResponse.IsSuccessStatusCode)
                    {
                        TempData["successMessage"] = "Giai đoạn đã được cập nhật thành công.";
                        return RedirectToAction("Index", "Project", new { IdGiaiDoan = idGiaiDoan, IdCongViec = idCongViec });
                    }
                    else
                    {
                        // Log thêm thông tin phản hồi lỗi để dễ debug
                        string errorResponse = await httpResponse.Content.ReadAsStringAsync();
                        TempData["errorMessage"] = "Lỗi từ API: " + httpResponse.StatusCode + " - " + errorResponse;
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
          

          

            return View(model);
        }


    }
}
