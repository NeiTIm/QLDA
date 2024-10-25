using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using QLDuAnSolution.Application.Catalog.NhanVien;
using QLDuAnSolution.Data.EF;
using QLDuAnSolution.Data.Entities;
using QLDuASolution.ViewModels.Catalog.DuAns;
using QLDuASolution.ViewModels.Catalog.NhanVien;
using QLDuASolution.ViewModels.System.User; // Đảm bảo sử dụng lớp LoginRequest từ đây
using System.Net.Http;
using System.Threading.Tasks;

namespace QLDuAnSolution.WebApp.Controllers
{
    public class AccountController : Controller
    {
        private readonly HttpClient _httpClient;

        private readonly QLDuAnDBContext _context; // DbContext để truy cập dữ liệu
        private readonly INhanVienService _nhanVienService;

        public AccountController(QLDuAnDBContext context, HttpClient httpClient, INhanVienService nhanVienService)
        {
            _context = context;
            _httpClient = httpClient;
            _nhanVienService = nhanVienService;
        }


 

        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(LoginRequest request) // Sử dụng lớp LoginRequest từ ViewModels
        {
            if (!ModelState.IsValid)
                return View(request);

            // Kiểm tra thông tin người dùng trong cơ sở dữ liệu
            var user = await _context.TaiKhoans
                .FirstOrDefaultAsync(u => u.Email == request.UserName && u.MatKhau == request.Password);

            if (user == null)
            {
                ModelState.AddModelError("", "Tên đăng nhập hoặc mật khẩu không đúng.");
                return View(request);
            }
            // Đăng nhập thành công
            HttpContext.Session.SetString("UserName", user.Email); // Lưu tên người dùng vào session
            HttpContext.Session.SetInt32("UserRole", user.PhanQuyen); // Lưu quyền của người dùng vào session
            HttpContext.Session.SetInt32("IdTaiKhoan", user.IdTaiKhoan); // Lưu Id tài khoản vào session


            // Chuyển hướng dựa trên quyền người dùng
            // Chuyển hướng dựa trên quyền người dùng
            if (user.PhanQuyen == 1) // Admin
            {
                return Redirect($"https://localhost:7257?IdTaiKhoan={user.IdTaiKhoan}"); // URL của trang admin bên ngoài // Trang admin
            }
            else if (user.PhanQuyen == 2) // Trưởng nhóm
            {
                return RedirectToAction("Index", "Project"); // Trang trưởng nhóm
            }
            else if (user.PhanQuyen == 3) // Nhân viên
            {
                return Redirect($"https://localhost:7005?IdTaiKhoan={user.IdTaiKhoan}");
            }
            else if (user.PhanQuyen == 4) // Giám đốc
            {
                return Redirect($"https://localhost:7051?IdTaiKhoan={user.IdTaiKhoan}");
            }
            return View(request);
        }

            public async Task<IActionResult> Profile()
        {
            // Lấy IdTaiKhoan từ session
            var IdTaiKhoan = HttpContext.Session.GetInt32("IdTaiKhoan");
            if (IdTaiKhoan == null)
            {
                return RedirectToAction("Login");
            }

            // Lấy IdNhanVien từ cơ sở dữ liệu dựa trên IdTaiKhoan
            var nhanVien = await _context.NhanViens.FirstOrDefaultAsync(nv => nv.IdTaiKhoan == IdTaiKhoan);

            if (nhanVien == null)
            {
                return StatusCode(StatusCodes.Status404NotFound, "Không tìm thấy nhân viên tương ứng.");
            }

            // Gọi API để lấy thông tin nhân viên dựa trên IdNhanVien
            var response = await _httpClient.GetAsync($"https://localhost:7186/api/NhanVien/{IdTaiKhoan}/nhanvien/{nhanVien.IdNhanVien}");

            if (!response.IsSuccessStatusCode)
            {
                var errorContent = await response.Content.ReadAsStringAsync(); // Đọc nội dung lỗi nếu có
                return StatusCode(StatusCodes.Status500InternalServerError, $"Lỗi khi lấy thông tin nhân viên: {errorContent}");
            }

            // Đọc và chuyển đổi thông tin nhân viên
            var nhanVienViewModel = await response.Content.ReadFromJsonAsync<NhanVienViewModel>();
            if (nhanVienViewModel == null)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, "Không thể chuyển đổi thông tin nhân viên.");
            }

            // Hiển thị view cùng với thông tin nhân viên
            return View(nhanVienViewModel);
        }


        [HttpGet]
        public async Task<IActionResult> UpdateProfile(int IdNhanVien)
        {
            var nhanVien = await _context.NhanViens.FirstOrDefaultAsync(nv => nv.IdNhanVien == IdNhanVien);

            if (nhanVien == null)
            {
                return StatusCode(StatusCodes.Status404NotFound, "Không tìm thấy nhân viên.");
            }

            var nhanVienUpdateRequest = new NhanVienUpdateRequest
            {
                IdNhanVien = nhanVien.IdNhanVien,
                HoTenNV = nhanVien.HoTenNV,
                NgaySinh = nhanVien.NgaySinh,
                NgayGiaNhap = nhanVien.NgayGiaNhap,
                VaiTro = nhanVien.VaiTro,
                SoNamKinhNghiem = nhanVien.SoNamKinhNghiem,
                IdNhomPhatTrien = nhanVien.IdNhomPhatTrien ??0
            };

            return View(nhanVienUpdateRequest);
        }

        [HttpPost]
        public async Task<IActionResult> UpdateProfile(NhanVienUpdateRequest model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var nhanVien = await _context.NhanViens.FirstOrDefaultAsync(nv => nv.IdNhanVien == model.IdNhanVien);

            if (nhanVien == null)
            {
                return StatusCode(StatusCodes.Status404NotFound, "Không tìm thấy nhân viên.");
            }

            // Cập nhật thông tin nhân viên
            nhanVien.HoTenNV = model.HoTenNV;
            nhanVien.NgaySinh = model.NgaySinh;
            nhanVien.NgayGiaNhap = model.NgayGiaNhap;
            nhanVien.VaiTro = model.VaiTro;
            nhanVien.SoNamKinhNghiem = model.SoNamKinhNghiem;
            nhanVien.IdNhomPhatTrien = model.IdNhomPhatTrien;

            await _context.SaveChangesAsync();

            return RedirectToAction("Profile");
        }


        public IActionResult Logout()
        {
            // Xóa toàn bộ dữ liệu phiên (session) để đăng xuất người dùng
            HttpContext.Session.Clear();

            return RedirectToAction("Login", "Account");
        }
    }
}
