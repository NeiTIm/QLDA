using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using QLDuAnSolution.Application.Catalog.DuAnImg;
using QLDuAnSolution.Application.Common;
using QLDuAnSolution.Data.EF;
using QLDuAnSolution.Data.Entities;
using QLDuAnSolution.Utilities.Exeptions;
using QLDuASolution.ViewModels.Catalog.Common;
using QLDuASolution.ViewModels.Catalog.CongViecs;
using QLDuASolution.ViewModels.Catalog.DuAns;
using QLDuASolution.ViewModels.Catalog.GiaDoans;
using QLDuASolution.ViewModels.Catalog.NhomPhatTrien;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Headers;
using System.Threading.Tasks;
using DuAnImageViewModel = QLDuASolution.ViewModels.Catalog.DuAns.DuAnImageViewModel;

namespace QLDuAnSolution.Application.Catalog.DuAns
{
    public class ManageDuAnService : IManageDuAnService
    {
        private readonly QLDuAnDBContext _context;
        private readonly IStorageService _storageService;

        public ManageDuAnService(QLDuAnDBContext context, IStorageService storageService)
        {
            _context = context;
            _storageService = storageService;
        }

        public async Task<DuAnUpdateRequest> GetById(int IdDuAn)
        {
            var duan = await _context.DuAns
                .FirstOrDefaultAsync(d => d.IdDuAn == IdDuAn);

            if (duan == null) return null;

            return new DuAnUpdateRequest
            {
                IdDuAn = duan.IdDuAn,
                TenDuAn = duan.TenDuAn,
                TrangThai = duan.TrangThai,
                ThoiHan = duan.ThoiHan,
                SoLuongNhanVien = duan.SoLuongNhanVien,
                TenCongNghe = duan.TenCongNghe,
                PhienBan = duan.PhienBan
            };
        }


        public async Task<int> Create(DuAnCreateRequest request)
        {
            var duan = new DuAn
            {
                TenDuAn = request.TenDuAn,
                TrangThai = request.TrangThai,
                ThoiHan = request.ThoiHan,
                SoLuongNhanVien = request.SoLuongNhanVien,
                TenCongNghe = request.TenCongNghe,
                PhienBan = request.PhienBan,
                //duAnImage = new List<DuAnImage>()
            };

            //if (request.ThumbnailImage != null)
            //{
            //    duan.duAnImage.Add(new DuAnImage
            //    {
            //        ImagePath = await SaveFile(request.ThumbnailImage)
            //    });
            //}

            _context.DuAns.Add(duan);
            await _context.SaveChangesAsync();
            return duan.IdDuAn;
        }

        public async Task<int> Delete(int IdDuAn)
        {
            var duan = await _context.DuAns.Include(d => d.duAnImage).FirstOrDefaultAsync(d => d.IdDuAn == IdDuAn);
            if (duan == null)
                throw new DuAnExeption($"Cannot find a duan with id: {IdDuAn}");

            // Xóa tất cả các hình ảnh liên quan
            await DeleteImages(duan.duAnImage);

            _context.DuAns.Remove(duan);
            return await _context.SaveChangesAsync();
        }

        public async Task<int> Update(DuAnUpdateRequest request)
        {
            // Tìm kiếm dự án theo Id
            var duan = await _context.DuAns.FirstOrDefaultAsync(d => d.IdDuAn == request.IdDuAn);

            // Kiểm tra nếu dự án không tồn tại
            if (duan == null)
                throw new DuAnExeption($"Cannot find a duan with id: {request.IdDuAn}");

            // Cập nhật các trường
            duan.TenDuAn = request.TenDuAn;
            duan.TrangThai = request.TrangThai;
            duan.SoLuongNhanVien = request.SoLuongNhanVien;
            duan.TenCongNghe = request.TenCongNghe;
            duan.PhienBan = request.PhienBan;
            duan.ThoiHan = request.ThoiHan; // Không cần thay đổi IdDuAn

            // Lưu thay đổi và kiểm tra số lượng bản ghi đã được cập nhật
            int affectedRows = await _context.SaveChangesAsync();

            if (affectedRows == 0)
            {
                throw new Exception("No changes were made to the database.");
            }

            return affectedRows; // Trả về số bản ghi đã cập nhật
        }


