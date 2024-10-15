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
            public async Task<IActionResult> Index()
            {
                List<DuAnViewModel> duAnViewModels = new List<DuAnViewModel>();
                try
                {
                    HttpResponseMessage httpResponse = await _httpClient.GetAsync(_httpClient.BaseAddress + "/DuAn");

                    if (httpResponse.IsSuccessStatusCode)
                    {
                        string data = await httpResponse.Content.ReadAsStringAsync();
                        duAnViewModels = JsonConvert.DeserializeObject<List<DuAnViewModel>>(data);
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
                DuAnUpdateRequest giaidoan = new DuAnUpdateRequest();

                try
                {
                    // Gọi API lấy dữ liệu giai đoạn
                    HttpResponseMessage httpResponse = await _httpClient.GetAsync($"{_httpClient.BaseAddress}/DuAn/duans/{IdDuAn}");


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
                            giaidoan = JsonConvert.DeserializeObject<DuAnUpdateRequest>(data);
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
        public async Task<IActionResult> Edit(DuAnUpdateRequest model)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    var idDuAn = model.IdDuAn;

                    var jsonContent = JsonConvert.SerializeObject(model);
                    var content = new StringContent(jsonContent, Encoding.UTF8, "application/json");

                    HttpResponseMessage httpResponse = await _httpClient.PutAsync(
                        _httpClient.BaseAddress + $"/DuAn/{idDuAn}/duans", content);

                    if (httpResponse.IsSuccessStatusCode)
                    {
                        TempData["successMessage"] = "Giai đoạn đã được cập nhật thành công.";
                        return RedirectToAction("Index", "DuAn");
                    }
                    else
                    {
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

    }
}
