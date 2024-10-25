using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
//using QLDuAnSolution.Application.Catalog.BaoCaoo;

using QLDuASolution.ViewModels.Catalog.BaoCao;

using System.Text;

namespace QLDuAnSolution.GiamDoc.Controllers
{
    public class BaoCaooGController : Controller
    {
        //private readonly IBaoCaooService _baoCaooService;
        Uri baseAddress = new Uri("https://localhost:7186/api");
        private readonly HttpClient _httpClient;

        public BaoCaooGController()
        {
            _httpClient = new HttpClient();
            _httpClient.BaseAddress = baseAddress;
        }


        [HttpGet]
        public async Task<IActionResult> Index(int idDuAn)
        {
            if (idDuAn == 0) // kiểm tra idDuAn có hợp lệ
            {
                return BadRequest("Invalid DuAn ID. " + idDuAn);
            }
            List<BaoCaoViewModel> baoCaoViewModels = new List<BaoCaoViewModel>();
            try
            {
                // Gọi API với idDuAn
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

            // Kiểm tra số lượng báo cáo nhận được
            ViewBag.ReportCount = baoCaoViewModels.Count;

            // Truyền dữ liệu vào View
            return View(baoCaoViewModels);
        }

        [HttpGet]
        public async Task<IActionResult> Details(int idBaoCao)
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
        public async Task<IActionResult> DownloadFile(int id)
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
        public async Task<IActionResult> Update(int idBaoCao)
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

            // Trả về view với thông tin báo cáo để chỉnh sửa
            return View(baoCaoViewModel);
        }
        [HttpPost]
        public async Task<IActionResult> Update(BaoCaoViewModel baoCaoViewModel, IFormFile fileBaoCaos, int idDuAn)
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
                    return RedirectToAction("Index", new { idDuAn = baoCaoViewModel.IdDuAn });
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


    }
}