        public async Task<PagedResult<DuAnViewModel>> GetAllPaging(GetPublicDuAnPagingRequest request)
        {
            var query = _context.DuAns.AsQueryable();

            if (!string.IsNullOrEmpty(request.Keyword))
            {
                query = query.Where(x => x.TenDuAn.Contains(request.Keyword));
            }

            int totalRow = await query.CountAsync();
            var data = await query.Skip((request.PageIndex - 1) * request.PageSize)
                                   .Take(request.PageSize)
                                   .Select(x => new DuAnViewModel
                                   {
                                       IdDuAn = x.IdDuAn,
                                       TenDuAn = x.TenDuAn,
                                       TrangThai = x.TrangThai,
                                       ThoiHan = x.ThoiHan,
                                       SoLuongNhanVien = x.SoLuongNhanVien,
                                       TenCongNghe = x.TenCongNghe,
                                       PhienBan = x.PhienBan
                                   })
                                   .ToListAsync();

            return new PagedResult<DuAnViewModel>
            {
                TotalRecord = totalRow,
                Items = data
            };
        }

        private async Task<string> SaveFile(IFormFile file)
        {
            var originalFileName = ContentDispositionHeaderValue.Parse(file.ContentDisposition).FileName.Trim('"');
            var fileName = $"{Guid.NewGuid()}{Path.GetExtension(originalFileName)}";
            await _storageService.SaveFileAsync(file.OpenReadStream(), fileName);
            return fileName;
        }

        private async Task DeleteImages(IEnumerable<DuAnImage> images)
        {
            if (images != null)
            {
                foreach (var image in images)
                {
                    await _storageService.DeleteFileAsync(image.ImagePath);
                }
            }
        }

        // Phần implement interface
        Task<int> IManageDuAnService.Create(DuAnCreateRequest request) => Create(request);
        Task<int> IManageDuAnService.Delete(int IdDuAn) => Delete(IdDuAn);
        Task<int> IManageDuAnService.Update(DuAnUpdateRequest request) => Update(request);
        Task<List<DuAnViewModel>> IManageDuAnService.GetAll() => throw new NotImplementedException();
        Task<global::System.Linq.Dynamic.Core.PagedResult<DuAnViewModel>> IManageDuAnService.GetAllPaging(GetManageDuAnPagingRequest request)
        {
            throw new NotImplementedException();
        }

        public async Task<int> AddImages(int IdDuAn, DuAnImgCreateRequest request)
        {
            var duanImage = new DuAnImage { IdDuAn = IdDuAn };
            if (request.ImageFile != null)
            {
                duanImage.ImagePath = await SaveFile(request.ImageFile);
            }

            _context.DuAnImages.Add(duanImage);
            await _context.SaveChangesAsync();

            return duanImage.IdImage;
        }

        public async Task<int> RemoveImages(int IdImage)
        {
            var image = await _context.DuAnImages.FindAsync(IdImage);
            if (image == null)
                throw new DuAnExeption($"Cannot find an image with id {IdImage}");

            _context.DuAnImages.Remove(image);
            return await _context.SaveChangesAsync();
        }

        public async Task<int> UpdateImages(int IdImage, DuAnImgUpDateRequest request)
        {
            var image = await _context.DuAnImages.FindAsync(IdImage);
            if (image == null)
                throw new DuAnExeption($"Cannot find an image with id {IdImage}");

            if (request.ImageFile != null)
            {
                image.ImagePath = await SaveFile(request.ImageFile);
            }

            _context.DuAnImages.Update(image);
            return await _context.SaveChangesAsync();
        }

        public async Task<DuAnImageViewModel> GetImageById(int idImage)
        {
            var image = await _context.DuAnImages.FindAsync(idImage);
            if (image == null)
                throw new DuAnExeption($"Cannot find an image with id {idImage}");

            return new DuAnImageViewModel
            {
                Id = image.IdImage,
                IdDuAn = image.IdDuAn,
                FilePath = image.ImagePath
            };
        }

        public async Task<List<DuAnImageViewModel>> GetImagesByDuAnId(int idDuAn)
        {
            var images = await _context.DuAnImages.Where(img => img.IdDuAn == idDuAn)
                .Select(img => new DuAnImageViewModel
                {
                    Id = img.IdImage,
                    IdDuAn = img.IdDuAn,
                    FilePath = img.ImagePath
                }).ToListAsync();

            return images;
        }

        public Task<PagedResult<DuAnViewModel>> GetAllPaging(GetManageDuAnPagingRequest request)
        {
            throw new NotImplementedException();
        }

