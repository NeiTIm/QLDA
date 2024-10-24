using Microsoft.EntityFrameworkCore;
using QLDuAnSolution.Application.Catalog.GiaiDoan;
using QLDuAnSolution.Data.EF;
using QLDuAnSolution.Data.Entities;
using QLDuAnSolution.Utilities.Exeptions;
using QLDuASolution.ViewModels.Catalog.GiaDoans;
using QLDuASolution.ViewModels.Catalog.NhanVien;
using QLDuASolution.ViewModels.Catalog.NhomPhatTrien;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QLDuAnSolution.Application.Catalog.NhomPhatTrien
{
    public class NhomPhatTrienService : INhomPhatTrienService
    {
        private readonly QLDuAnDBContext _context;
        private readonly INhomPhatTrienService _service;
        public NhomPhatTrienService(QLDuAnDBContext context)
        {
            _context = context;
        }
        public async Task<int> Create(NhomPhatTrienCreateRequest request)
        {
            // Validate if the DuAn exists using the IdDuAn
            var duAn = await _context.DuAns.FirstOrDefaultAsync(d => d.IdDuAn == request.IdDuAn);
            if (duAn == null)
            {
                throw new Exception($"Dự án với IdDuAn {request.IdDuAn} không tồn tại.");
            }

            // Create a new NhomPhatTrien entity based on the request
            var nhomPhatTrien = new QLDuAnSolution.Data.Entities.NhomPhatTrien
            {
                TenNhom = request.TenNhom,     
                DuAn = duAn                    
            };

            _context.NhomPhatTriens.Add(nhomPhatTrien);

            // Save changes to the database
            var result = await _context.SaveChangesAsync();

            // If at least one record was added, return the ID of the newly created NhomPhatTrien
            return result > 0 ? nhomPhatTrien.IdNhomPhatTrien : 0;
        }


        public async Task<int> Delete(int IdNhomPhatTrien)
        {
            var nhom = await _context.NhomPhatTriens
                  .Include(g => g.DuAn).
                  FirstOrDefaultAsync(d => d.IdNhomPhatTrien == IdNhomPhatTrien);
            if (nhom == null)
                throw new DuAnExeption($"Cannot find a nhom with id: {IdNhomPhatTrien}");



            _context.NhomPhatTriens.Remove(nhom);
            return await _context.SaveChangesAsync();
        }

        public async Task<List<NhomPhatTrienViewModel>> GetAll()
        {
            // Fetch all GiaiDoan entities from the database
            var nhom = await _context.NhomPhatTriens
                                          .Include(d => d.DuAn)  // Include related entities (e.g., CongViecs) if needed
                                          .ToListAsync();  // Asynchronously fetch all entities

            // Map the GiaiDoan entities to GiaiDoanViewModel
            var result = nhom.Select(g => new NhomPhatTrienViewModel
            {
                IdNhomPhatTrien = g.IdNhomPhatTrien,
                TenNhom = g.TenNhom,
                IdDuAn = g.IdDuAn,
                
            }).ToList();

            // Return the mapped list of GiaiDoanViewModel
            return result;
        }

        public  async Task<NhomPhatTrienViewModel> GetById(int IdNhomPhatTrien)
        {
            var nhom = await _context.NhomPhatTriens
                 .FirstOrDefaultAsync(g => g.IdNhomPhatTrien == IdNhomPhatTrien);
            if (nhom == null) return null;

            return new NhomPhatTrienViewModel
            {
                IdNhomPhatTrien = nhom.IdNhomPhatTrien,
                IdDuAn = nhom.IdDuAn,
                TenNhom = nhom.TenNhom,
               

            };
        }

        public async Task<List<NhomPhatTrienViewModel>> GetByIdDuAn(int IdDuAn)
        {
            // Tìm dự án với IdDuAn và bao gồm danh sách các giai đoạn
            var duan = await _context.DuAns
                .Include(g => g.nhomPhatTriens) // Bao gồm các giai đoạn
                .FirstOrDefaultAsync(g => g.IdDuAn == IdDuAn);

            // Nếu không tìm thấy dự án
            if (duan == null) return null;

            // Chuyển đổi các giai đoạn thành danh sách ViewModel
            var giaiDoansViewModel = duan.nhomPhatTriens.Select(g => new NhomPhatTrienViewModel
            {
                IdNhomPhatTrien = g.IdNhomPhatTrien,
                IdDuAn = g.IdDuAn,
                TenNhom = g.TenNhom,
                HasMembers = _context.NhanViens.Any(nv => nv.IdNhomPhatTrien == g.IdNhomPhatTrien) // Kiểm tra nếu có nhân viên liên kết
            }).ToList();

            return giaiDoansViewModel;
        }

        public async Task<List<NhanVienViewModel>> GetByIdNhom(int IdNhom)
        {
            // Lấy nhóm phát triển cùng với danh sách nhân viên
            var nhom = await _context.NhomPhatTriens
                .Include(n => n.nhanViens) // Bao gồm danh sách nhân viên
                .FirstOrDefaultAsync(g => g.IdNhomPhatTrien == IdNhom);

            // Kiểm tra xem nhóm có tồn tại không
            if (nhom == null) return null;

            // Chuyển đổi danh sách nhân viên thành NhanVienViewModel
            var danhSachNhanVien = nhom.nhanViens.Select(nv => new NhanVienViewModel
            {
                IdNhanVien = nv.IdNhanVien, // Sử dụng nv thay vì nhom
                HoTenNV = nv.HoTenNV,
                NgaySinh = nv.NgaySinh,
                NgayGiaNhap = nv.NgayGiaNhap,
                SoNamKinhNghiem = nv.SoNamKinhNghiem,
                VaiTro=nv.VaiTro,
                IdNhomPhatTrien = nv.IdNhomPhatTrien,
                IdTaiKhoan = nv.IdTaiKhoan
            }).ToList();

            return danhSachNhanVien;
        }


        public async Task<int> Update(NhomPhatTrienUpdateRequest request)
        {
            // Retrieve the NhomPhatTrien entity based on the provided ID
            var nhom = await _context.NhomPhatTriens
                                      .FirstOrDefaultAsync(d => d.IdNhomPhatTrien == request.IdNhomPhatTrien);

            // If the entity is not found, throw a custom exception with the correct ID in the message
            if (nhom == null)
                throw new DuAnExeption($"Cannot find a nhom with id: {request.IdNhomPhatTrien}");

            // Update the properties of the entity with the data from the request
            nhom.TenNhom = request.TenNhom;
            nhom.DuAn = await _context.DuAns.FirstOrDefaultAsync(d => d.IdDuAn == request.IdDuAn); // Assuming IdDuAn is being updated too

            // Save changes to the database
            var result = await _context.SaveChangesAsync();

            // Return the number of affected rows. If greater than 0, return the updated ID; otherwise, return 0
            return result > 0 ? nhom.IdNhomPhatTrien : 0;
        }

    }
}
