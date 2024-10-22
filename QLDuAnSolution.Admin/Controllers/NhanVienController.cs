using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using QLDuASolution.ViewModels.Catalog.CongViecs;
using QLDuASolution.ViewModels.Catalog.DuAns;
using QLDuASolution.ViewModels.Catalog.GiaDoans;
using QLDuASolution.ViewModels.Catalog.NhanVien;

using QLDuASolution.ViewModels.Catalog.TaiKhoan;
using System.Text;


namespace QLDuAnSolution.Admin.Controllers
{
    public class NhanVienController : Controller
    {
        private readonly Uri baseAddress = new Uri("https://localhost:7186/api");
        private readonly HttpClient _httpClient;

        public NhanVienController( )
        {
            _httpClient = new HttpClient
            {
                BaseAddress = baseAddress
            };
           
        }
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            List<NhanVienViewModel> nhanVienViewModels = new List<NhanVienViewModel>();
            try
            {
                HttpResponseMessage httpResponse = await _httpClient.GetAsync(_httpClient.BaseAddress + "/NhanVien");

                if (httpResponse.IsSuccessStatusCode)
                {
                    string data = await httpResponse.Content.ReadAsStringAsync();
                    nhanVienViewModels = JsonConvert.DeserializeObject<List<NhanVienViewModel>>(data);
                }
                else
                {
                    // Nếu API trả về lỗi
                    ViewBag.ErrorMessage = "Lỗi từ API: " + httpResponse.StatusCode;
                }
            }
            catch (Exception ex)
            {
                // Nếu có ngoại lệ
                ViewBag.ErrorMessage = "Đã có lỗi xảy ra: " + ex.Message;
            }

            // Truyền dữ liệu vào View
            return View(nhanVienViewModels);
        }


        [HttpGet]
        public async Task<IActionResult> Details(int idNhanVien)
        {
            NhanVienViewModel nhanVienViewModel = null;

            try
            {
                // Gọi API để lấy thông tin chi tiết của nhân viên
                HttpResponseMessage httpResponse = await _httpClient.GetAsync($"{_httpClient.BaseAddress}/NhanVien/{idNhanVien}/nhanviens");

                // Kiểm tra xem yêu cầu API có thành công không
                if (httpResponse.IsSuccessStatusCode)
                {
                    // Đọc dữ liệu từ phản hồi
                    string data = await httpResponse.Content.ReadAsStringAsync();
                    // Chuyển đổi dữ liệu từ JSON sang NhanVienViewModel
                    nhanVienViewModel = JsonConvert.DeserializeObject<NhanVienViewModel>(data);
                }
                else
                {
                    // Nếu API trả về lỗi, lưu thông báo lỗi vào ViewBag
                    ViewBag.ErrorMessage = $"Lỗi từ API: {httpResponse.StatusCode} - {await httpResponse.Content.ReadAsStringAsync()}";
                }
            }
            catch (Exception ex)
            {
                // Nếu có ngoại lệ, lưu thông báo lỗi vào ViewBag
                ViewBag.ErrorMessage = $"Đã có lỗi xảy ra: {ex.Message}";
            }

            // Truyền dữ liệu vào View
            return View(nhanVienViewModel);
        }





        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Create(NhanVienCreateRequest model)
        {
            if (!ModelState.IsValid)
            {
                TempData["ErrorMessage"] = "Model data is invalid";
                return View(model);
            }

       

            // Gọi API để tạo tài khoản
            var json = JsonConvert.SerializeObject(model);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            HttpResponseMessage response = await _httpClient.PostAsync("/api/NhanVien", content);

            if (response.IsSuccessStatusCode)
            {
                TempData["SuccessMessage"] = "TaiKhoan created successfully!";
                return RedirectToAction("Index");
            }

            TempData["ErrorMessage"] = "Unable to create TaiKhoan.";
            return View(model);
        }

        // NhanVienController
        [HttpGet]
        public async Task<IActionResult> IndexAll(int idTaiKhoan)
        {
            List<NhanVienViewModel> nhanVienViewModels = new List<NhanVienViewModel>();
            ViewBag.IdTaiKhoan = idTaiKhoan; // Gán IdTaiKhoan cho ViewBag
            try
            {
                HttpResponseMessage httpResponse = await _httpClient.GetAsync($"{_httpClient.BaseAddress}/NhanVien/{idTaiKhoan}/nhanvien");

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
        public async Task<IActionResult> EditTK(int IdNhanVien, int idTaiKhoan)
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

            // Gán giá trị idTaiKhoan vào ViewBag để truyền sang View
            ViewBag.IdTaiKhoan = idTaiKhoan;

            // Truyền NhanVienViewModel vào View
            return View(nhanVienViewModel);
        }


        //update TK
        [HttpPost]
        public async Task<IActionResult> Edit(NhanVienViewModel model)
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
                return RedirectToAction("Index", "TaiKhoan");
            }

            TempData["ErrorMessage"] = "Unable to update TaiKhoan.";
            return View(model);
        }







        [HttpGet]
        public async Task<IActionResult> Delete(int IdNhanVien)
        {
            try
            {
                // Gọi API để lấy thông tin giai đoạn cần xóa
                HttpResponseMessage httpResponse = await _httpClient.GetAsync($"{_httpClient.BaseAddress}/NhanVien/{IdNhanVien}/nhanviens");

                if (httpResponse.IsSuccessStatusCode)
                {
                    string data = await httpResponse.Content.ReadAsStringAsync();
                    var giaiDoan = JsonConvert.DeserializeObject<NhanVienViewModel>(data);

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
        public async Task<IActionResult> DeleteConfirmed(int IdNhanVien)
        {
            try
            {
                HttpResponseMessage httpResponse = await _httpClient.DeleteAsync($"{_httpClient.BaseAddress}/NhanVien/delete/{IdNhanVien}");

                if (httpResponse.IsSuccessStatusCode)
                {
                    TempData["successMessage"] = "Giai đoạn đã được xóa thành công.";
                    return RedirectToAction("Index", "NhanVien");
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

            return RedirectToAction("Index", "NhanVien"); // Redirect even if there's an error to keep the flow.
        }



    }
}
