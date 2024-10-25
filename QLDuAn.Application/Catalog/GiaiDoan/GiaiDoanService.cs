using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using QLDuAnSolution.Data.EF;
using QLDuAnSolution.Data.Entities;
using QLDuAnSolution.Utilities.Exeptions;
using QLDuASolution.ViewModels.Catalog.CongViecs;
using QLDuASolution.ViewModels.Catalog.DuAns;
using QLDuASolution.ViewModels.Catalog.GiaDoans;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;


namespace QLDuAnSolution.Application.Catalog.GiaiDoan
{
    public class GiaiDoanService : IGiaiDoanService
    {
        private readonly QLDuAnDBContext _context;
        private readonly IGiaiDoanService _service;
        public GiaiDoanService(QLDuAnDBContext context)
        {
            _context = context;
        }

        public async Task<int> Create(GiaiDoanCreateRequest request)
        {
            // Kiểm tra xem giai đoạn có tồn tại hay không
            var duan = await _context.DuAns.FindAsync(request.IdDuAn);
            if (duan == null)
            {
                // Nếu không tìm thấy giai đoạn, trả về 0 hoặc thông báo lỗi
                return 0; // Bạn có thể thay đổi giá trị này để phù hợp với logic của bạn
            }

            // Tạo đối tượng CongViec mới và gán thông tin từ request
            var giaidoan = new QLDuAnSolution.Data.Entities.GiaiDoan
            {
                TenGiaiDoan = request.TenGiaiDoan,
                Note = request.Note,
                NgayBatDau = request.NgayBatDau,
                NgayKetThuc = request.NgayKetThuc,
                TrangThai = request.TrangThai,
                MaDuAn = request.IdDuAn // Gán giai đoạn mà công việc thuộc về
            };

            // Thêm đối tượng CongViec vào context
            _context.GiaiDoans.Add(giaidoan);

            // Lưu thay đổi vào cơ sở dữ liệu
            var result = await _context.SaveChangesAsync();

            // Trả về ID của công việc mới được tạo nếu lưu thành công
            return result > 0 ? giaidoan.IdGiaiDoan : 0;
        }


        public async Task<int> Delete(int IdGiaiDoan)
        {
            var giaiDoan = await _context.GiaiDoans.FindAsync(IdGiaiDoan);

            if (giaiDoan == null)
                throw new DuAnExeption($"Cannot find a duan with id: {IdGiaiDoan}");

        

            _context.GiaiDoans.Remove(giaiDoan);
            return await _context.SaveChangesAsync();
        }

       

        public async Task<List<GiaiDoanViewModel>> GetAll()
        {
            // Fetch all GiaiDoan entities from the database
            var giaiDoans = await _context.GiaiDoans
                                          .Include(d => d.CongViecs)  // Include related entities (e.g., CongViecs) if needed
                                          .ToListAsync();  // Asynchronously fetch all entities

            // Map the GiaiDoan entities to GiaiDoanViewModel
            var result = giaiDoans.Select(g => new GiaiDoanViewModel
            {
                IdGiaiDoan = g.IdGiaiDoan,
                TenGiaiDoan = g.TenGiaiDoan,
                TrangThai = g.TrangThai,
                Note = g.Note,
                NgayBatDau = g.NgayBatDau,
                NgayKetThuc = g.NgayKetThuc
            }).ToList();

            // Return the mapped list of GiaiDoanViewModel
            return result;
        }


        public async Task<GiaiDoanUpdateRequest> GetById(int IdGiaiDoan)
        {
            var giaidoan = await _context.GiaiDoans
                .Include(g => g.DuAn)
                .FirstOrDefaultAsync(g => g.IdGiaiDoan == IdGiaiDoan);
            if (giaidoan == null) return null;

            return new GiaiDoanUpdateRequest
            {
                IdGiaiDoan = giaidoan.IdGiaiDoan,
                TenGiaiDoan = giaidoan.TenGiaiDoan,
                TrangThai = giaidoan.TrangThai,
                Note = giaidoan.Note,
                NgayBatDau = giaidoan.NgayBatDau,
                NgayKetThuc = giaidoan.NgayKetThuc,
                IdDuAn=giaidoan.MaDuAn,
              
            };
        }

