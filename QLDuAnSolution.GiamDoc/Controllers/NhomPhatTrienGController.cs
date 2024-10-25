using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using QLDuASolution.ViewModels.Catalog.NhanVien;
using QLDuASolution.ViewModels.Catalog.NhomPhatTrien;
using System.Text;

namespace QLDuAnSolution.GiamDoc.Controllers
{
    public class NhomPhatTrienGController : Controller
    {
        private readonly Uri baseAddress = new Uri("https://localhost:7186/api");
        private readonly HttpClient _httpClient;
        public NhomPhatTrienGController()
        {
            _httpClient = new HttpClient
            {
                BaseAddress = baseAddress
            };
        }

        [HttpGet]
        public async Task<IActionResult> Index(int IdDuAn,int IdNhomPhatTrien)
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
            ViewBag.IdNhomPhatTrien=IdNhomPhatTrien;
            return View(nhomPhatTrienViewModels);
        }
        [HttpGet]
        public IActionResult Create(int id)
        {
            ViewBag.IdDuAn = id;
            ViewBag.IdNhomPhatTrien = id;
            return View();
        }

        [HttpPost]
        public IActionResult Create(NhomPhatTrienCreateRequest model)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    var id = model.IdDuAn; // Ensure model contains the correct IdDuAn
                    var jsonContent = JsonConvert.SerializeObject(model);
                    var content = new StringContent(jsonContent, Encoding.UTF8, "application/json");

                    HttpResponseMessage httpResponse = _httpClient.PostAsync(_httpClient.BaseAddress + $"/NhomPhatTrien/{id}/nhoms", content).Result;

                    if (httpResponse.IsSuccessStatusCode)
                    {
                        TempData["successMessage"] = "Giai đoạn đã được tạo thành công.";
                        return RedirectToAction("Index", "DuAnG");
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
        public async Task<IActionResult> Edit(int IdDuAn, int IdNhom)
        {
            NhomPhatTrienViewModel nhom = new NhomPhatTrienViewModel();
            ViewBag.IdNhomPhatTrien = IdNhom;
            try
            {
                // Gọi API lấy dữ liệu nhóm phát triển bằng IdDuAn và IdNhom
                HttpResponseMessage httpResponse = await _httpClient.GetAsync($"{_httpClient.BaseAddress}/NhomPhatTrien/{IdDuAn}/nhoms/{IdNhom}");

                if (httpResponse.IsSuccessStatusCode)
                {
                    string data = await httpResponse.Content.ReadAsStringAsync();

                    // Kiểm tra xem dữ liệu có rỗng không
                    if (string.IsNullOrEmpty(data))
                    {
                        ViewBag.ErrorMessage = "Không tìm thấy nhóm phát triển cho dự án này.";
                    }
                    else
                    {
                        nhom = JsonConvert.DeserializeObject<NhomPhatTrienViewModel>(data);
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

            return View(nhom);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(NhomPhatTrienUpdateRequest model)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    // Sử dụng cả IdDuAn và IdGiaiDoan trong POST request
                    var idDuAn = model.IdDuAn; // Id dự án
                    var idNhom = model.IdNhomPhatTrien; // Id giai đoạn

                    // Chuyển model thành JSON
                    var jsonContent = JsonConvert.SerializeObject(model);
                    var content = new StringContent(jsonContent, Encoding.UTF8, "application/json");

                    // Gửi request PUT, sử dụng cả IdDuAn và IdGiaiDoan trong URL
                    HttpResponseMessage httpResponse = await _httpClient.PutAsync(
                        _httpClient.BaseAddress + $"/NhomPhatTrien/{idDuAn}/nhoms/{idNhom}", content);

                    // Kiểm tra phản hồi từ API
                    if (httpResponse.IsSuccessStatusCode)
                    {
                        TempData["successMessage"] = "Giai đoạn đã được cập nhật thành công.";
                        return RedirectToAction("Index", "DuAnG");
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
        public async Task<IActionResult> Delete(int IdNhomPhatTrien)
        {
            try
            {
                // Gọi API để lấy thông tin giai đoạn cần xóa
                HttpResponseMessage httpResponse = await _httpClient.GetAsync($"{_httpClient.BaseAddress}/NhomPhatTrien/nhoms/{IdNhomPhatTrien}");

                if (httpResponse.IsSuccessStatusCode)
                {
                    string data = await httpResponse.Content.ReadAsStringAsync();
                    var NHOM = JsonConvert.DeserializeObject<NhomPhatTrienViewModel>(data);

                    if (NHOM == null)
                    {
                        ViewBag.ErrorMessage = "Không tìm thấy giai đoạn để xóa.";
                        return View();
                    }

                    return View(NHOM); // Trả về view để người dùng xác nhận xóa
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
                HttpResponseMessage httpResponse = await _httpClient.DeleteAsync($"{_httpClient.BaseAddress}/NhomPhatTrien/nhoms/{id}");

                if (httpResponse.IsSuccessStatusCode)
                {
                    TempData["successMessage"] = "Giai đoạn đã được xóa thành công.";
                    return RedirectToAction("Index", "DuAnG");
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

            return RedirectToAction("Index", "DuAnG"); // Redirect even if there's an error to keep the flow.
        }


        [HttpGet]
        public async Task<IActionResult> IndexNhanVienChuaCoNhom(int IdNhomPhatTrien)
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
        public async Task<IActionResult> EditNhom(int IdNhanVien, int IdNhomPhatTrien)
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
        public async Task<IActionResult> EditNhom(NhanVienViewModel model)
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
                return RedirectToAction("Index", "NhomPhatTrienG");
            }

            TempData["ErrorMessage"] = "Unable to update TaiKhoan.";
            return View(model);
        }
    }
}
