
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Newtonsoft.Json;
//using QLDuAnSolution.Application.Catalog.BaoCaoo;
using QLDuAnSolution.Data.Entities;
using QLDuASolution.ViewModels.Catalog.BaoCao;

using QLDuASolution.ViewModels.Catalog.BaoCaoTienDo;
using QLDuASolution.ViewModels.Catalog.CongViecs;
using System.Net.Http.Headers;
using System.Text;

namespace QLDuAnSolution.Admin.Controllers
{
    public class BaoCaooController : Controller
    {
        //private readonly IBaoCaooService _baoCaooService;
        Uri baseAddress = new Uri("https://localhost:7186/api");
        private readonly HttpClient _httpClient;

        public BaoCaooController(IHttpClientFactory httpClientFactory)
        {
            _httpClient = new HttpClient();
            _httpClient.BaseAddress = baseAddress;
        }


        [HttpGet]
        public async Task<IActionResult> IndexLeader(int idDuAn, int idNhanVien)
        {
            if (idDuAn == 0)
            {
                return BadRequest("Invalid DuAn ID. " + idDuAn);
            }

            List<BaoCaoViewModel> baoCaoViewModels = new List<BaoCaoViewModel>();
            try
            {
                HttpResponseMessage httpResponse = await _httpClient.GetAsync(_httpClient.BaseAddress + $"/BaoCaoo/DuAn/" + idDuAn);

                if (httpResponse.IsSuccessStatusCode)
                {
                    string data = await httpResponse.Content.ReadAsStringAsync();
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

            ViewBag.IdDuAn = idDuAn;
            ViewBag.IdNhanVien = idNhanVien;
            ViewBag.ReportCount = baoCaoViewModels.Count;

            return View(baoCaoViewModels);
        }


        [HttpGet]
        public async Task<IActionResult> DetailsLeader(int idBaoCao, int idDuAn, int idNhanVien)
        {
            if (idBaoCao <= 0) // Kiểm tra idBaoCao có hợp lệ
            {
                return BadRequest("Invalid BaoCao ID: " + idBaoCao);
            }

            BaoCaoViewModel baoCaoViewModel = null; // Khởi tạo biến để lưu thông tin báo cáo

            try
            {
                // Gọi API để lấy chi tiết báo cáo với idBaoCao
                HttpResponseMessage httpResponse = await _httpClient.GetAsync(_httpClient.BaseAddress + $"/BaoCaoo/BaoCao/{idBaoCao}");

                if (httpResponse.IsSuccessStatusCode)
                {
                    string data = await httpResponse.Content.ReadAsStringAsync();
                    baoCaoViewModel = JsonConvert.DeserializeObject<BaoCaoViewModel>(data);
                }
                else
                {
                    ViewBag.ErrorMessage = "Lỗi từ API: " + httpResponse.StatusCode;
                    return View(); // Trả về view mà không có mô hình
                }
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = "Đã có lỗi xảy ra: " + ex.Message;
                return View(); // Trả về view mà không có mô hình
            }

            // Nếu không tìm thấy báo cáo
            if (baoCaoViewModel == null)
            {
                return NotFound($"Báo cáo với ID {idBaoCao} không tồn tại.");
            }
            ViewBag.Id = baoCaoViewModel.IdBaoCao;
            ViewBag.TenBaoCao = baoCaoViewModel.TieuDe;
            ViewBag.NoiDung = baoCaoViewModel.NoiDung;
            ViewBag.NgayTao = baoCaoViewModel.NgayGioTao.ToString("dd/MM/yyyy");
            ViewBag.FileNameBaoCao = baoCaoViewModel.FileNameBaoCao;
            ViewBag.IdDuAn = baoCaoViewModel.IdDuAn;
            ViewBag.IdNhanVien_Leader = baoCaoViewModel.IdNhanVien_Leader;

          
            // Trả về view với thông tin báo cáo
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> DownloadFileLeader(int id)
        {
            if (id <= 0) // Kiểm tra id có hợp lệ
            {
                return BadRequest("Invalid ID: " + id);
            }

            BaoCaoViewModel baoCaoViewModel = null; // Khởi tạo biến để lưu thông tin báo cáo

            try
            {
                // Gọi API để lấy chi tiết báo cáo với id
                HttpResponseMessage httpResponse = await _httpClient.GetAsync(_httpClient.BaseAddress + $"/BaoCaoo/BaoCao/{id}");

                if (httpResponse.IsSuccessStatusCode)
                {
                    string data = await httpResponse.Content.ReadAsStringAsync();
                    baoCaoViewModel = JsonConvert.DeserializeObject<BaoCaoViewModel>(data);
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

            if (baoCaoViewModel?.FileBaoCao == null)
            {
                return NotFound("File không tồn tại.");
            }

            // Trả về file cho client tải xuống
            return File(baoCaoViewModel.FileBaoCao, "application/octet-stream", baoCaoViewModel.FileNameBaoCao);
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int idBaoCao, int idDuAn, int idNhanVien)
        {
            if (idBaoCao <= 0) // Kiểm tra idBaoCao có hợp lệ
            {
                return BadRequest("Invalid BaoCao ID: " + idBaoCao);
            }

            BaoCaoViewModel baoCaoViewModel = null; // Khởi tạo biến để lưu thông tin báo cáo

            try
            {
                // Gọi API để lấy chi tiết báo cáo với idBaoCao
                HttpResponseMessage httpResponse = await _httpClient.GetAsync(_httpClient.BaseAddress + $"/BaoCaoo/BaoCao/" + idBaoCao);

                if (httpResponse.IsSuccessStatusCode)
                {
                    string data = await httpResponse.Content.ReadAsStringAsync();
                    baoCaoViewModel = JsonConvert.DeserializeObject<BaoCaoViewModel>(data);
                }
                else
                {
                    ViewBag.ErrorMessage = "Lỗi từ API: " + httpResponse.StatusCode;
                    return View(); // Trả về view mà không có mô hình
                }
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = "Đã có lỗi xảy ra: " + ex.Message;
                return View(); // Trả về view mà không có mô hình
            }

            // Nếu không tìm thấy báo cáo
            if (baoCaoViewModel == null)
            {
                return NotFound($"Báo cáo với ID {idBaoCao} không tồn tại.");
            }
            ViewBag.IdDuAn = baoCaoViewModel.IdDuAn;
            ViewBag.IdNhanVien_Leader = baoCaoViewModel.IdNhanVien_Leader;
            // Trả về view với thông tin báo cáo để chỉnh sửa
            return View(baoCaoViewModel);
        }
        [HttpPost]
        public async Task<IActionResult> Edit(BaoCaoViewModel baoCaoViewModel, IFormFile fileBaoCaos, int idDuAn)
        {
            if (!ModelState.IsValid) // Kiểm tra nếu model không hợp lệ
            {
                return View(baoCaoViewModel); // Trả về view với dữ liệu người dùng đã nhập
            }

            try
            {
                // Nếu có file được tải lên, xử lý file
                if (fileBaoCaos != null)
                {
                    using (var memoryStream = new MemoryStream())
                    {
                        await fileBaoCaos.CopyToAsync(memoryStream);
                        baoCaoViewModel.FileBaoCao = memoryStream.ToArray();
                        baoCaoViewModel.FileNameBaoCao = fileBaoCaos.FileName;
                    }
                }

                // Chuẩn bị dữ liệu để gửi lên API
                var jsonContent = JsonConvert.SerializeObject(baoCaoViewModel);
                var contentString = new StringContent(jsonContent, Encoding.UTF8, "application/json");

                // Gọi API với phương thức PUT để cập nhật báo cáo
                HttpResponseMessage httpResponse = await _httpClient.PutAsync(_httpClient.BaseAddress + $"/BaoCaoo/", contentString);

                // Nếu API trả về thành công, chuyển hướng về trang Index
                if (httpResponse.IsSuccessStatusCode)
                {
                    return RedirectToAction("IndexLeader", new { idDuAn = baoCaoViewModel.IdDuAn });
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

            // Nếu có lỗi, trả về trang cập nhật với dữ liệu hiện tại
            return View(baoCaoViewModel);
        }

        [HttpGet]
        public async Task<IActionResult> Create(int idDuAn, int idNhanVien)
        {
            ViewBag.IdNhanVien = idNhanVien;
            ViewBag.IdDuAn = idDuAn;
            return View();
        }


        [HttpPost]
        public async Task<IActionResult> Create(BaoCaoCreateRequest request, int idDuAn)
        {
            if (!ModelState.IsValid)
            {
                // Lấy tất cả các lỗi từ ModelState
                var errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).ToList();
                string errorMessage = string.Join("\n", errors); // Ghép các lỗi thành một chuỗi
                TempData["ErrorMessage"] = errorMessage; // Lưu thông báo lỗi vào TempData
                ViewBag.IdDuAn = idDuAn; // Lưu idNhanVien vào ViewBag để hiển thị trong View
                return View(request); // Nếu dữ liệu không hợp lệ, trả về lại form
            }

            try
            {
                var content = new MultipartFormDataContent();

                content.Add(new StringContent(request.TieuDe), "TieuDe");
                content.Add(new StringContent(request.NoiDung), "NoiDung");
                content.Add(new StringContent(request.NgayGioTao.ToString("o")), "NgayGioTao"); // Ensure proper date format
                content.Add(new StringContent(request.FileNameBaoCao), "FileNameBaoCao");
                content.Add(new StringContent(request.IdDuAn.ToString()), "IdDuAn");
                content.Add(new StringContent(request.IdNhanVien_Leader.ToString()), "IdNhanVien_Leader");

                if (request.FileBaoCao != null && request.FileBaoCao.Length > 0)
                {
                    var fileContent = new StreamContent(request.FileBaoCao.OpenReadStream());
                    fileContent.Headers.ContentType = new MediaTypeHeaderValue(request.FileBaoCao.ContentType);
                    content.Add(fileContent, "FileBaoCao", request.FileBaoCao.FileName);
                }

                // Gửi POST request tới API
                HttpResponseMessage response = await _httpClient.PostAsync(_httpClient.BaseAddress + "/BaoCaoo", content);

                if (response.IsSuccessStatusCode)
                {
                    return RedirectToAction("Index", new { idDuAn = request.IdDuAn }); // Quay lại danh sách báo cáo sau khi thành công
                }
                else
                {
                    string errorContent = await response.Content.ReadAsStringAsync();
                    ModelState.AddModelError("", "Lỗi khi tạo báo cáo: " + response.StatusCode + " - " + errorContent);
                    TempData["ErrorMessage"] = "Lỗi khi tạo báo cáo: " + response.StatusCode + " - " + errorContent; // Lưu thông báo lỗi vào TempData
                    return RedirectToAction("Index", new { idDuAn = request.IdDuAn });
                }

            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Đã xảy ra lỗi: " + ex.Message;
            }

            ViewBag.IdNhanVien = idDuAn; // Đặt lại idNhanVien vào ViewBag

            return View(request); // Trả về lại form nếu có lỗi
        }


        //Delete
        [HttpPost]
        public async Task<IActionResult> DeleteLeader(int idDuAn, int idBaoCao)
        {
            try
            {
                // Thực hiện việc xóa bằng API hoặc trong database
                var response = await _httpClient.DeleteAsync($"{_httpClient.BaseAddress}/BaoCao/{idDuAn}/baocaos/{idBaoCao}");

                if (response.IsSuccessStatusCode)
                {
                    //return Json(new { success = true });
                    return RedirectToAction("Index", new { idDuAn, idBaoCao });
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
    }
    }
