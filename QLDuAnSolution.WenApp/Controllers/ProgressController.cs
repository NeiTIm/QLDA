using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Newtonsoft.Json;
using QLDuASolution.ViewModels.Catalog.BaoCao;
using QLDuASolution.ViewModels.Catalog.BaoCaoTienDo;
using QLDuASolution.ViewModels.Catalog.CongViecs;
using System.Globalization;
using System.Net.Http.Headers;


namespace QLDuAnSolution.WebApp.Controllers
{
    public class ProgressController : Controller
    {
        Uri baseAddress = new Uri("https://localhost:7186/api");
        private readonly HttpClient _httpClient;

        public ProgressController()
        {
            _httpClient = new HttpClient();
            _httpClient.BaseAddress = baseAddress;
        }

        [HttpGet]
        public async Task<IActionResult> Index(int idNhanVien)
        {
            if (idNhanVien == 0) // kiểm tra idDuAn có hợp lệ
            {
                return BadRequest("Invalid thanh vien ID. " + idNhanVien);
            }
            List<BaoCaoTienDoViewModel> baoCaoTienDoViewModels = new List<BaoCaoTienDoViewModel>();
            try
            {
                // Gọi API với idDuAn
                HttpResponseMessage httpResponse = await _httpClient.GetAsync(_httpClient.BaseAddress + $"/BaoCaoTienDo/ThanhVien/" + idNhanVien + "/BaoCaoTienDo");


                if (httpResponse.IsSuccessStatusCode)
                {
                    var data = await httpResponse.Content.ReadAsStringAsync();
                    baoCaoTienDoViewModels = JsonConvert.DeserializeObject<List<BaoCaoTienDoViewModel>>(data);
                }
                else
                {
                    ViewBag.ErrorMessage = "Lỗi khi lấy dữ liệu từ API: " + httpResponse.StatusCode;
                }
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = "Đã có lỗi xảy ra: " + ex.Message;
            }

            ViewBag.IdNhanVien = idNhanVien;

            return View(baoCaoTienDoViewModels);
        }

        [HttpGet]
        public async Task<IActionResult> DownloadFile(DateTime tgNop)
        {
            string originalDateTime = tgNop.ToString();
            DateTime parsedDate = DateTime.ParseExact(originalDateTime, "MM/dd/yyyy hh:mm:ss tt", new System.Globalization.CultureInfo("en-US"));

            // Loại bỏ phần milliseconds bằng cách tạo ra một DateTime mới chỉ với ngày, giờ, phút và giây
            DateTime dateTimeWithoutMilliseconds = new DateTime(
                parsedDate.Year,
                parsedDate.Month,
                parsedDate.Day,
                parsedDate.Hour,
                parsedDate.Minute,
                parsedDate.Second
            );

            // Định dạng lại DateTime thành chuỗi, bỏ qua milliseconds
            string formattedDateTime = dateTimeWithoutMilliseconds.ToString("yyyy-MM-ddTHH:mm:ss");

            // Kiểm tra xem chuỗi có hợp lệ hay không
            if (formattedDateTime == null || formattedDateTime.GetType() != typeof(string))
            {
                return BadRequest("Invalid thoi gian nop: " + formattedDateTime);
            }

            BaoCaoTienDoViewModel baoCaoTienDoViewModel = null; // Khởi tạo biến để lưu thông tin báo cáo

            try
            {

                // Gọi API để lấy chi tiết báo cáo với id
                HttpResponseMessage httpResponse = await _httpClient.GetAsync(_httpClient.BaseAddress + $"/BaoCaoTienDo/BaoCaoTienDo/{formattedDateTime}");

                if (httpResponse.IsSuccessStatusCode)
                {
                    string data = await httpResponse.Content.ReadAsStringAsync();
                    baoCaoTienDoViewModel = JsonConvert.DeserializeObject<BaoCaoTienDoViewModel>(data);
                }
                else
                {
                    //15 / 10 / 2024 10:01:04 CH

                    return NotFound("Báo cáo tiến độ không tồn tại. " + formattedDateTime);
                }
            }
            catch (Exception ex)
            {
                return BadRequest("Đã có lỗi xảy ra: " + ex.Message);
            }

            if (baoCaoTienDoViewModel?.FileTienDo == null)
            {
                return NotFound("File không tồn tại.");
            }

            // Trả về file cho client tải xuống
            return File(baoCaoTienDoViewModel.FileTienDo, "application/octet-stream", baoCaoTienDoViewModel.FileNameTienDo);
        }

