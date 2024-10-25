using Microsoft.EntityFrameworkCore;
using QLDuAnSolution.Data.EF;
using QLDuAnSolution.Data.Entities;
using QLDuAnSolution.Utilities.Exeptions;
using QLDuASolution.ViewModels.Catalog.CongViecs;
using QLDuASolution.ViewModels.Catalog.GiaDoans;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QLDuAnSolution.Application.Catalog.CongViec
{
    public class CongViecService : ICongViecService
    {
        private readonly QLDuAnDBContext _context;
        private readonly ICongViecService _congViecService;

        public CongViecService(QLDuAnDBContext context)
        {
            _context = context;
           
        }
        public async Task<int> Create(CongViecCreateRequest request)
        {
            // Kiểm tra xem giai đoạn có tồn tại hay không
            var giaiDoan = await _context.GiaiDoans.FindAsync(request.IdGiaiDoan);
            if (giaiDoan == null)
            {
                // Nếu không tìm thấy giai đoạn, trả về 0 hoặc thông báo lỗi
                return 0; // Bạn có thể thay đổi giá trị này để phù hợp với logic của bạn
            }

            // Tạo đối tượng CongViec mới và gán thông tin từ request
            var congViec = new QLDuAnSolution.Data.Entities.CongViec
            {
                TenCongViec = request.TenCongViec,
                NgayBDCV = request.NgayBDCV,
                NgayKTCV = request.NgayKTCV,
                MoTa = request.MoTa,
                TrangThai = request.TrangThai,
                IdGiaiDoan = request.IdGiaiDoan 
            };

            // Thêm đối tượng CongViec vào context
            _context.CongViecs.Add(congViec);

            // Lưu thay đổi vào cơ sở dữ liệu
            var result = await _context.SaveChangesAsync();

            // Trả về ID của công việc mới được tạo nếu lưu thành công
            return result > 0 ? congViec.IdCongViec : 0;
        }



        public async Task<int> Delete(int IdCongViec)
        {
            var congViec = await _context.CongViecs
                  .FirstOrDefaultAsync(d => d.IdCongViec == IdCongViec);

            if (congViec == null)
                throw new DuAnExeption($"Cannot find a duan with id: {IdCongViec}");

            _context.CongViecs.Remove(congViec);    
            return await _context.SaveChangesAsync();
        }


        public async Task<List<CongViecViewModel>> GetAll()
        {
      
            var congViecs = await _context.CongViecs
                                          .Include(d => d.GiaiDoan)  
                                          .ToListAsync();  

          
            var result = congViecs.Select(g => new CongViecViewModel
            {
                IdCongViec = g.IdCongViec,
                TenCongViec = g.TenCongViec,
                TrangThai = g.TrangThai,
                NgayBDCV = g.NgayBDCV,
                NgayKTCV = g.NgayKTCV,
                MoTa = g.MoTa
            }).ToList();

            
            return result;
        }


        public async Task<CongViecViewModel> GetById(int IdCongViec)
        {
            var congviec = await _context.CongViecs
                   .Include(g => g.GiaiDoan)
                   .FirstOrDefaultAsync(g => g.IdCongViec == IdCongViec);
            if (congviec == null) return null;

            return new CongViecViewModel
            {
                IdCongViec = congviec.IdCongViec,
                TenCongViec = congviec.TenCongViec,
                TrangThai = congviec.TrangThai,
                NgayBDCV = congviec.NgayBDCV,
                NgayKTCV = congviec.NgayKTCV,
                MoTa = congviec.MoTa

            };
        }
        public async Task<CongViecViewModel> GetByIdCongViec(int IdCongViec)
        {
            var congviec = await _context.CongViecs
                   .FirstOrDefaultAsync(g => g.IdCongViec == IdCongViec);
            if (congviec == null) return null;

            return new CongViecViewModel
            {
                IdCongViec = congviec.IdCongViec,
                TenCongViec = congviec.TenCongViec,
                TrangThai = congviec.TrangThai,
                NgayBDCV = congviec.NgayBDCV,
                NgayKTCV = congviec.NgayKTCV,
                MoTa = congviec.MoTa,
                IdGiaiDoan=congviec.IdGiaiDoan,
            };
        }

        public async Task<List<CongViecViewModel>> GetByIdGiaiDoan(int IdGiaiDoan)
        {
            var giaiDoan = await _context.GiaiDoans
                .Include(g => g.CongViecs) // Bao gồm các công việc thuộc giai đoạn
                .Where(g => g.IdGiaiDoan == IdGiaiDoan) // Lọc theo IdGiaiDoan
                .FirstOrDefaultAsync();

            if (giaiDoan == null) return null;

            // Lấy danh sách mã công việc đã được phân công cho giai đoạn này
            var assignedWorkIds = await _context.PhanCongCongViecs
                .Where(pc => pc.CongViecId != null) // Lọc ra những công việc có ID không null
                .Select(pc => pc.CongViecId)
                .Distinct()
                .ToListAsync();

            // Chuyển đổi các công việc thành danh sách ViewModel
            var congViecViewModels = giaiDoan.CongViecs.Select(cv => new CongViecViewModel
            {
                IdCongViec = cv.IdCongViec,
                TenCongViec = cv.TenCongViec,
                TrangThai = cv.TrangThai,
                NgayBDCV = cv.NgayBDCV,
                NgayKTCV = cv.NgayKTCV,
                MoTa = cv.MoTa,
                IdGiaiDoan = cv.IdGiaiDoan,
                IsAssigned = assignedWorkIds.Contains(cv.IdCongViec) // Kiểm tra xem công việc có trong danh sách đã phân công không
            }).ToList();

            return congViecViewModels;
        }



        public async Task<List<CongViecViewModel>> GetByIdNhanVien(int IdNhanVien)
        {
            // Lấy danh sách phân công công việc của nhân viên
            var phanCongCongViecs = await _context.PhanCongCongViecs
                .Include(pc => pc.CongViec)           // Bao gồm các công việc liên quan
                .Where(pc => pc.IdNV_ThanhVien == IdNhanVien) // Lọc theo IdNhanVien để lấy đúng công việc thuộc về nhân viên đó
                .ToListAsync();

            if (phanCongCongViecs == null || !phanCongCongViecs.Any())
                return null;

            // Chuyển đổi các công việc thành danh sách ViewModel
            var congViecViewModels = phanCongCongViecs.Select(pc => new CongViecViewModel
            {
                IdCongViec = pc.CongViec.IdCongViec,
                TenCongViec = pc.CongViec.TenCongViec,
                TrangThai = pc.CongViec.TrangThai,
                NgayBDCV = pc.CongViec.NgayBDCV,
                NgayKTCV = pc.CongViec.NgayKTCV,
                MoTa = pc.CongViec.MoTa,
                IdGiaiDoan = pc.CongViec.IdGiaiDoan
            }).ToList();

            return congViecViewModels;
        }



        public async Task<int> Update(CongViecUpdateRequest request)
        {
            // Retrieve the GiaiDoan entity based on the provided ID
            var congviec = await _context.CongViecs
                                          .Include(d => d.GiaiDoan) 
                                          .FirstOrDefaultAsync(d => d.IdCongViec == request.IdCongViec);

            // If the entity is not found, throw a custom exception with the correct ID in the message
            if (congviec == null)
                throw new DuAnExeption($"Cannot find a giai giaidoan with id: {request.IdCongViec}");


            congviec.TenCongViec = request.TenCongViec;
            congviec.TrangThai = request.TrangThai;
            congviec.NgayBDCV = request.NgayBDCV;
            congviec.NgayKTCV = request.NgayKTCV;
            congviec.MoTa = request.MoTa;
  
            // Save changes to the database
            var result = await _context.SaveChangesAsync();

            // Return the number of affected rows. If greater than 0, return the updated ID; otherwise, return 0
            return result > 0 ? congviec.IdCongViec : 0;
        }
    }
}
