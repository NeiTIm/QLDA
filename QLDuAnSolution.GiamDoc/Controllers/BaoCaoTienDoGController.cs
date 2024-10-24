using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

using QLDuASolution.ViewModels.Catalog.BaoCao;
using QLDuASolution.ViewModels.Catalog.BaoCaoTienDo;
using System.Globalization;

namespace QLDuAnSolution.GiamDoc.Controllers
{
    public class BaoCaoTienDoGController : Controller
    {
        Uri baseAddress = new Uri("https://localhost:7186/api");
        private readonly HttpClient _httpClient;
        //private readonly BaoCaoTienDoService _baoCaoTienDoService;

        public BaoCaoTienDoGController()
        {
            _httpClient = new HttpClient();
            _httpClient.BaseAddress = baseAddress;
            //_httpClient = new HttpClient();
            //_httpClient.BaseAddress = new Uri("https://localhost:7186/api");
        }

        [HttpGet]
        public async Task<IActionResult> IndexAdmin(int idDuAn)
        {
            if (idDuAn == 0) // kiểm tra idDuAn có hợp lệ
            {
                return BadRequest("Invalid DuAn ID. " + idDuAn);
            }
            List<BaoCaoTienDoViewModel> baoCaoTienDoViewModels = new List<BaoCaoTienDoViewModel>();
            try
            {
                // Gọi API với idDuAn
                HttpResponseMessage httpResponse = await _httpClient.GetAsync(_httpClient.BaseAddress + $"/BaoCaoTienDo/DuAn/" + idDuAn + "/BaoCaoTienDo");
                //var httpResponse = await _httpClient.GetAsync($"/BaoCaoTienDo/DuAn/{idDuAn}/BaoCaoTienDo");
                //var baoCaoTienDos = _baoCaoTienDoService.GetBaoCaoTienDoByIdDuAn(idDuAn);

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

            ViewBag.IdDuAn = idDuAn;

            //ViewBag.ReportCount = baoCaoTienDoViewModels.Count;

            return View(baoCaoTienDoViewModels);
        }

        [HttpGet]
        public async Task<IActionResult> DownloadFileAdmin(DateTime tgNop)
        {
            string originalDateTime = tgNop.ToString();
            DateTime parsedDate = DateTime.ParseExact(originalDateTime, "dd/MM/yyyy hh:mm:ss tt", new System.Globalization.CultureInfo("vi-VN"));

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


        //public IActionResult Index()
        //{
        //    return View();
        //}
    }
}
