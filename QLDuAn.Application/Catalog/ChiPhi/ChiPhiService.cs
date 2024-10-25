using Microsoft.EntityFrameworkCore;
using QLDuAnSolution.Application.Catalog.GiaiDoan;
using QLDuAnSolution.Data.EF;
using QLDuAnSolution.Data.Entities;
using QLDuAnSolution.Utilities.Exeptions;
using QLDuASolution.ViewModels.Catalog.ChiPhis;
using QLDuASolution.ViewModels.Catalog.GiaDoans;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QLDuAnSolution.Application.Catalog.ChiPhi
{
    public class ChiPhiService : IChiPhiService
    {
        private readonly QLDuAnDBContext _context;
        private readonly IChiPhiService _service;
        public ChiPhiService(QLDuAnDBContext context)
        {
            _context = context;
        }

        public async Task<int> Create(ChiPhiCreateRequest request)
        {
            // Kiểm tra xem dự án có tồn tại hay không
            var duan = await _context.DuAns.FindAsync(request.IdDuAn);
            if (duan == null)
            {
                // Nếu không tìm thấy dự án, trả về 0 hoặc thông báo lỗi
                return 0; // Bạn có thể thay đổi giá trị này để phù hợp với logic của bạn
            }

            // Tạo đối tượng ChiPhi mới và gán thông tin từ request
            var chiphi = new QLDuAnSolution.Data.Entities.ChiPhi
            {
                SoTienDuAn = request.SoTienDuAn,
                NgayGioCapNhat = request.NgayGioCapNhat,
                MaDuAn = request.IdDuAn // Gán dự án mà chi phí thuộc về
            };

            try
            {
                // Thêm đối tượng ChiPhi vào context
                _context.ChiPhis.Add(chiphi);

                // Lưu thay đổi vào cơ sở dữ liệu
                var result = await _context.SaveChangesAsync();

                // Kiểm tra và trả về Id của ChiPhi mới được tạo nếu lưu thành công
                if (result > 0)
                {
                    // Kiểm tra nếu IdChiPhi đã được tạo thành công
                    return chiphi.IdChiPhi;
                }
                else
                {
                    // Nếu không có hàng nào bị ảnh hưởng, log lỗi để debug
                    throw new Exception("SaveChangesAsync failed: No rows were affected.");
                }
            }
            catch (Exception ex)
            {
                // Log lỗi cho quá trình tạo mới
                Console.WriteLine($"Error creating ChiPhi: {ex.Message}");
                return 0; // Trả về 0 để biểu thị việc tạo thất bại
            }
        }


        public async Task<List<ChiPhiViewModel>> GetByIdDuAn(int IdDuAn)
        {
            // Find the project with IdDuAn and include the list of costs
            var duan = await _context.DuAns
                .Include(c => c.chiPhis) // Include the costs associated with the project
                .FirstOrDefaultAsync(c => c.IdDuAn == IdDuAn);

            // If the project is not found, return null
            if (duan == null) return null;

            // Convert the costs to a list of ViewModel
            var chiPhisViewModel = duan.chiPhis.Select(c => new ChiPhiViewModel
            {
                IdChiPhi = c.IdChiPhi,         // Assign IdChiPhi
                SoTienDuAn = c.SoTienDuAn,     // Assign Amount for the project
                NgayGioCapNhat = c.NgayGioCapNhat, // Assign Update Date
                MaDuAn = c.MaDuAn,
            }).ToList();

            return chiPhisViewModel;
        }

        public async Task<int> Delete(int IdChiPhi)
        {
            var chiphi = await _context.ChiPhis
                  .Include(g => g.DuAn).
                  FirstOrDefaultAsync(d => d.IdChiPhi == IdChiPhi);
            if (chiphi == null)
                throw new DuAnExeption($"Cannot find a duan with id: {IdChiPhi}");



            _context.ChiPhis.Remove(chiphi);
            return await _context.SaveChangesAsync();
        }

        public async Task<List<ChiPhiViewModel>> GetAll()
        {
            var chiPhis = await _context.ChiPhis
                                          .Include(d => d.DuAn)
                                          .ToListAsync();


            var result = chiPhis.Select(g => new ChiPhiViewModel
            {
                IdChiPhi = g.IdChiPhi,
                SoTienDuAn = g.SoTienDuAn,
                NgayGioCapNhat = g.NgayGioCapNhat,
                MaDuAn = g.MaDuAn,

            }).ToList();

            return result;
        }

        public async Task<ChiPhiViewModel> GetById(int IdChiPhi)
        {
            var chiPhi = await _context.ChiPhis
                   .Include(g => g.DuAn)
                   .FirstOrDefaultAsync(g => g.IdChiPhi == IdChiPhi);
            if (chiPhi == null) return null;

            return new ChiPhiViewModel
            {
                IdChiPhi = chiPhi.IdChiPhi,
                SoTienDuAn = chiPhi.SoTienDuAn,
                NgayGioCapNhat = chiPhi.NgayGioCapNhat,
                MaDuAn = chiPhi.MaDuAn,


            };
        }

        public async Task<int> Update(ChiPhiUpdateRequest request)
        {
            // Retrieve the GiaiDoan entity based on the provided ID
            var chiphi = await _context.ChiPhis
                                          .Include(d => d.DuAn) // Including related 'CongViecs' if needed
                                          .FirstOrDefaultAsync(d => d.IdChiPhi == request.IdChiPhi);

            // If the entity is not found, throw a custom exception with the correct ID in the message
            if (chiphi == null)
                throw new DuAnExeption($"Cannot find a giai giaidoan with id: {request.IdChiPhi}");

            // Update the properties of the entity with the data from the request
            chiphi.SoTienDuAn = request.SoTienDuAn;
            chiphi.NgayGioCapNhat = request.NgayGioCapNhat;


            // Save changes to the database
            var result = await _context.SaveChangesAsync();

            // Return the number of affected rows. If greater than 0, return the updated ID; otherwise, return 0
            return result > 0 ? chiphi.IdChiPhi : 0;

        }
        public async Task<decimal> GetTongChiPhiByDuAnId(int idDuAn)
        {
            // Kiểm tra dự án có tồn tại hay không
            var duAn = await _context.DuAns.FindAsync(idDuAn);
            if (duAn == null)
            {
                throw new DuAnExeption($"Cannot find a duan with id: {idDuAn}");
            }

            // Tính tổng chi phí cho dự án có IdDuAn
            var tongChiPhi = await _context.ChiPhis
                .Where(cp => cp.MaDuAn == idDuAn)
                .SumAsync(cp => cp.SoTienDuAn);

            return tongChiPhi;
        }
        public async Task<List<ThayDoiChiPhiViewModel>> ThongKeThayDoiChiPhiAsync()
        {
            var result = await _context.ChiPhis
                                       .GroupBy(cp => cp.MaDuAn)
                                       .Select(g => new ThayDoiChiPhiViewModel
                                       {
                                           MaDuAn = g.Key,
                                           SoLanThayDoi = g.Count() // Đếm số lần thay đổi chi phí
                                       })
                                       .ToListAsync();

            return result;
        }

    }
}