using Microsoft.AspNetCore.Mvc;
using QLDuAnSolution.Data.EF;
using System.Net.Http;

namespace QLDuAnSolution.GiamDoc.Controllers
{
    public class ThongKeController : Controller
    {
        private readonly QLDuAnDBContext _context;
        public ThongKeController(QLDuAnDBContext context)
        {
            _context = context;
           
        }

        public IActionResult Index()
        {
            ViewBag.TotalAdmin = _context.TaiKhoans.Count(nd => nd.PhanQuyen == 1);
            ViewBag.TotalLeader = _context.TaiKhoans.Count(nd => nd.PhanQuyen == 2);
            ViewBag.TotalNhanVien = _context.TaiKhoans.Count(nd => nd.PhanQuyen == 3);
            ViewBag.TotalGiamDoc = _context.TaiKhoans.Count(nd => nd.PhanQuyen == 4);
            // 1. Tổng số dự án
            ViewBag.TotalProjects = _context.DuAns.Count();
            // 2. Tổng số báo cáo
            ViewBag.TotalReports = _context.BaoCaos.Count();
            // 3. Tổng số chi phí
            ViewBag.TotalCosts = _context.ChiPhis.Sum(cp => cp.SoTienDuAn);
            // 4. Tổng số nhân viên
            ViewBag.TotalEmployees = _context.NhanViens.Count();
            // 5. Tổng số công việc
            ViewBag.TotalTasks = _context.CongViecs.Count();
            // 6. Tổng số giai đoạn
            ViewBag.TotalPhases = _context.GiaiDoans.Count();
            // 7. Tổng số báo cáo tiến độ
            ViewBag.TotalProgressReports = _context.BaoCaoTienDos.Count();
            // 8. Tổng số nhóm phát triển
            ViewBag.TotalTeams = _context.NhomPhatTriens.Count();
            // Số lượng dự án đang chậm tiến độ
            ViewBag.DuAnChamTienDo = _context.DuAns
                .Count(d => d.ThoiHan < DateTime.Now && d.TrangThai != 1); // Giả sử trạng thái hoàn thành là 1
                                                                           // Lấy tên các dự án đang chậm tiến độ
            ViewBag.TenDuAnChamTienDo = _context.DuAns
                .Where(d => d.ThoiHan < DateTime.Now && d.TrangThai != 1) // Giả sử trạng thái hoàn thành là 1
                .Select(d => d.TenDuAn)
                .ToList();
            return View();
        }
    }
}