        [HttpGet]
        public async Task<IActionResult> Create(int idNhanVien)
        {
            List<CongViecViewModel> danhSachCongViec = new List<CongViecViewModel>();
            try
            {
                // Gọi API để lấy danh sách công việc
                using (var client = new HttpClient())
                {
                    client.BaseAddress = new Uri("https://localhost:7186/");
                    var response = await client.GetAsync("api/CongViecs");

                    if (response.IsSuccessStatusCode)
                    {
                        var data = await response.Content.ReadAsStringAsync();
                        danhSachCongViec = JsonConvert.DeserializeObject<List<CongViecViewModel>>(data);
                    }
                    else
                    {
                        ModelState.AddModelError("", "Không thể lấy danh sách công việc.");
                    }
                }
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "Đã xảy ra lỗi: " + ex.Message);
            }

            ViewBag.DanhSachCongViec = new SelectList(danhSachCongViec, "IdCongViec", "TenCongViec");
            ViewBag.IdNhanVien = idNhanVien;
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(BaoCaoTienDoCreateRequest request, int idNhanVien)
        {
            if (!ModelState.IsValid)
            {
                // Lấy tất cả các lỗi từ ModelState
                var errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).ToList();
                string errorMessage = string.Join("\n", errors); // Ghép các lỗi thành một chuỗi
                TempData["ErrorMessage"] = errorMessage; // Lưu thông báo lỗi vào TempData
                ViewBag.IdNhanVien = idNhanVien; // Lưu idNhanVien vào ViewBag để hiển thị trong View
                return View(request); // Nếu dữ liệu không hợp lệ, trả về lại form
            }

            try
            {
                using var content = new MultipartFormDataContent();

                // Thêm các trường khác vào MultipartFormDataContent
                content.Add(new StringContent(request.NgayBD.ToString("yyyy-MM-dd")), "NgayBD");
                content.Add(new StringContent(request.NgayKT.ToString("yyyy-MM-dd")), "NgayKT");
                content.Add(new StringContent(request.TrangThai.ToString()), "TrangThai");
                content.Add(new StringContent(request.Note), "Note");
                content.Add(new StringContent(request.FileNameTienDo), "FileNameTienDo");
                content.Add(new StringContent(request.IdNV_ThanhVien.ToString()), "IdNV_ThanhVien");
                content.Add(new StringContent(request.IdCongViec.ToString()), "IdCongViec");

                if (request.FileTienDo != null && request.FileTienDo.Length > 0)
                {
                    var fileContent = new StreamContent(request.FileTienDo.OpenReadStream());
                    fileContent.Headers.ContentType = new MediaTypeHeaderValue(request.FileTienDo.ContentType);
                    content.Add(fileContent, "FileTienDo", request.FileTienDo.FileName);
                }

                // Gửi POST request tới API
                HttpResponseMessage response = await _httpClient.PostAsync(_httpClient.BaseAddress + "/BaoCaoTienDo", content);

                if (response.IsSuccessStatusCode)
                {
                    return RedirectToAction("Index", new { idNhanVien = request.IdNV_ThanhVien }); // Quay lại danh sách báo cáo sau khi thành công
                }
                else
                {
                    string errorContent = await response.Content.ReadAsStringAsync();
                    ModelState.AddModelError("", "Lỗi khi tạo báo cáo: " + response.StatusCode + " - " + errorContent);
                    TempData["ErrorMessage"] = "Lỗi khi tạo báo cáo: " + response.StatusCode + " - " + errorContent; // Lưu thông báo lỗi vào TempData
                }

            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Đã xảy ra lỗi: " + ex.Message;
            }

            ViewBag.IdNhanVien = idNhanVien; // Đặt lại idNhanVien vào ViewBag

            return View(request); // Trả về lại form nếu có lỗi
        }


    }
}
