using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using QLDuAnSolution.Data.EF;
using QLDuAnSolution.Data.Entities;
using QLDuASolution.ViewModels.Catalog.ChiPhis;
using QLDuASolution.ViewModels.Catalog.GiaDoans;
using QLDuASolution.ViewModels.Catalog.NhomPhatTrien;
using System.Reflection;
using System.Text;


namespace QLDuAnSolution.GiamDoc.Controllers
{
   
    public class ChiPhiGController : Controller
    {
        private readonly QLDuAnDBContext _context;
        private readonly Uri baseAddress = new Uri("https://localhost:7186/api");
        private readonly HttpClient _httpClient;
        public ChiPhiGController(QLDuAnDBContext context)
        {
            _context = context;
            _httpClient = new HttpClient
            {
                BaseAddress = baseAddress
            };
        }


        [HttpGet]
        public async Task<IActionResult> ThayDoiChiPhi()
        {
            List<ThayDoiChiPhiViewModel> thayDoiChiPhiViewModels = new List<ThayDoiChiPhiViewModel>();

            try
            {
                // Lấy dữ liệu từ cơ sở dữ liệu, bao gồm thông tin dự án
                var chiPhiList = await _context.ChiPhis
                    .Include(c => c.DuAn) // Bao gồm thông tin từ bảng DuAn
                    .Select(c => new ThayDoiChiPhiViewModel
                    {
                        MaDuAn = c.MaDuAn,
                        TenDuAn = c.DuAn.TenDuAn, // Lấy tên dự án
                        NgayGioCapNhat = c.NgayGioCapNhat, // Ngày giờ cập nhật
                        SoTienThayDoi = c.SoTienDuAn // Số tiền thay đổi
                    })
                    .OrderBy(c => c.NgayGioCapNhat) // Sắp xếp theo ngày giờ
                    .ToListAsync();

                // Gán kết quả cho view model
                if (chiPhiList == null || !chiPhiList.Any())
                {
                    ViewBag.ErrorMessage = "Không có thay đổi chi phí cho dự án này.";
                }
                else
                {
                    thayDoiChiPhiViewModels = chiPhiList;
                }
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = $"Đã có lỗi xảy ra: {ex.Message}";
            }

            return View(thayDoiChiPhiViewModels);
        }




        [HttpGet]
        public async Task<IActionResult> TongChiPhi()
        {
            // Lấy danh sách tất cả các dự án
            var duAns = await _context.DuAns.ToListAsync();

            // Tạo dictionary để lưu chi phí theo từng dự án
            var chiPhiTheoDuAn = new Dictionary<int, double>();

            // Duyệt qua từng dự án và lấy tổng chi phí
            foreach (var duAn in duAns)
            {

                // Gọi API hoặc truy vấn DB để lấy tổng chi phí của từng dự án
                HttpResponseMessage httpResponse = await _httpClient.GetAsync($"{_httpClient.BaseAddress}/ChiPhi/{duAn.IdDuAn}/tongchiphi");

                if (httpResponse.IsSuccessStatusCode)
                {
                    string data = await httpResponse.Content.ReadAsStringAsync();
                    var chiPhi = JsonConvert.DeserializeObject<double>(data);

                    // Lưu chi phí theo IdDuAn vào dictionary
                    chiPhiTheoDuAn[duAn.IdDuAn] = chiPhi;
                }
                else
                {
                    chiPhiTheoDuAn[duAn.IdDuAn] = 0; // Nếu không có chi phí, đặt giá trị mặc định là 0
                }
            }

            // Truyền danh sách dự án và chi phí vào ViewBag
            ViewBag.ChiPhiTheoDuAn = chiPhiTheoDuAn;
            ViewBag.DuAns = duAns;

            return View();
        }

