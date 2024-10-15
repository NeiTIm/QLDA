using Azure.Core;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using QLDuAnSolution.Application.Catalog.CongViec;
using QLDuAnSolution.Data.EF;
using QLDuASolution.ViewModels.Catalog.CongViecs;
using QLDuASolution.ViewModels.Catalog.PhanCongCongViec;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QLDuAnSolution.Application.Catalog.PhanCongCongViec
{
    public class PhanCongCongViecService:IPhanCongCongViecService
    {
        private readonly QLDuAnDBContext _context;
        private readonly ICongViecService _congViecService;

        public PhanCongCongViecService(QLDuAnDBContext context)
        {
            _context = context;

        }

        public async Task Create(PhanCongCongViecCreateRequest request)
        {
            // Kiểm tra dữ liệu đầu vào
            if (request == null)
            {
                throw new ArgumentNullException(nameof(request), "Request cannot be null");
            }

            // Kiểm tra điều kiện đầu vào
            if (request.CongViecId <= 0 || request.IdNV_Leader <= 0 || request.IdNV_ThanhVien <= 0)
            {
                throw new ArgumentException("Invalid input parameters");
            }

            var phanCong = new QLDuAnSolution.Data.Entities.PhanCongCongViec
            {
                CongViecId = request.CongViecId,
                IdNV_Leader = request.IdNV_Leader,
                IdNV_ThanhVien = request.IdNV_ThanhVien,
                NgayPhanCong = DateTime.Now
            };

            try
            {
                _context.PhanCongCongViecs.Add(phanCong);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException ex)
            {
                // Log the error message
                Console.WriteLine($"An error occurred: {ex.Message}");
                throw new Exception("Database error occurred while saving changes.", ex);
            }
        }


        public Task<int> Delete(int Id)
        {
            throw new NotImplementedException();
        }

        public Task<List<PhanCongCongViecViewModel>> GetAll()
        {
            throw new NotImplementedException();
        }

        public async Task<PhanCongCongViecViewModel> GetByIdPhanCongCongViec(int IdCongViec)
        {
            // Truy vấn công việc dựa trên IdCongViec
            var congviec = await _context.CongViecs
                .Include(c => c.phanCongViec) // Bao gồm thông tin phân công công việc
                .ThenInclude(pc => pc.NhanVien) // Bao gồm thông tin nhân viên trong phân công
                .FirstOrDefaultAsync(c => c.IdCongViec == IdCongViec);

            // Kiểm tra nếu không tìm thấy công việc
            if (congviec == null) return null;

            // Lấy thông tin phân công đầu tiên (nếu có nhiều phân công, bạn có thể điều chỉnh logic này)
            var phanCong = congviec.phanCongViec.FirstOrDefault();

            // Chuyển đổi đối tượng công việc sang PhanCongCongViecViewModel
            return new PhanCongCongViecViewModel
            {
                CongViecId = congviec.IdCongViec,
                IdNV_Leader = phanCong.IdNV_Leader, // Kiểm tra null trước khi truy cập
                IdNV_ThanhVien = phanCong.IdNV_ThanhVien, // Kiểm tra null trước khi truy cập
                NgayPhanCong = phanCong.NgayPhanCong // Kiểm tra null trước khi truy cập
            };
        }




        public Task<int> Update(PhanCongCongViecUpdateRequest request)
        {
            throw new NotImplementedException();
        }
    }
}
