using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using QLDuASolution.ViewModels.Catalog.DuAns;
using QLDuASolution.ViewModels.Catalog.GiaDoans;
using QLDuASolution.ViewModels.Catalog.TaiKhoan;
using System.Text;

namespace QLDuAnSolution.Admin.Controllers
{

    public class DuAnController : Controller
    {
        private readonly Uri baseAddress = new Uri("https://localhost:7186/api");
        private readonly HttpClient _httpClient;
        public DuAnController()
        {
            _httpClient = new HttpClient
            {
                BaseAddress = baseAddress
            };
        }

        [HttpGet]
        public async Task<IActionResult> Index(string searchString)
        {
            List<DuAnViewModel> duAnViewModels = new List<DuAnViewModel>();
            try
            {
                HttpResponseMessage httpResponse = await _httpClient.GetAsync(_httpClient.BaseAddress + "/DuAn");

                if (httpResponse.IsSuccessStatusCode)
                {
                    string data = await httpResponse.Content.ReadAsStringAsync();
                    duAnViewModels = JsonConvert.DeserializeObject<List<DuAnViewModel>>(data);

                    // Gọi API lấy tiến độ cho từng dự án
                    foreach (var duAn in duAnViewModels)
                    {
                        HttpResponseMessage progressResponse = await _httpClient.GetAsync($"{_httpClient.BaseAddress}/DuAn/{duAn.IdDuAn}/progress");

                        if (progressResponse.IsSuccessStatusCode)
                        {
                            string progressData = await progressResponse.Content.ReadAsStringAsync();
                            duAn.Progress = JsonConvert.DeserializeObject<double>(progressData); // Cập nhật tiến độ vào dự án
                        }
                        else
                        {
                            duAn.Progress = 0; // Nếu không lấy được, có thể gán tiến độ là 0 hoặc giữ giá trị cũ
                        }
                    }

                    // Nếu có giá trị tìm kiếm, lọc danh sách
                    if (!string.IsNullOrEmpty(searchString))
                    {
                        duAnViewModels = duAnViewModels
                            .Where(d => d.TenDuAn.Contains(searchString, StringComparison.OrdinalIgnoreCase))
                            .ToList();
                    }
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

            // Lưu giá trị tìm kiếm trong ViewData để giữ lại giá trị trong ô tìm kiếm
            ViewData["CurrentFilter"] = searchString;

            // Truyền dữ liệu vào View
            return View(duAnViewModels);
        }


        [HttpGet]
        public IActionResult Create(int id)
        {
            ViewBag.IdDuAn = id;
            return View();
        }



        [HttpPost]
        public IActionResult Create(DuAnCreateRequest model)
        {
            try
            {
                if (ModelState.IsValid)
                {

                    var jsonContent = JsonConvert.SerializeObject(model);
                    var content = new StringContent(jsonContent, Encoding.UTF8, "application/json");

                    HttpResponseMessage httpResponse = _httpClient.PostAsync(_httpClient.BaseAddress + $"/DuAn", content).Result;

                    if (httpResponse.IsSuccessStatusCode)
                    {
                        TempData["successMessage"] = "Dự án  đã được tạo thành công.";
                        return RedirectToAction("Index", "DuAn");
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
        public async Task<IActionResult> Edit(int IdDuAn)
        {
            DuAnUpdateRequest duan = null;

            // Gọi API để lấy thông tin tài khoản theo ID
            HttpResponseMessage response = await _httpClient.GetAsync($"/api/DuAn/duans/{IdDuAn}");
            if (response.IsSuccessStatusCode)
            {
                string data = await response.Content.ReadAsStringAsync();
                duan = JsonConvert.DeserializeObject<DuAnUpdateRequest>(data);
            }

            if (duan == null)
            {
                TempData["ErrorMessage"] = "TaiKhoan not found.";
                return RedirectToAction("Index"); // Chuyển hướng về trang danh sách nếu không tìm thấy tài khoản
            }

            return View(duan); // Trả về view với thông tin tài khoản để chỉnh sửa
        }


        [HttpPost]
        public async Task<IActionResult> Edit(DuAnUpdateRequest model)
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
            HttpResponseMessage response = await _httpClient.PutAsync($"/api/DuAn/{model.IdDuAn}/duans", content);


            if (response.IsSuccessStatusCode)
            {
                return RedirectToAction("Index");
            }

            TempData["ErrorMessage"] = "Unable to update TaiKhoan.";
            return View(model);
        }



        [HttpGet]
        public async Task<IActionResult> Delete(int IdDuAn)
        {
            try
            {
                // Gọi API để lấy thông tin giai đoạn cần xóa
                HttpResponseMessage httpResponse = await _httpClient.GetAsync($"{_httpClient.BaseAddress}/DuAn/duans/{IdDuAn}");

                if (httpResponse.IsSuccessStatusCode)
                {
                    string data = await httpResponse.Content.ReadAsStringAsync();
                    var giaiDoan = JsonConvert.DeserializeObject<DuAnUpdateRequest>(data);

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
                HttpResponseMessage httpResponse = await _httpClient.DeleteAsync($"{_httpClient.BaseAddress}/DuAn/duans/{id}");

                if (httpResponse.IsSuccessStatusCode)
                {
                    TempData["successMessage"] = "Giai đoạn đã được xóa thành công.";
                    return RedirectToAction("Index", "DuAn");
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

            return RedirectToAction("Index", "DuAn"); // Redirect even if there's an error to keep the flow.
        }


        [HttpGet]
        public async Task<IActionResult> Search(string searchQuery)
        {
            List<DuAnViewModel> duAnViewModels = new List<DuAnViewModel>();
            try
            {
                // Gửi yêu cầu GET tới API kèm theo query tìm kiếm
                HttpResponseMessage httpResponse = await _httpClient.GetAsync($"{_httpClient.BaseAddress}/DuAn/Search?query={searchQuery}");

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
            return View("Index", duAnViewModels); // Sử dụng lại view Index để hiển thị kết quả
        }


    }
}