        [HttpGet]
        public async Task<IActionResult> Index(int IdDuAn)
        {
            List<ChiPhiViewModel> chiPhiViewModels = new List<ChiPhiViewModel>();

            try
            {
                // Kiểm tra xem IdDuAn có đúng hay không
                Console.WriteLine($"Dự án ID: {IdDuAn}");

                // Gọi API hoặc truy vấn DB để lấy chi phí của dự án theo IdDuAn
                HttpResponseMessage httpResponse = await _httpClient.GetAsync($"{_httpClient.BaseAddress}/ChiPhi/{IdDuAn}/chiphi");

                if (httpResponse.IsSuccessStatusCode)
                {
                    string data = await httpResponse.Content.ReadAsStringAsync();
                    chiPhiViewModels = JsonConvert.DeserializeObject<List<ChiPhiViewModel>>(data);

                    // Kiểm tra xem dữ liệu đã được lấy đúng chưa
                    if (chiPhiViewModels == null || !chiPhiViewModels.Any())
                    {
                        ViewBag.ErrorMessage = "Không có chi phí cho dự án này.";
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

            return View(chiPhiViewModels);
        }


        [HttpGet]
        public IActionResult Create(int id)
        {
            ViewBag.IdDuAn = id;
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(ChiPhiCreateRequest model)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    var id = model.IdDuAn; // Ensure the model contains the correct IdDuAn
                    var jsonContent = JsonConvert.SerializeObject(model);
                    var content = new StringContent(jsonContent, Encoding.UTF8, "application/json");

                    // API call to create ChiPhi using the POST /api/ChiPhi/{IdDuAn}/chiphi
                    HttpResponseMessage response = _httpClient.PostAsync(_httpClient.BaseAddress + $"/ChiPhi/{id}/chiphis", content).Result;

                    if (response.IsSuccessStatusCode)
                    {
                        TempData["successMessage"] = "Chi phí đã được tạo thành công.";
                        return RedirectToAction("Index", "DuAnG");
                    }
                    else
                    {
                        TempData["errorMessage"] = "Lỗi từ API: " + response.StatusCode;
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

            return View(model); // Return the view with the model if there's an error
        }



        [HttpGet]
        public async Task<IActionResult> Edit(int IdDuAn, int IdChiPhi)
        {
            ChiPhiUpdateRequest chiphi = new ChiPhiUpdateRequest();

            try
            {
                // Gọi API lấy dữ liệu chi phí
                HttpResponseMessage httpResponse = await _httpClient.GetAsync($"{_httpClient.BaseAddress}/ChiPhi/{IdDuAn}/chiphis/{IdChiPhi}");

                if (httpResponse.IsSuccessStatusCode)
                {
                    string data = await httpResponse.Content.ReadAsStringAsync();

                    // Kiểm tra xem dữ liệu có rỗng không
                    if (string.IsNullOrEmpty(data))
                    {
                        ViewBag.ErrorMessage = "Không có chi phí cho dự án này.";
                    }
                    else
                    {
                        chiphi = JsonConvert.DeserializeObject<ChiPhiUpdateRequest>(data);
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

            return View(chiphi);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(ChiPhiUpdateRequest model)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    // Sử dụng cả IdDuAn và IdChiPhi trong POST request
                    var idDuAn = model.IdDuAn; // Id dự án
                    var idChiPhi = model.IdChiPhi; // Id chi phí

                    // Chuyển model thành JSON
                    var jsonContent = JsonConvert.SerializeObject(model);
                    var content = new StringContent(jsonContent, Encoding.UTF8, "application/json");

                    // Gửi request PUT, sử dụng cả IdDuAn và IdChiPhi trong URL
                    HttpResponseMessage httpResponse = await _httpClient.PutAsync(
                        _httpClient.BaseAddress + $"/ChiPhi/{idDuAn}/chiphis/{idChiPhi}", content);

                    // Kiểm tra phản hồi từ API
                    if (httpResponse.IsSuccessStatusCode)
                    {
                        TempData["successMessage"] = "Chi phí đã được cập nhật thành công.";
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
        public async Task<IActionResult> Delete(int IdChiPhi, int IdDuAn)
        {
            try
            {
                // Gọi API để lấy thông tin giai đoạn cần xóa
                HttpResponseMessage httpResponse = await _httpClient.GetAsync($"{_httpClient.BaseAddress}/ChiPhi/{IdDuAn}/chiphis/{IdChiPhi}");

                if (httpResponse.IsSuccessStatusCode)
                {
                    string data = await httpResponse.Content.ReadAsStringAsync();
                    var chiphi = JsonConvert.DeserializeObject<ChiPhiViewModel>(data);

                    if (chiphi == null)
                    {
                        ViewBag.ErrorMessage = "Không tìm thấy chi phí để xóa.";
                        return View();
                    }

                    return View(chiphi); // Trả về view để người dùng xác nhận xóa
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
        public async Task<IActionResult> DeleteConfirmed(int IdDuAn, int IdChiPhi)
        {
            try
            {
                HttpResponseMessage httpResponse = await _httpClient.DeleteAsync($"{_httpClient.BaseAddress}/ChiPhi/{IdDuAn}/chiphis/{IdChiPhi}");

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