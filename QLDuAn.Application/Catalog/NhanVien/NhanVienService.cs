using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using QLDuAnSolution.Application.Catalog.GiaiDoan;
using QLDuAnSolution.Data.EF;
using QLDuAnSolution.Data.Entities;
using QLDuAnSolution.Utilities.Exeptions;
using QLDuASolution.ViewModels.Catalog.CongViecs;
using QLDuASolution.ViewModels.Catalog.DuAns;
using QLDuASolution.ViewModels.Catalog.GiaDoans;
using QLDuASolution.ViewModels.Catalog.NhanVien;
using QLDuASolution.ViewModels.Catalog.NhomPhatTrien;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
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
                IdNhomPhatTrien = request.IdNhomPhatTrien == 0 ? (int?)null : request.IdNhomPhatTrien,
                IdTaiKhoan = request.IdTaiKhoan == 0 ? (int?)null : request.IdTaiKhoan
            };

            try
            {
                _context.NhanViens.Add(nhanvien);
                var result = await _context.SaveChangesAsync();
                return result > 0 ? nhanvien.IdNhanVien : 0;
            }
            catch (Exception ex)
            {
                // Log lỗi hoặc đưa ra thông báo lỗi chi tiết
                throw new Exception($"Error creating NhanVien: {ex.InnerException?.Message ?? ex.Message}");
            }
        }


        public async Task<int> Delete(int IdNhanVien)
        {
            var nhanvien = await _context.NhanViens
     
       .FirstOrDefaultAsync(d => d.IdNhanVien == IdNhanVien);
            if (nhanvien == null)
                throw new DuAnExeption($"Cannot find a duan with id: {IdNhanVien}");

            _context.NhanViens.Remove(nhanvien);
            return await _context.SaveChangesAsync();


        }
        public async Task<IEnumerable<NhanVienViewModel>> GetAll()
        {
            var nhanViens = await _context.NhanViens.ToListAsync();

            return nhanViens.Select(nv => new NhanVienViewModel
            {
                IdNhanVien = nv.IdNhanVien,
                HoTenNV = nv.HoTenNV , // Nếu NULL thì trả về "Unknown"
                NgaySinh = nv.NgaySinh, // Nullable DateTime
                NgayGiaNhap = nv.NgayGiaNhap, // Nullable DateTime
                SoNamKinhNghiem = nv.SoNamKinhNghiem, // Giả định không NULL, nếu có thể NULL, bạn cần xử lý
                IdNhomPhatTrien = nv.IdNhomPhatTrien ?? 0, // Nếu NULL thì trả về 0
                IdTaiKhoan = nv.IdTaiKhoan ?? 0, // Nếu NULL thì trả về 0
                VaiTro = nv.VaiTro  // Nếu NULL thì trả về "No Role"
            });
        }

        public async Task<NhanVienViewModel> GetByIdNhom(int IdNhanVien, int IdNhom)
        {
            var nhanVien = await _context.NhanViens

                  .Include(g => g.NhomPhatTrien)

                 .FirstOrDefaultAsync(g => g.IdNhanVien == IdNhanVien);
            if (nhanVien == null) return null;

            return new NhanVienViewModel
            {
                IdNhanVien = nhanVien.IdNhanVien,
                HoTenNV = nhanVien.HoTenNV,
                NgaySinh = nhanVien.NgaySinh,
                VaiTro=nhanVien.VaiTro,
                NgayGiaNhap = nhanVien.NgayGiaNhap,
                SoNamKinhNghiem = nhanVien.SoNamKinhNghiem,
                IdNhomPhatTrien = nhanVien.IdNhomPhatTrien,
                IdTaiKhoan = nhanVien.IdTaiKhoan

            };
        }

        public async Task<NhanVienViewModel> GetById(int IdNhanVien,int TaiKhoan)
        {
            var nhanVien = await _context.NhanViens
          
                  .Include(g => g.TaiKhoan)
                 .FirstOrDefaultAsync(g => g.IdNhanVien == IdNhanVien);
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

        public async Task<NhanVienViewModel> GetByIdNV(int IdNhanVien)
        {
            var nhanVien = await _context.NhanViens

                  .Include(g => g.TaiKhoan)
                    .Include(g => g.NhomPhatTrien)
                 .FirstOrDefaultAsync(g => g.IdNhanVien == IdNhanVien);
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
                                      SoLuongNhanVien = d.nhomPhatTriens
                                        .SelectMany(nhom => nhom.nhanViens)
                                        .Count(), // Sử dụng SelectMany để lấy tất cả nhân viên từ các nhóm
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

        public async Task<bool> UpdateIdTaiKhoan(int IdNhanVien, int IdTaiKhoan)
        {
            // Tìm nhân viên dựa trên IdNhanVien
            var nhanVien = await _context.NhanViens
                                          .Include(d => d.TaiKhoan)
                                          .FirstOrDefaultAsync(d => d.IdNhanVien == IdNhanVien);

            // Nếu không tìm thấy nhân viên, trả về false
            if (nhanVien == null)
            {
                return false;
            }

            // Cập nhật IdTaiKhoan cho nhân viên
            nhanVien.IdTaiKhoan = IdTaiKhoan;

            // Lưu thay đổi vào cơ sở dữ liệu
            var result = await _context.SaveChangesAsync();

            // Trả về true nếu cập nhật thành công
            return result > 0;
        }


        public async Task<int> Update(NhanVienViewModel request)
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
            nhanVien.VaiTro = request.VaiTro;
            nhanVien.SoNamKinhNghiem = request.SoNamKinhNghiem;
            nhanVien.IdNhomPhatTrien = request.IdNhomPhatTrien;
            nhanVien.IdTaiKhoan = request.IdTaiKhoan;


            // Save changes to the database
            var result = await _context.SaveChangesAsync();

            // Return the number of affected rows. If greater than 0, return the updated ID; otherwise, return 0
            return result > 0 ? nhanVien.IdNhanVien : 0;
        }

        public async Task<IEnumerable<NhanVienViewModel>> GetAllNhanVien(int idTaiKhoan)
        {
            var nhanViens = await _context.NhanViens
                                 .Where(nv => nv.IdTaiKhoan == null)  // Lọc nhân viên có IdTaiKhoan = null
                                 .ToListAsync();
            return nhanViens.Select(nv => new NhanVienViewModel
            {
                IdNhanVien = nv.IdNhanVien,
                HoTenNV = nv.HoTenNV, // Nếu NULL thì trả về "Unknown"
                NgaySinh = nv.NgaySinh, // Nullable DateTime
                
                NgayGiaNhap = nv.NgayGiaNhap, // Nullable DateTime
                SoNamKinhNghiem = nv.SoNamKinhNghiem, // Giả định không NULL, nếu có thể NULL, bạn cần xử lý
                IdNhomPhatTrien = nv.IdNhomPhatTrien ?? 0, // Nếu NULL thì trả về 0
                IdTaiKhoan = nv.IdTaiKhoan ?? 0, // Nếu NULL thì trả về 0
                VaiTro = nv.VaiTro  // Nếu NULL thì trả về "No Role"
            });
        }

        public async Task<IEnumerable<NhanVienViewModel>> GetAllNhanVienNhom(int idNhom)
        {
            var nhanViens = await _context.NhanViens
                                 .Where(nv => nv.IdNhomPhatTrien == null)  // Lọc nhân viên có IdTaiKhoan = null
                                 .ToListAsync();
            return nhanViens.Select(nv => new NhanVienViewModel
            {
                IdNhanVien = nv.IdNhanVien,
                HoTenNV = nv.HoTenNV, // Nếu NULL thì trả về "Unknown"
                NgaySinh = nv.NgaySinh, // Nullable DateTime
                NgayGiaNhap = nv.NgayGiaNhap, // Nullable DateTime
                SoNamKinhNghiem = nv.SoNamKinhNghiem, // Giả định không NULL, nếu có thể NULL, bạn cần xử lý
                IdNhomPhatTrien = nv.IdNhomPhatTrien ?? 0, // Nếu NULL thì trả về 0
                IdTaiKhoan = nv.IdTaiKhoan ?? 0, // Nếu NULL thì trả về 0
                VaiTro = nv.VaiTro  // Nếu NULL thì trả về "No Role"
            });
        }

        public async Task<IEnumerable<NhanVienViewModel>> GetNhanViensWithoutAccount()
        {
            return await _context.NhanViens
                .Where(nv => nv.IdTaiKhoan == null) // Giả định rằng IdTaiKhoan là nullable
                .Select(nv => new NhanVienViewModel
                {
                    IdNhanVien = nv.IdNhanVien,
                    HoTenNV = nv.HoTenNV, // Nếu NULL thì trả về "Unknown"
                    NgaySinh = nv.NgaySinh, // Nullable DateTime
                    NgayGiaNhap = nv.NgayGiaNhap, // Nullable DateTime
                    SoNamKinhNghiem = nv.SoNamKinhNghiem, // Giả định không NULL, nếu có thể NULL, bạn cần xử lý
                    IdNhomPhatTrien = nv.IdNhomPhatTrien ?? 0, // Nếu NULL thì trả về 0
                    IdTaiKhoan = nv.IdTaiKhoan ?? 0, // Nếu NULL thì trả về 0
                    VaiTro = nv.VaiTro  // Nếu NULL thì trả về "No Role"
                }).ToListAsync();
        }

        public async Task<NhanVienViewModel> GetByNhanVienCoTaiKhoan(int idTaiKhoan)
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
                VaiTro = nhanVien.VaiTro,
                SoNamKinhNghiem = nhanVien.SoNamKinhNghiem,
                IdNhomPhatTrien = nhanVien.IdNhomPhatTrien,
                IdTaiKhoan = nhanVien.IdTaiKhoan
            };
        }

        public async Task<List<NhanVienViewModel>> GetIdNVChungNhomChuaCoCongViec(int IdNhanVienLeader, int IdCongViec)
        {
            // Lấy thông tin nhóm phát triển của nhân viên leader
            var nhanVienLeader = await _context.NhanViens
                .FirstOrDefaultAsync(nv => nv.IdNhanVien == IdNhanVienLeader);

            if (nhanVienLeader == null || nhanVienLeader.IdNhomPhatTrien == null)
            {
                // Trả về danh sách rỗng nếu không tìm thấy leader hoặc leader không thuộc nhóm nào
                return new List<NhanVienViewModel>();
            }

            // Lấy giai đoạn của công việc cụ thể
            var idGiaiDoan = await _context.CongViecs
                .Where(cv => cv.IdCongViec == IdCongViec)
                .Select(cv => cv.IdGiaiDoan)
                .FirstOrDefaultAsync();

            // Lấy danh sách các nhân viên cùng nhóm với leader, nhưng chưa được phân công vào công việc cụ thể
            var nhanViens = await _context.NhanViens
                .Where(nv => nv.IdNhomPhatTrien == nhanVienLeader.IdNhomPhatTrien &&
                             !_context.PhanCongCongViecs
                                 .Any(pc =>
                                     pc.IdNV_ThanhVien == nv.IdNhanVien &&
                                     pc.CongViecId == IdCongViec))
                .ToListAsync();

            // Lọc lại danh sách nhân viên chưa có công việc trong giai đoạn đó
            var nhanVienChuaCoCongViec = nhanViens
                .Where(nv => !_context.PhanCongCongViecs
                    .Join(_context.CongViecs,
                        pc => pc.CongViecId, // Trường khóa ngoại trong PhanCongCongViecs
                        cv => cv.IdCongViec, // Trường khóa chính trong CongViecs
                        (pc, cv) => new { pc, cv }) // Tạo đối tượng mới với thông tin từ cả hai bảng
                    .Any(joined =>
                        joined.pc.IdNV_ThanhVien == nv.IdNhanVien &&
                        joined.cv.IdGiaiDoan == idGiaiDoan)) // Kiểm tra giai đoạn
                .ToList();

            // Trả về danh sách các nhân viên thỏa mãn điều kiện dưới dạng view model
            return nhanVienChuaCoCongViec.Select(nv => new NhanVienViewModel
            {
                IdNhanVien = nv.IdNhanVien,
                HoTenNV = nv.HoTenNV,
                NgaySinh = nv.NgaySinh,
                NgayGiaNhap = nv.NgayGiaNhap,
                SoNamKinhNghiem = nv.SoNamKinhNghiem,
                IdNhomPhatTrien = nv.IdNhomPhatTrien ?? 0,
                IdTaiKhoan = nv.IdTaiKhoan ?? 0,
                VaiTro = nv.VaiTro
            }).ToList();
        }



        public async Task<List<CongViecViewModel>> GetIdCongViecCuaNV(int IdNhanVien, int IdGiaiDoan)
        {
            // Bao gồm các công việc thuộc giai đoạn, và lọc theo IdGiaiDoan
            var giaiDoan = await _context.GiaiDoans
                .Include(g => g.CongViecs)  // Bao gồm các công việc thuộc giai đoạn
                .FirstOrDefaultAsync(g => g.IdGiaiDoan == IdGiaiDoan); // Lọc theo IdGiaiDoan

            if (giaiDoan == null)
            {
                return null;  // Trả về null nếu không tìm thấy giai đoạn
            }

            // Lấy các công việc thuộc giai đoạn và được phân công cho nhân viên cụ thể
            var congViecs = giaiDoan.CongViecs
                .Where(cv => _context.PhanCongCongViecs.Any(pc => pc.IdNV_ThanhVien == IdNhanVien && pc.CongViecId == cv.IdCongViec))
                .ToList();

            // Chuyển đổi các công việc thành danh sách ViewModel
            var congViecViewModels = congViecs.Select(cv => new CongViecViewModel
            {
                IdCongViec = cv.IdCongViec,
                TenCongViec = cv.TenCongViec,
                TrangThai = cv.TrangThai,
                NgayBDCV = cv.NgayBDCV,
                NgayKTCV = cv.NgayKTCV,
               
                MoTa = cv.MoTa,
                IdGiaiDoan = cv.IdGiaiDoan

            }).ToList();

            return congViecViewModels;
        }

        public async Task<List<NhomPhatTrienViewModel>> GetByIdNhomPT(int IdNhanVien)
        {
            // Lấy nhân viên cùng với nhóm phát triển của họ
            var nhanVien = await _context.NhanViens
                .Include(n => n.NhomPhatTrien) // Bao gồm thông tin nhóm phát triển
                .FirstOrDefaultAsync(n => n.IdNhanVien == IdNhanVien);

            // Kiểm tra xem nhân viên có tồn tại không
            if (nhanVien == null || nhanVien.NhomPhatTrien == null) return null;

            // Tạo và trả về danh sách view model cho nhóm phát triển
            return new List<NhomPhatTrienViewModel>
    {
        new NhomPhatTrienViewModel
        {
            IdNhomPhatTrien = nhanVien.NhomPhatTrien.IdNhomPhatTrien,
            IdDuAn = nhanVien.NhomPhatTrien.IdDuAn,
            TenNhom = nhanVien.NhomPhatTrien.TenNhom,
        }
    };
        }


    }
}