        public async Task<List<GiaiDoanViewModel>> GetByIdDuAn(int IdDuAn)
        {
            // Tìm dự án với IdDuAn và bao gồm danh sách các giai đoạn
            var duan = await _context.DuAns
                .Include(g => g.giaiDoans) // Bao gồm các giai đoạn
                .FirstOrDefaultAsync(g => g.IdDuAn == IdDuAn);

            // Nếu không tìm thấy dự án
            if (duan == null) return null;

            // Chuyển đổi các giai đoạn thành danh sách ViewModel
            var giaiDoansViewModel = duan.giaiDoans.Select(g => new GiaiDoanViewModel
            {
                IdGiaiDoan = g.IdGiaiDoan,         // Gán IdGiaiDoan
                TenGiaiDoan = g.TenGiaiDoan,       // Gán Tên Giai Đoạn
                TrangThai = g.TrangThai,           // Gán Trạng Thái
                Note = g.Note,                     // Gán Note
                NgayBatDau = g.NgayBatDau,         // Gán Ngày Bắt Đầu
                NgayKetThuc = g.NgayKetThuc,       // Gán Ngày Kết Thúc
            }).ToList();

            return giaiDoansViewModel;
        }

        public async Task<GiaiDoanViewModel> GetByIdGiaiDoan(int IdGiaiDoan)
        {
            var duan = await _context.GiaiDoans
         
              .FirstOrDefaultAsync(d => d.IdGiaiDoan == IdGiaiDoan);

            if (duan == null) return null;

            return new GiaiDoanViewModel
            {
                IdGiaiDoan = duan.IdGiaiDoan,         // Gán IdGiaiDoan
                TenGiaiDoan = duan.TenGiaiDoan,       // Gán Tên Giai Đoạn
                TrangThai = duan.TrangThai,           // Gán Trạng Thái
                Note = duan.Note,                     // Gán Note
                NgayBatDau = duan.NgayBatDau,         // Gán Ngày Bắt Đầu
                NgayKetThuc = duan.NgayKetThuc,   
                
                // Gán Ngày Kết Thúc
            };
        }


        public async Task<int> Update(GiaiDoanUpdateRequest request)
        {
            // Retrieve the GiaiDoan entity based on the provided ID
            var giaidoan = await _context.GiaiDoans
                                          .Include(d => d.CongViecs) // Including related 'CongViecs' if needed
                                          .FirstOrDefaultAsync(d => d.IdGiaiDoan == request.IdGiaiDoan);

            // If the entity is not found, throw a custom exception with the correct ID in the message
            if (giaidoan == null)
                throw new DuAnExeption($"Cannot find a giai giaidoan with id: {request.IdGiaiDoan}");

            // Update the properties of the entity with the data from the request
            giaidoan.TenGiaiDoan = request.TenGiaiDoan;
            giaidoan.TrangThai = request.TrangThai;
            giaidoan.Note = request.Note;
            giaidoan.NgayBatDau = request.NgayBatDau;
            giaidoan.NgayKetThuc = request.NgayKetThuc;
            

            // Save changes to the database
            var result = await _context.SaveChangesAsync();

            // Return the number of affected rows. If greater than 0, return the updated ID; otherwise, return 0
            return result > 0 ? giaidoan.IdGiaiDoan : 0;
        }

        public async Task<int> CalculateProgress(int idGiaiDoan)
        {
            // Lấy tất cả công việc thuộc giai đoạn có IdGiaiDoan
            var congViecs = await _context.CongViecs
                .Where(cv => cv.IdGiaiDoan == idGiaiDoan)
                .ToListAsync();

            // Kiểm tra nếu không có công việc nào trong giai đoạn
            if (congViecs == null || !congViecs.Any())
            {
                return 0; // Nếu không có công việc nào thì tiến độ là 0%
            }

            // Tính số lượng công việc đã hoàn thành
            var soCongViecHoanThanh = congViecs.Count(cv => cv.TrangThai == 2); // 2 là trạng thái hoàn thành

            // Tính phần trăm tiến độ
            var progress = (soCongViecHoanThanh * 100) / congViecs.Count;

            return progress;
        }
    }
    }