        public async Task<DuAnImageViewModel> GetImageById(int IdDuAn, int idImage)
        {
            // Retrieve the image based on IdDuAn and idImage
            var imageEntity = await _context.DuAnImages.Where(x=>x.IdDuAn == IdDuAn && x.IdImage==idImage).FirstOrDefaultAsync();

            // Check if the image exists
            if (imageEntity == null)
            {
                throw new DuAnExeption($"Cannot find an image with Id: {idImage} for DuAn Id: {IdDuAn}");
            }

            // Map to DuAnImageViewModel
            return new DuAnImageViewModel
            {
                Id = imageEntity.IdImage,
                IdDuAn = imageEntity.IdDuAn,
                FilePath = imageEntity.ImagePath
            };
        }



        public Task<List<DuAnImageViewModel>> GetDuAnImages(int IdDuAn)
        {
            throw new NotImplementedException();
        }

        public Task GetById(int v, object idDuAn)
        {
            throw new NotImplementedException();
        }

        public Task<int> AddImages(int IdDuAn, List<IFormFile> files)
        {
            throw new NotImplementedException();
        }



        public async Task<List<GiaiDoanViewModel>> GetGiaiDoan(int IdDuAn)
        {
            try
            {
                var giaiDoans = await _context.GiaiDoans
                                               .Where(g => g.MaDuAn == IdDuAn)
                                               .ToListAsync();

                // Kiểm tra nếu không có dữ liệu và ném ngoại lệ nếu cần
                if (giaiDoans == null || !giaiDoans.Any())
                {
                    throw new DuAnExeption($"Cannot find any GiaiDoan with IdDuAn {IdDuAn}");
                }

                // Chuyển đổi dữ liệu thành ViewModel
                return giaiDoans.Select(g => new GiaiDoanViewModel
                {
                    IdGiaiDoan = g.IdGiaiDoan,
                    TenGiaiDoan = g.TenGiaiDoan,
                    NgayBatDau = g.NgayBatDau,
                    NgayKetThuc = g.NgayKetThuc,
                    TrangThai = g.TrangThai
                }).ToList();
            }
            catch (DuAnExeption ex)
            {
                // Xử lý riêng lỗi DuAnExeption nếu cần
                throw new ApplicationException($"Business exception: {ex.Message}", ex);
            }
            catch (Exception ex)
            {
                // Xử lý các ngoại lệ khác
                throw new ApplicationException("An unexpected error occurred while retrieving data.", ex);
            }
        }

        public async Task<List<NhomPhatTrienViewModel>> GetNhomPhatTrien(int IdDuAn)
        {
            try
            {
                var nhomPhatTrien = await _context.NhomPhatTriens
                                               .Where(g => g.IdDuAn == IdDuAn)
                                               .ToListAsync();

                // Kiểm tra nếu không có dữ liệu và ném ngoại lệ nếu cần
                if (nhomPhatTrien == null || !nhomPhatTrien.Any())
                {
                    throw new DuAnExeption($"Cannot find any GiaiDoan with IdDuAn {IdDuAn}");
                }

                // Chuyển đổi dữ liệu thành ViewModel
                return nhomPhatTrien.Select(g => new NhomPhatTrienViewModel
                {
                    IdNhomPhatTrien = g.IdNhomPhatTrien,
                    TenNhom = g.TenNhom,
                    IdDuAn = g.IdDuAn,
                   
                }).ToList();
            }
            catch (DuAnExeption ex)
            {
                // Xử lý riêng lỗi DuAnExeption nếu cần
                throw new ApplicationException($"Business exception: {ex.Message}", ex);
            }
            catch (Exception ex)
            {
                // Xử lý các ngoại lệ khác
                throw new ApplicationException("An unexpected error occurred while retrieving data.", ex);
            }
        }

        public async Task<double> CalculateProjectProgress(int IdDuAn)
        {
            // Lấy danh sách các giai đoạn của dự án
            var giaiDoans = await _context.GiaiDoans
                                          .Where(g => g.MaDuAn == IdDuAn)
                                          .ToListAsync();

            // Kiểm tra nếu không có giai đoạn nào trong dự án
            if (giaiDoans == null || !giaiDoans.Any())
            {
                throw new DuAnExeption($"Cannot find any GiaiDoan with IdDuAn {IdDuAn}");
            }

            // Tính số lượng giai đoạn đã hoàn thành (trạng thái "3" nghĩa là hoàn thành)
            int completedStages = giaiDoans.Count(g => g.TrangThai == "3");

            // Tính tiến độ dự án dựa trên số giai đoạn đã hoàn thành
            double progress = (double)completedStages / giaiDoans.Count * 100;

            return progress; // Trả về tiến độ dưới dạng phần trăm
        }

    }
}
