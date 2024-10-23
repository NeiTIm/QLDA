using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Newtonsoft.Json;
using QLDuAnSolution.Application.Catalog.BaoCaoTienDo;
using QLDuAnSolution.Data.Entities;
using QLDuASolution.ViewModels.Catalog.BaoCao;
using QLDuASolution.ViewModels.Catalog.BaoCaoTienDo;
using QLDuASolution.ViewModels.Catalog.CongViecs;
using System.Globalization;
using System.Net.Http.Headers;
using System.Runtime.InteropServices;

namespace QLDuAnSolution.Admin.Controllers
{
    public class BaoCaoTienDoController : Controller
    {
        Uri baseAddress = new Uri("https://localhost:7186/api");
        private readonly HttpClient _httpClient;

        public BaoCaoTienDoController()
        {
            _httpClient = new HttpClient();
            _httpClient.BaseAddress = baseAddress;
        }

        //Get by Admin
        [HttpGet]
        public async Task<IActionResult> IndexByAdmin(int idCongViec)
        {
            if (idCongViec == 0) // kiểm tra idDuAn có hợp lệ
            {
                return BadRequest("Invalid cong viec ID. " + idCongViec);
            }
            List<BaoCaoTienDoViewModel> baoCaoTienDoViewModels = new List<BaoCaoTienDoViewModel>();
            try
            {
                // Gọi API với idDuAn
                HttpResponseMessage httpResponse = await _httpClient.GetAsync(_httpClient.BaseAddress + $"/BaoCaoTienDo/CongViec/" + idCongViec + "/BaoCaoTienDo");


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

            ViewBag.IdCongViec = idCongViec;

            return View(baoCaoTienDoViewModels);
        }

        //Get
        [HttpGet]
        public async Task<IActionResult> Index(int idCongViec, int idThanhVien)
        {

            if (idCongViec == 0) // kiểm tra idDuAn có hợp lệ
            {
                return BadRequest("Invalid cong viec ID. " + idCongViec);
            }
            if (idThanhVien == 0)
            {
                return BadRequest("Invalid thanh vien ID. " + idThanhVien);
            }
            List<BaoCaoTienDoViewModel> baoCaoTienDoViewModels = new List<BaoCaoTienDoViewModel>();
            try
            {
                // Gọi API với idDuAn
                HttpResponseMessage httpResponse = await _httpClient.GetAsync(_httpClient.BaseAddress + $"/BaoCaoTienDo/CongViec/{idCongViec}/ThanhVien/{idThanhVien}/BaoCaoTienDo");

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

            ViewBag.IdCongViec = idCongViec;
            ViewBag.IdThanhVien = idThanhVien;

            return View(baoCaoTienDoViewModels);
        }
        [HttpGet]
        public async Task<IActionResult> IndexByCongViec(int idCongViec, int idThanhVien)
        {
            if (idCongViec == 0) // kiểm tra idDuAn có hợp lệ
            {
                return BadRequest("Invalid cong viec ID. " + idCongViec);
            }
            if (idThanhVien == 0)
            {
                return BadRequest("Invalid cong viec ID. " + idThanhVien);
            }
            List<BaoCaoTienDoViewModel> baoCaoTienDoViewModels = new List<BaoCaoTienDoViewModel>();
            try
            {
                // Gọi API với idDuAn
                HttpResponseMessage httpResponse = await _httpClient.GetAsync(_httpClient.BaseAddress + $"/BaoCaoTienDo/CongViec/{idCongViec}/ThanhVien/{idThanhVien}/BaoCaoTienDo");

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

            ViewBag.IdCongViec = idCongViec;
            ViewBag.IdThanhVien = idThanhVien;

            return View(baoCaoTienDoViewModels);
        }
        [HttpGet]
        public async Task<IActionResult> DownloadFile(int id)
        {
            if (id <= 0) // Kiểm tra id có hợp lệ
            {
                return BadRequest("Invalid ID: " + id);
            }

            BaoCaoTienDoViewModel baoCaoTienDoViewModel = null;


            try
            {
                // Gọi API để lấy chi tiết báo cáo với id
                HttpResponseMessage httpResponse = await _httpClient.GetAsync(_httpClient.BaseAddress + $"/BaoCaoTienDo/BaoCaoTienDo/{id}");

                if (httpResponse.IsSuccessStatusCode)
                {
                    string data = await httpResponse.Content.ReadAsStringAsync();
                    baoCaoTienDoViewModel = JsonConvert.DeserializeObject<BaoCaoTienDoViewModel>(data);
                }
                else
                {
                    return NotFound("Báo cáo không tồn tại.");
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

            //HttpResponseMessage httpResponse = await _httpClient.GetAsync(_httpClient.BaseAddress + $"/BaoCaoTienDo/BaoCaoTienDo/{id}");

            //if (httpResponse.IsSuccessStatusCode)
            //{
            //    string data = await httpResponse.Content.ReadAsStringAsync();
            //    var baoCaoTienDo = JsonConvert.DeserializeObject<BaoCaoTienDoViewModel>(data);

            //    // Kiểm tra nếu file tồn tại
            //    if (baoCaoTienDo.FileTienDo != null && baoCaoTienDo.FileTienDo.Length > 0)
            //    {
            //        // Kiểm tra xem byte[] có dữ liệu hợp lệ không
            //        if (baoCaoTienDo.FileTienDo.All(b => b == 0)) // kiểm tra xem tất cả byte có phải là 0 không
            //        {
            //            return NotFound("File không chứa dữ liệu.");
            //        }

            //        // Lấy loại file từ tên file
            //        var fileName = baoCaoTienDo.FileNameTienDo;
            //        var fileExtension = Path.GetExtension(fileName).ToLower();

            //        // Đặt Content-Type dựa trên phần mở rộng file
            //        string contentType;
            //        switch (fileExtension)
            //        {
            //            case ".pdf":
            //                contentType = "application/pdf";
            //                break;
            //            case ".jpg":
            //            case ".jpeg":
            //                contentType = "image/jpeg";
            //                break;
            //            case ".png":
            //                contentType = "image/png";
            //                break;
            //            case ".doc":
            //            case ".docx":
            //                contentType = "application/vnd.openxmlformats-officedocument.wordprocessingml.document";
            //                break;
            //            default:
            //                contentType = "application/octet-stream";
            //                break;
            //        }

            //        // Trả về file dưới dạng FileResult
            //        return File(baoCaoTienDo.FileTienDo, contentType, fileName);
            //    }
            //    else
            //    {
            //        return NotFound("File không tồn tại hoặc bị lỗi.");
            //    }
            //}

            //return NotFound("Báo cáo không tồn tại.");
        }


        //Create
        [HttpGet]
        public async Task<IActionResult> Create(int idCongViec, int idThanhVien)
        {
            //List<CongViecViewModel> danhSachCongViec = new List<CongViecViewModel>();
            //try
            //{
            //    // Gọi API để lấy danh sách công việc
            //    using (var client = new HttpClient())
            //    {
            //        client.BaseAddress = new Uri("https://localhost:7186/");
            //        var response = await client.GetAsync("api/CongViecs");

            //        if (response.IsSuccessStatusCode)
            //        {
            //            var data = await response.Content.ReadAsStringAsync();
            //            danhSachCongViec = JsonConvert.DeserializeObject<List<CongViecViewModel>>(data);
            //        }
            //        else
            //        {
            //            ModelState.AddModelError("", "Không thể lấy danh sách công việc.");
            //        }
            //    }
            //}
            //catch (Exception ex)
            //{
            //    ModelState.AddModelError("", "Đã xảy ra lỗi: " + ex.Message);
            //}

            //ViewBag.DanhSachCongViec = new SelectList(danhSachCongViec, "IdCongViec", "TenCongViec");
            ViewBag.IdThanhVien = idThanhVien;
            ViewBag.IdCongViec = idCongViec;
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Create(BaoCaoTienDoCreateRequest request, int idCongViec, int idThanhVien)
        {
            if (!ModelState.IsValid)
            {
                // Lấy tất cả các lỗi từ ModelState
                var errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).ToList();
                string errorMessage = string.Join("\n", errors); // Ghép các lỗi thành một chuỗi
                TempData["ErrorMessage"] = errorMessage; // Lưu thông báo lỗi vào TempData
                ViewBag.IdNhanVien = idThanhVien; // Lưu idNhanVien vào ViewBag để hiển thị trong View
                ViewBag.IdCongViec = idCongViec;
                return View(request); // Nếu dữ liệu không hợp lệ, trả về lại form
            }

            try
            {
                using var content = new MultipartFormDataContent();

                // Thêm các trường khác vào MultipartFormDataContent
                content.Add(new StringContent(request.Id.ToString()), "Id");
                content.Add(new StringContent(request.TGNop.ToString("yyyy-MM-ddTHH:mm:ss")), "NgayBD");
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
                    return RedirectToAction("Index", new { idCongViec = request.IdCongViec, idThanhVien = request.IdNV_ThanhVien }); // Quay lại danh sách báo cáo sau khi thành công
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

            ViewBag.IdThanhVien = idThanhVien; // Đặt lại idNhanVien vào ViewBag
            ViewBag.IdCongViec = idCongViec;

            return View(request); // Trả về lại form nếu có lỗi
        }

        //Delete
        [HttpPost]
        public async Task<IActionResult> Delete(int id, int idCongViec, int idThanhVien)
        {
            try
            {
                // Thực hiện việc xóa bằng API hoặc trong database
                var response = await _httpClient.DeleteAsync($"{_httpClient.BaseAddress}/BaoCaoTienDo/{id}");

                if (response.IsSuccessStatusCode)
                {
                    //return Json(new { success = true });
                    return RedirectToAction("Index", new { idCongViec, idThanhVien });
                }
                else
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    return Json(new { success = false, message = "Lỗi khi xóa báo cáo: " + errorContent });
                    //return View();
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Đã có lỗi xảy ra: " + ex.Message });

            }
        }


        //Edit
        [HttpGet]
        public async Task<IActionResult> Edit(int id, int idCongViec, int idThanhVien)
        {
            if (id <= 0) // Kiểm tra ID có hợp lệ
            {
                return BadRequest("Invalid ID: " + id);
            }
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

            //--------------------------------------------------------------------------------
            BaoCaoTienDoViewModel baoCaoTienDoViewModel = null;
            try
            {
                // Gọi API để lấy thông tin báo cáo với ID
                HttpResponseMessage httpResponse = await _httpClient.GetAsync(_httpClient.BaseAddress + $"/BaoCaoTienDo/BaoCaoTienDo/{id}");

                if (httpResponse.IsSuccessStatusCode)
                {
                    string data = await httpResponse.Content.ReadAsStringAsync();
                    baoCaoTienDoViewModel = JsonConvert.DeserializeObject<BaoCaoTienDoViewModel>(data);
                }
                else
                {
                    return NotFound("Báo cáo không tồn tại.");
                }
            }
            catch (Exception ex)
            {
                return BadRequest("Đã có lỗi xảy ra: " + ex.Message);
            }

            var request = new BaoCaoTienDoCreateRequest
            {
                Id = baoCaoTienDoViewModel.Id,
                TGNop = baoCaoTienDoViewModel.TGNop,
                NgayBD = baoCaoTienDoViewModel.NgayBD,
                NgayKT = baoCaoTienDoViewModel.NgayKT,
                TrangThai = baoCaoTienDoViewModel.TrangThai,
                Note = baoCaoTienDoViewModel.Note,
                IdNV_ThanhVien = baoCaoTienDoViewModel.IdNV_ThanhVien,
                IdCongViec = baoCaoTienDoViewModel.IdCongViec,
                FileNameTienDo = baoCaoTienDoViewModel.FileNameTienDo,
                FileTienDo = ConvertByteArrayToIFormFile(baoCaoTienDoViewModel.FileTienDo, baoCaoTienDoViewModel.FileNameTienDo, "application/octet-stream")
            };

            ViewBag.Id = request.Id;
            ViewBag.TGNop = request.TGNop;
            ViewBag.NgayBD = request.NgayBD;
            ViewBag.NgayKT = request.NgayKT;
            ViewBag.TrangThai = request.TrangThai;
            ViewBag.Note = request.Note;
            //ViewBag.FileTienDo = baoCaoTienDoViewModel.FileTienDo;
            // Lấy tệp từ API
            ViewBag.FileDownloadUrl = Url.Action("DownloadFile", new { id = baoCaoTienDoViewModel.Id });
            ViewBag.FileTienDo = request.FileTienDo;
            ViewBag.FileNameTienDo = request.FileNameTienDo;
            ViewBag.IdThanhVien = idThanhVien;
            ViewBag.IdCongViec = idCongViec;

            //ViewBag.DanhSachCongViec = new SelectList(danhSachCongViec, "IdCongViec", "TenCongViec");
            return View(request);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(BaoCaoTienDoCreateRequest baoCaoTienDoViewModel)
        {
            if (!ModelState.IsValid)
            {
                var errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).ToList();
                string errorMessage = string.Join("\n", errors);
                TempData["ErrorMessage"] = errorMessage;
                return View(baoCaoTienDoViewModel);
            }

            try
            {
                // Tạo request mới từ view model
                var request = new BaoCaoTienDoCreateRequest
                {
                    TGNop = baoCaoTienDoViewModel.TGNop,
                    NgayBD = baoCaoTienDoViewModel.NgayBD,
                    NgayKT = baoCaoTienDoViewModel.NgayKT,
                    TrangThai = baoCaoTienDoViewModel.TrangThai,
                    Note = baoCaoTienDoViewModel.Note,
                    IdNV_ThanhVien = baoCaoTienDoViewModel.IdNV_ThanhVien,
                    IdCongViec = baoCaoTienDoViewModel.IdCongViec,
                    FileNameTienDo = baoCaoTienDoViewModel.FileNameTienDo,
                    FileTienDo = baoCaoTienDoViewModel.FileTienDo,
                };

                // Gửi POST request để tạo báo cáo mới
                using var content = new MultipartFormDataContent();
                content.Add(new StringContent(request.TGNop.ToString("yyyy-MM-ddTHH:mm:ss")), "TGNop");
                content.Add(new StringContent(request.NgayBD.ToString("yyyy-MM-dd")), "NgayBD");
                content.Add(new StringContent(request.NgayKT.ToString("yyyy-MM-dd")), "NgayKT");
                content.Add(new StringContent(request.TrangThai.ToString()), "TrangThai");
                content.Add(new StringContent(request.Note), "Note");
                content.Add(new StringContent(request.FileNameTienDo), "FileNameTienDo");
                content.Add(new StringContent(request.IdNV_ThanhVien.ToString()), "IdNV_ThanhVien");
                content.Add(new StringContent(request.IdCongViec.ToString()), "IdCongViec");

                if (request.FileTienDo != null)
                {
                    var fileContent = new StreamContent(request.FileTienDo.OpenReadStream());
                    fileContent.Headers.ContentType = new MediaTypeHeaderValue(request.FileTienDo.ContentType);
                    content.Add(fileContent, "FileTienDo", request.FileTienDo.FileName);
                }

                // Gửi yêu cầu tới API
                HttpResponseMessage response = await _httpClient.PostAsync(_httpClient.BaseAddress + "/BaoCaoTienDo", content);

                if (response.IsSuccessStatusCode)
                {
                    // Xóa báo cáo cũ
                    await _httpClient.DeleteAsync(_httpClient.BaseAddress + $"/BaoCaoTienDo/{baoCaoTienDoViewModel.Id}");
                    TempData["SuccessMessage"] = "Tạo báo cáo thành công và xóa báo cáo cũ!";
                    return RedirectToAction("Index", new { idCongViec = baoCaoTienDoViewModel.IdCongViec, idThanhVien = baoCaoTienDoViewModel.IdNV_ThanhVien }); // Quay lại danh sách báo cáo
                }
                else
                {
                    string errorContent = await response.Content.ReadAsStringAsync();
                    ModelState.AddModelError("", "Lỗi khi tạo báo cáo: " + response.StatusCode + " - " + errorContent);
                    TempData["ErrorMessage"] = "Lỗi khi tạo báo cáo: " + response.StatusCode + " - " + errorContent;
                }
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Đã xảy ra lỗi: " + ex.Message;
            }

            return View(baoCaoTienDoViewModel);
        }




        // Phương thức để lấy danh sách công việc
        //private async Task<List<CongViecViewModel>> GetDanhSachCongViec()
        //{
        //    List<CongViecViewModel> danhSachCongViec = new List<CongViecViewModel>();
        //    using (var client = new HttpClient())
        //    {
        //        client.BaseAddress = new Uri("https://localhost:7186/");
        //        var response = await client.GetAsync("api/CongViecs");

        //        if (response.IsSuccessStatusCode)
        //        {
        //            var data = await response.Content.ReadAsStringAsync();
        //            danhSachCongViec = JsonConvert.DeserializeObject<List<CongViecViewModel>>(data);
        //        }
        //    }
        //    return danhSachCongViec;
        //}

        //private async Task<byte[]> ConvertIFormFileToByteArray(IFormFile file)
        //{
        //    if (file == null || file.Length == 0)
        //        return null;

        //    using (var memoryStream = new MemoryStream())
        //    {
        //        await file.CopyToAsync(memoryStream);
        //        return memoryStream.ToArray();
        //    }
        //}

        private IFormFile ConvertByteArrayToIFormFile(byte[] fileBytes, string fileName, string contentType)
        {
            if (fileBytes == null || fileBytes.Length == 0)
                return null;

            var stream = new MemoryStream(fileBytes);
            return new FormFile(stream, 0, fileBytes.Length, fileName, fileName)
            {
                Headers = new HeaderDictionary(),
                ContentType = contentType
            };
        }

    }
}