using Microsoft.EntityFrameworkCore;
using QLDuAnSolution.Application.Catalog.GiaiDoan;
using QLDuAnSolution.Data.EF;
using QLDuAnSolution.Data.Entities;
using QLDuAnSolution.Utilities.Exeptions;
using QLDuASolution.ViewModels.Catalog.DuAns;
using QLDuASolution.ViewModels.Catalog.GiaDoans;
using QLDuASolution.ViewModels.Catalog.NhanVien;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QLDuAnSolution.Application.Catalog.NhanVien
{
    public class NhanVienService:INhanVienService
    {
        private readonly QLDuAnDBContext _context;
        private readonly INhanVienService _service;
        public NhanVienService(QLDuAnDBContext context)
        {
            _context = context;
        }

        public async Task<int> Create(NhanVienCreateRequest request)
        {
            var nhanvien = new QLDuAnSolution.Data.Entities.NhanVien
            {
                HoTenNV = request.HoTenNV,
                NgaySinh = request.NgaySinh,
                NgayGiaNhap = request.NgayGiaNhap,
                VaiTro = request.VaiTro,
                SoNamKinhNghiem = request.SoNamKinhNghiem,
                IdNhomPhatTrien = request.IdNhomPhatTrien,
                IdTaiKhoan = request.IdTaiKhoan,

            };

            // Add the new GiaiDoan to the context
            _context.NhanViens.Add(nhanvien);

            // Save the changes to the database and fetch the result
            var result = await _context.SaveChangesAsync();

            // Check if SaveChangesAsync was successful and return the newly generated ID
            return result > 0 ? nhanvien.IdNhanVien : 0;
        }

        public async Task<int> Delete(int IdNhanVien)
        {
            var nhanvien = await _context.NhanViens
       .Include(g => g.NhomPhatTrien)  
       .Include(g => g.TaiKhoan)
       .FirstOrDefaultAsync(d => d.IdNhanVien == IdNhanVien);
            if (nhanvien == null)
                throw new DuAnExeption($"Cannot find a duan with id: {IdNhanVien}");



            _context.NhanViens.Remove(nhanvien);
            return await _context.SaveChangesAsync();
        }

        public async Task<List<NhanVienViewModel>> GetAll()
        {
            // Fetch all GiaiDoan entities from the database
            var giaiDoans = await _context.NhanViens
                  .Include(g => g.NhomPhatTrien)
                  .Include(d => d.TaiKhoan) 
                                          .ToListAsync();  

            // Map the GiaiDoan entities to GiaiDoanViewModel
            var result = giaiDoans.Select(g => new NhanVienViewModel
            {
                IdNhanVien = g.IdNhanVien,
                HoTenNV = g.HoTenNV,
                NgaySinh = g.NgaySinh,
                NgayGiaNhap = g.NgayGiaNhap,
                SoNamKinhNghiem = g.SoNamKinhNghiem,
                IdNhomPhatTrien = g.IdNhomPhatTrien,
                IdTaiKhoan = g.IdTaiKhoan
            }).ToList();

            // Return the mapped list of GiaiDoanViewModel
            return result;
        }

        public async Task<NhanVienViewModel> GetById(int IdNhanVien)
        {
            var nhanVien = await _context.NhanViens
                 .Include(g => g.NhomPhatTrien)
                  .Include(g => g.TaiKhoan)
                 .FirstOrDefaultAsync(g => g.IdNhanVien == IdNhanVien);
            if (nhanVien == null) return null;

            return new NhanVienViewModel
            {
                IdNhanVien = nhanVien.IdNhanVien,
                HoTenNV = nhanVien.HoTenNV,
                NgaySinh = nhanVien.NgaySinh,
                NgayGiaNhap = nhanVien.NgayGiaNhap,
                SoNamKinhNghiem = nhanVien.SoNamKinhNghiem,
                IdNhomPhatTrien = nhanVien.IdNhomPhatTrien,
                IdTaiKhoan = nhanVien.IdTaiKhoan

            };
        }

        public async Task<NhanVienViewModel> GetByTaiKhoanId(int idTaiKhoan)
        {
            var nhanVien = await _context.NhanViens
                .FirstOrDefaultAsync(g => g.IdTaiKhoan == idTaiKhoan);

            if (nhanVien == null) return null;

            return new NhanVienViewModel
            {
                IdNhanVien = nhanVien.IdNhanVien,
                HoTenNV = nhanVien.HoTenNV,
                NgaySinh = nhanVien.NgaySinh,
                NgayGiaNhap = nhanVien.NgayGiaNhap,
                VaiTro=nhanVien.VaiTro,
                SoNamKinhNghiem = nhanVien.SoNamKinhNghiem,
                IdNhomPhatTrien = nhanVien.IdNhomPhatTrien,
                IdTaiKhoan = nhanVien.IdTaiKhoan
            };
        }

        public async Task<List<DuAnViewModel>> GetDuAnByIdTaiKhoan(int idTaiKhoan)
        {
            // Kiểm tra xem idTaiKhoan có hợp lệ không
            if (idTaiKhoan <= 0)
            {
                throw new DuAnExeption("Invalid account ID.");
            }

            // Thực hiện truy vấn để lấy danh sách dự án
            var duAnList = await (from tk in _context.TaiKhoans 
                                  join nv in _context.NhanViens on tk.IdTaiKhoan equals nv.IdTaiKhoan
                                  join np in _context.NhomPhatTriens on nv.IdNhomPhatTrien equals np.IdNhomPhatTrien
                                  join d in _context.DuAns on np.IdDuAn equals d.IdDuAn
                                  where tk.IdTaiKhoan == idTaiKhoan
                                  select new DuAnViewModel
                                  {
                                      IdDuAn = d.IdDuAn,
                                      TenDuAn = d.TenDuAn,
                                      TrangThai = d.TrangThai,
                                      ThoiHan = d.ThoiHan,
                                      SoLuongNhanVien = d.SoLuongNhanVien,
                                      TenCongNghe = d.TenCongNghe,
                                      PhienBan = d.PhienBan
                                  }).ToListAsync();

            // Kiểm tra xem có dự án nào được tìm thấy không
            if (!duAnList.Any())
            {
                throw new DuAnExeption($"No projects found for account ID: {idTaiKhoan}");
            }

            return duAnList;
        }





        public async Task<int> Update(NhanVienUpdateRequest request)
        {
            // Retrieve the GiaiDoan entity based on the provided ID
            var nhanVien = await _context.NhanViens
                                          .Include(d => d.TaiKhoan)
                                              .Include(d => d.NhomPhatTrien)
                                          .FirstOrDefaultAsync(d => d.IdNhanVien == request.IdNhanVien);

            // If the entity is not found, throw a custom exception with the correct ID in the message
            if (nhanVien == null)
                throw new DuAnExeption($"Cannot find a giai nhanvien with id: {request.IdNhanVien}");

            // Update the properties of the entity with the data from the request
            nhanVien.HoTenNV = request.HoTenNV;
            nhanVien.NgaySinh = request.NgaySinh;
            nhanVien.NgayGiaNhap = request.NgayGiaNhap;
            nhanVien.SoNamKinhNghiem = request.SoNamKinhNghiem;
            nhanVien.IdNhomPhatTrien = request.IdNhomPhatTrien;
            nhanVien.IdTaiKhoan = request.IdTaiKhoan;


            // Save changes to the database
            var result = await _context.SaveChangesAsync();

            // Return the number of affected rows. If greater than 0, return the updated ID; otherwise, return 0
            return result > 0 ? nhanVien.IdNhanVien : 0;
        }
    }
}
