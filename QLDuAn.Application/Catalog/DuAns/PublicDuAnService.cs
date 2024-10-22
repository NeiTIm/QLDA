using Microsoft.EntityFrameworkCore;
using QLDuAnSolution.Data.EF;
using QLDuAnSolution.Data.Entities;
using QLDuASolution.ViewModels.Catalog.Common;
using QLDuASolution.ViewModels.Catalog.DuAns;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace QLDuAnSolution.Application.Catalog.DuAns
{
    public class PublicDuAnService : IPublicDuAnService
    {
        private readonly QLDuAnDBContext _context;

        public PublicDuAnService(QLDuAnDBContext context)
        {
            _context = context;
        }

        // Thực hiện phương thức GetAll
        public async Task<List<DuAnViewModel>> GetAll()
        {
            var query = from p in _context.DuAns
                        select new { p };

            var data = await query
                .Select(x => new DuAnViewModel()
                {
                    IdDuAn = x.p.IdDuAn,
                    TenDuAn = x.p.TenDuAn,
                    TrangThai = x.p.TrangThai,
                    ThoiHan = x.p.ThoiHan,
                    // Đếm tổng số nhân viên của tất cả nhóm phát triển trong dự án
                    SoLuongNhanVien = x.p.nhomPhatTriens
                                        .SelectMany(nhom => nhom.nhanViens)
                                        .Count(), // Sử dụng SelectMany để lấy tất cả nhân viên từ các nhóm
                    TenCongNghe = x.p.TenCongNghe,
                    PhienBan = x.p.PhienBan,
                })
                .ToListAsync();

            return data;
        }

        // Thực hiện phương thức GetAllByIdDuAn
        public async Task<PagedResult<DuAnViewModel>> GetAllByIdDuAn(GetPublicDuAnPagingRequest request)
        {
            var query = from p in _context.DuAns
                        select new { p };

            int totalRow = await query.CountAsync();

            var data = await query.Skip((request.PageIndex - 1) * request.PageSize)
                                  .Take(request.PageSize)
                                  .Select(x => new DuAnViewModel()
                                  {
                                      IdDuAn = x.p.IdDuAn,
                                      TenDuAn = x.p.TenDuAn,
                                      TrangThai = x.p.TrangThai,
                                      ThoiHan = x.p.ThoiHan,
                                      SoLuongNhanVien = x.p.SoLuongNhanVien,
                                      TenCongNghe = x.p.TenCongNghe,
                                      PhienBan = x.p.PhienBan,
                                  })
                                  .ToListAsync();

            var pagedResult = new PagedResult<DuAnViewModel>()
            {
                TotalRecord = totalRow,
                Items = data
            };

            return pagedResult;
        }
    }
}
