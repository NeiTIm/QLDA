using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using QLDuASolution.ViewModels.Catalog.BaoCao;
using System.Text;

namespace QLDuAnSolution.GiamDoc.Controllers
{
    public class BaoCaoController : Controller
    {
        Uri baseAddress = new Uri("https://localhost:7186/api");
        private readonly HttpClient _httpClient;

        public BaoCaoController()
        {
            _httpClient = new HttpClient();
            _httpClient.BaseAddress = baseAddress;
        }

        [HttpGet]
        public IActionResult Index(int idDuAn)
        {
            List<BaoCaoViewModel> baoCaoViewModels = new List<BaoCaoViewModel>();
            try
            {
                // Gọi API với idDuAn
                HttpResponseMessage httpResponse = _httpClient.GetAsync(_httpClient.BaseAddress + $"/BaoCao/DuAn/{idDuAn}").Result;

                if (httpResponse.IsSuccessStatusCode)
                {
                    string data = httpResponse.Content.ReadAsStringAsync().Result;
                    baoCaoViewModels = JsonConvert.DeserializeObject<List<BaoCaoViewModel>>(data);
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
            //ViewData["IdDuAn"] = idDuAn;
            // Truyền idDuAn vào ViewBag
            ViewBag.IdDuAn = idDuAn;

            // Debug: Kiểm tra số lượng báo cáo nhận được
            ViewBag.ReportCount = baoCaoViewModels.Count;

            // Truyền dữ liệu vào View
            return View(baoCaoViewModels);
        }




        public async Task<IActionResult> DownloadFile(int idBaoCao, int idDuAn)
        {
            var apiUrl = $"{baseAddress}/{idBaoCao}/duans/{idDuAn}";

            using (var client = new HttpClient())
            {
                var response = await client.GetAsync(apiUrl);

                if (!response.IsSuccessStatusCode)
                {
                    return NotFound();
                }

                var fileContent = await response.Content.ReadAsByteArrayAsync();

                if (fileContent == null || fileContent.Length == 0)
                {
                    return BadRequest("Dữ liệu tệp bị rỗng hoặc hỏng.");
                }

                var fileName = response.Content.Headers.ContentDisposition?.FileName ?? "report_file.docx";

                var mimeType = "application/vnd.openxmlformats-officedocument.wordprocessingml.document";

                return File(fileContent, mimeType, fileName);
            }
        }



        // GET: BaoCao/Update/5
        public async Task<IActionResult> Update(int idBaoCao, int idDuAn)
        {
            var apiUrl = $"{baseAddress}/{idBaoCao}/duans/{idDuAn}";

            using (var client = new HttpClient())
            {
                var response = await client.GetAsync(apiUrl);
                if (!response.IsSuccessStatusCode)
                {
                    return NotFound();
                }

                // Lấy dữ liệu báo cáo từ API
                var reportJson = await response.Content.ReadAsStringAsync();
                var report = JsonConvert.DeserializeObject<BaoCaoViewModel>(reportJson);

                if (report == null)
                {
                    return NotFound();
                }
                return View(report); // Trả về view để hiển thị form cập nhật
            }
        }

        // POST: BaoCao/Update/5
        [HttpPut]
        public async Task<IActionResult> Update(int idBaoCao, int idDuAn, [Bind("IdBaoCao, TieuDe, NoiDung, FileNameBaoCao")] BaoCaoViewModel report, IFormFile fileBaoCao)
        {
            if (idBaoCao != report.IdBaoCao)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                if (fileBaoCao != null && fileBaoCao.Length > 0)
                {
                    using (var memoryStream = new MemoryStream())
                    {
                        await fileBaoCao.CopyToAsync(memoryStream);
                        report.FileBaoCao = memoryStream.ToArray();
                        report.FileNameBaoCao = fileBaoCao.FileName; // Lưu tên tệp
                    }
                }

                var apiUrl = $"{baseAddress}/api/BaoCao/{idBaoCao}/duans/{idDuAn}";

                using (var client = new HttpClient())
                {
                    var reportJson = JsonConvert.SerializeObject(report);
                    var content = new StringContent(reportJson, Encoding.UTF8, "application/json");

                    // Gửi yêu cầu PUT tới API để cập nhật báo cáo
                    var response = await client.PutAsync(apiUrl, content);

                    if (!response.IsSuccessStatusCode)
                    {
                        ViewBag.ErrorMessage = "Cập nhật không thành công. Vui lòng thử lại.";
                        return View(report);
                    }
                }

                return RedirectToAction(nameof(Index)); // Chuyển hướng về trang Index
            }

            ViewBag.ErrorMessage = "Thông tin không hợp lệ. Vui lòng kiểm tra lại.";
            return View(report);
        }


        public IActionResult Create(int idDuAn)
        {
            ViewBag.IdDuAn = idDuAn; // Lưu idDuAn vào ViewBag
            var model = new BaoCaoViewModel
            {
                NgayGioTao = DateTime.Now // Nếu bạn cần khởi tạo Ngày giờ tạo
            };
            return View(model);
        }


        //[HttpPost]
        //public async Task<IActionResult> Create(int idDuAn, [Bind("TieuDe, NoiDung, FileNameBaoCao, UploadedFile")] BaoCaoViewModel report)
        //{
        //    if (ModelState.IsValid)
        //    {
        //        report.NgayGioTao = DateTime.Now;
        //        report.FileBaoCao = report.UploadedFileBytes;

        //        // Kiểm tra tệp được tải lên
        //        if (report.UploadedFile != null && report.UploadedFile.Length > 0)
        //        {
        //            using (var memoryStream = new MemoryStream())
        //            {
        //                await report.UploadedFile.CopyToAsync(memoryStream);
        //                report.FileBaoCao = memoryStream.ToArray(); // Chuyển đổi tệp sang byte[]
        //            }
        //            report.FileNameBaoCao = report.UploadedFile.FileName; // Lưu tên tệp
        //        }

        //        var apiUrl = $"{baseAddress}/duans/{idDuAn}"; // URL của API để tạo báo cáo mới

        //        // Gán idDuAn vào report nếu cần
        //        report.IdDuAn = idDuAn; // Giả sử bạn có trường IdDuAn trong BaoCaoViewModel

        //        using (var client = new HttpClient())
        //        {
        //            // Chuyển đổi đối tượng report thành JSON
        //            var reportJson = JsonConvert.SerializeObject(report);
        //            var content = new StringContent(reportJson, Encoding.UTF8, "application/json");

        //            // Gửi yêu cầu POST tới API để tạo báo cáo mới
        //            var response = await client.PostAsync(apiUrl, content);

        //            if (!response.IsSuccessStatusCode)
        //            {
        //                return View(report); // Trả về cùng một view nếu tạo không thành công
        //            }
        //        }

        //        return RedirectToAction(nameof(Index)); // Chuyển hướng đến trang quản lý báo cáo sau khi tạo thành công
        //    }

        //    return View(report); // Trả về cùng một view nếu ModelState không hợp lệ
        //}


    }
}
