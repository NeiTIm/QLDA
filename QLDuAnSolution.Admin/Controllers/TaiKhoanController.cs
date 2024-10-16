
    using Microsoft.AspNetCore.Mvc;
    using Newtonsoft.Json;
using QLDuASolution.ViewModels.Catalog.NhanVien;
using QLDuASolution.ViewModels.Catalog.TaiKhoan;
using System.Text;


    namespace QLDASolution.AdminApp.Controllers
    {
        public class TaiKhoanController : Controller
        {
            Uri baseAddress = new Uri("https://localhost:7186/api/User");

            private readonly HttpClient _client;
            public TaiKhoanController()
            {
                _client = new HttpClient();

                _client.BaseAddress = baseAddress;
            }
            [HttpGet]
            public IActionResult Index()
            {
                List<TaiKhoanViewModel> taiKhoan = new List<TaiKhoanViewModel>();

                // HttpResponseMessage response = _client.GetAsync(_client.BaseAddress+"/User/Get").Result; 
                //HttpResponseMessage response = _client.GetAsync("/User").Result;
                HttpResponseMessage response = _client.GetAsync("/api/User").Result;
                if (response.IsSuccessStatusCode)
                {
                    string data = response.Content.ReadAsStringAsync().Result;
                    taiKhoan = JsonConvert.DeserializeObject<List<TaiKhoanViewModel>>(data);
                }
                return View(taiKhoan);
            }
            [HttpGet]
            public IActionResult Create()
            {
                return View();
            }
            [HttpPost]
            public async Task<IActionResult> Create(TaiKhoanCreateService model)
            {
                if (!ModelState.IsValid)
                {
                    TempData["ErrorMessage"] = "Model data is invalid";
                    return View(model);
                }

                // Chuyển đổi model thành JSON
                var json = JsonConvert.SerializeObject(model);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

            
                HttpResponseMessage response = await _client.PostAsync("/api/User", content); // Đúng với API Create trong UserController

                if (response.IsSuccessStatusCode)
                {
                    return RedirectToAction("Index"); // Chuyển hướng về danh sách nếu thành công
                }

                TempData["ErrorMessage"] = "Unable to create TaiKhoan.";
                return View(model);
            }

            [HttpGet]
            public async Task<IActionResult> Edit(int id)
            {
                TaiKhoanViewModel taiKhoan = null;

                // Gọi API để lấy thông tin tài khoản theo ID
                HttpResponseMessage response = await _client.GetAsync($"/api/User/{id}");
                if (response.IsSuccessStatusCode)
                {
                    string data = await response.Content.ReadAsStringAsync();
                    taiKhoan = JsonConvert.DeserializeObject<TaiKhoanViewModel>(data);
                }

                if (taiKhoan == null)
                {
                    TempData["ErrorMessage"] = "TaiKhoan not found.";
                    return RedirectToAction("Index"); // Chuyển hướng về trang danh sách nếu không tìm thấy tài khoản
                }

                return View(taiKhoan); // Trả về view với thông tin tài khoản để chỉnh sửa
            }

          
            [HttpPost]
            public async Task<IActionResult> Edit(TaiKhoanViewModel model)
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
                HttpResponseMessage response = await _client.PutAsync($"/api/User/{model.IdTaiKhoan}", content);

                if (response.IsSuccessStatusCode)
                {
                    return RedirectToAction("Index"); // Chuyển hướng về danh sách nếu cập nhật thành công
                }

                TempData["ErrorMessage"] = "Unable to update TaiKhoan.";
                return View(model);
            }
            [HttpGet]
            public async Task<IActionResult> Details(int id)
            {
                TaiKhoanViewModel taiKhoan = null;

                // Gọi API để lấy thông tin tài khoản theo ID
                HttpResponseMessage response = await _client.GetAsync($"/api/User/{id}");
                if (response.IsSuccessStatusCode)
                {
                    string data = await response.Content.ReadAsStringAsync();
                    taiKhoan = JsonConvert.DeserializeObject<TaiKhoanViewModel>(data);
                }

                if (taiKhoan == null)
                {
                    TempData["ErrorMessage"] = "TaiKhoan not found.";
                    return RedirectToAction("Index"); // Chuyển hướng về trang danh sách nếu không tìm thấy tài khoản
                }

                return View(taiKhoan); // Trả về view với thông tin tài khoản để chỉnh sửa
            }
        //[HttpGet]
        //public async Task<IActionResult> Delete(int id)
        //{
        //    TaiKhoanViewModel taiKhoan = null;

        //    // Gọi API để lấy thông tin tài khoản theo ID
        //    HttpResponseMessage response = await _client.GetAsync($"/api/User/{id}");
        //    if (response.IsSuccessStatusCode)
        //    {
        //        string data = await response.Content.ReadAsStringAsync();
        //        taiKhoan = JsonConvert.DeserializeObject<TaiKhoanViewModel>(data);
        //    }

        //    if (taiKhoan == null)
        //    {
        //        TempData["ErrorMessage"] = "TaiKhoan not found.";
        //        return RedirectToAction("Index"); // Chuyển hướng về trang danh sách nếu không tìm thấy tài khoản
        //    }

        //    return View(taiKhoan); // Trả về view với thông tin tài khoản để chỉnh sửa
        //}
        public async Task<IActionResult> Delete(int id)
        {
            TaiKhoanViewModel taiKhoan = null;

            // Gọi API để lấy thông tin tài khoản theo ID
            HttpResponseMessage response = await _client.GetAsync($"/api/User/{id}");
            if (response.IsSuccessStatusCode)
            {
                string data = await response.Content.ReadAsStringAsync();
                taiKhoan = JsonConvert.DeserializeObject<TaiKhoanViewModel>(data);
            }

            if (taiKhoan == null)
            {
                TempData["ErrorMessage"] = "Không tìm thấy tài khoản.";
                return RedirectToAction("Index");
            }

            return View(taiKhoan); // Trả về view với thông tin tài khoản để hiển thị xác nhận xóa
        }


        [HttpPost, ActionName("Delete")]
            public IActionResult DeleteConfirmed(int id)
            {
                try
                {
                    // Gọi API để xóa tài khoản bằng cách sử dụng ID đã cho
                    HttpResponseMessage response = _client.DeleteAsync($"/api/User/{id}").Result; // Thêm dấu "/" trước {id}

                    if (response.IsSuccessStatusCode)
                    {
                        // Nếu xóa thành công, chuyển hướng về danh sách tài khoản
                        TempData["successMessage"] = "Tài khoản đã được xóa thành công."; // Thêm thông báo thành công
                        return RedirectToAction("Index");
                    }
                    else
                    {
                        // Nếu xóa không thành công, thêm thông báo lỗi
                        TempData["errorMessage"] = "Không thể xóa tài khoản.";
                    }
                }
                catch (Exception ex)
                {
                    // Xử lý lỗi
                    TempData["errorMessage"] = $"Có lỗi xảy ra: {ex.Message}";
                }

                return View(); // Trả về view nếu có lỗi hoặc không thành công
            }
          [HttpGet]
            public IActionResult CreateTaiKhoan(int id)
            {
                ViewBag.IdTaiKhoan = id;
                return View();
            }

            [HttpGet]
            public async Task<IActionResult> NhanVienThuocTK(int id)
            {
                NhanVienViewModel taiKhoan = null;

                // Gọi API để lấy thông tin tài khoản theo ID
                HttpResponseMessage response = await _client.GetAsync($"/api/NhanVien/{id}/nhanviencotaikhoan");
                if (response.IsSuccessStatusCode)
                {
                    string data = await response.Content.ReadAsStringAsync();
                    taiKhoan = JsonConvert.DeserializeObject<NhanVienViewModel>(data);
                }

                if (taiKhoan == null)
                {
                    TempData["ErrorMessage"] = "TaiKhoan not found.";
                    return RedirectToAction("Index"); // Chuyển hướng về trang danh sách nếu không tìm thấy tài khoản
                }

                return View(taiKhoan); // Trả về view với thông tin tài khoản để chỉnh sửa
            }
            






    }
}

