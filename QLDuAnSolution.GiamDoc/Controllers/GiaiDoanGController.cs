using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using QLDuASolution.ViewModels.Catalog.GiaDoans;
using QLDuASolution.ViewModels.Catalog.NhomPhatTrien;
using System.Reflection;
using System.Text;

namespace QLDuAnSolution.GiamDoc.Controllers
{
    public class GiaiDoanGController : Controller
    {
        private readonly Uri baseAddress = new Uri("https://localhost:7186/api");
        private readonly HttpClient _httpClient;
        public GiaiDoanGController()
        {
            _httpClient = new HttpClient
            {
                BaseAddress = baseAddress
            };
        }

        [HttpGet]
        public async Task<IActionResult> Index(int IdDuAn)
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

        [HttpGet]
        public IActionResult CreateCongViec(int id)  // Tham số 'id' nhận từ URL
        {
            // Logic để tạo GiaiDoan
            ViewBag.IdGiaiDoan = id;
            return View();
        }

        [HttpGet]
        public IActionResult Create(int id)
        {
            ViewBag.IdDuAn = id;
            return View();
        }
        [HttpPost]
        public IActionResult Create(GiaiDoanCreateRequest model)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    var id = model.IdDuAn; // Ensure model contains the correct IdDuAn
                    var jsonContent = JsonConvert.SerializeObject(model);
                    var content = new StringContent(jsonContent, Encoding.UTF8, "application/json");

                    HttpResponseMessage httpResponse = _httpClient.PostAsync(_httpClient.BaseAddress + $"/GiaiDoan/{id}/giaidoans", content).Result;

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
        public async Task<IActionResult> Edit(int IdDuAn, int IdGiaiDoan)
        {
            GiaiDoanUpdateRequest giaidoan = new GiaiDoanUpdateRequest();

            try
            {
                // Gọi API lấy dữ liệu giai đoạn
                HttpResponseMessage httpResponse = await _httpClient.GetAsync($"{_httpClient.BaseAddress}/GiaiDoan/{IdDuAn}/giaidoans/{IdGiaiDoan}");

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
                        giaidoan = JsonConvert.DeserializeObject<GiaiDoanUpdateRequest>(data);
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
        public async Task<IActionResult> Edit(GiaiDoanUpdateRequest model)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    // Sử dụng cả IdDuAn và IdGiaiDoan trong POST request
                    var idDuAn = model.IdDuAn; // Id dự án
                    var idGiaiDoan = model.IdGiaiDoan; // Id giai đoạn

                    // Chuyển model thành JSON
                    var jsonContent = JsonConvert.SerializeObject(model);
                    var content = new StringContent(jsonContent, Encoding.UTF8, "application/json");

                    // Gửi request PUT, sử dụng cả IdDuAn và IdGiaiDoan trong URL
                    HttpResponseMessage httpResponse = await _httpClient.PutAsync(
                        _httpClient.BaseAddress + $"/GiaiDoan/{idDuAn}/giaidoans/{idGiaiDoan}", content);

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
        public async Task<IActionResult> Delete(int IdGiaiDoan)
        {
            try
            {
                // Gọi API để lấy thông tin giai đoạn cần xóa
                HttpResponseMessage httpResponse = await _httpClient.GetAsync($"{_httpClient.BaseAddress}/GiaiDoan/giaidoan/{IdGiaiDoan}");

                if (httpResponse.IsSuccessStatusCode)
                {
                    string data = await httpResponse.Content.ReadAsStringAsync();
                    var giaiDoan = JsonConvert.DeserializeObject<GiaiDoanViewModel>(data);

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
        HttpResponseMessage httpResponse = await _httpClient.DeleteAsync($"{_httpClient.BaseAddress}/GiaiDoan/giaidoan/{id}");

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




    }
}