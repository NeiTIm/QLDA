using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using QLDuAnSolution.Application.Common;
using QLDuAnSolution.Data.EF;
using QLDuAnSolution.Data.Entities;
using QLDuAnSolution.Utilities.Exeptions;
using QLDuASolution.ViewModels.Catalog.Common;
using QLDuASolution.ViewModels.Catalog.DuAns;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Dynamic.Core;
using System.Net.Http.Headers;
using System.Net.Mime;
using System.Text;
using System.Threading.Tasks;

namespace QLDuAnSolution.Application.Catalog.DuAns
{
    public class ManageDuAnService : IManageDuAnService
    {
        private readonly QLDuAnDBContext _context;
        private readonly IStorageService _storageService;
        public ManageDuAnService(QLDuAnDBContext context,IStorageService storageService) { 
        _context = context;
            _storageService = storageService;
        }
      
        public async Task< int> Create(DuAnCreateRequest request)
        {
            var duan = new DuAn()
            {
                TenDuAn = request.TenDuAn,
                TrangThai=request.TrangThai,
                ThoiHan =request.ThoiHan,
                SoLuongNhanVien=request.SoLuongNhanVien,
                TenCongNghe=request.TenCongNghe,
                PhienBan = request.PhienBan

            };
            //save image
            if(request.ThumbnailImage != null)
            {
                duan.duAnImage=new List<DuAnImage>();
                {
                    new DuAnImage()
                    {
                        ImagePath = await this.SaveFile(request.ThumbnailImage),

                    };
                }
            }

            _context.DuAns.Add(duan);
        return await   _context.SaveChangesAsync();
        }

        public async Task<int> Delete(int IdDuAn)
        {
            // Tìm dự án theo Id
            var duan = await _context.DuAns.FindAsync(IdDuAn);

            // Kiểm tra nếu không tìm thấy dự án
            if (duan == null)
                throw new DuAnExeption($"Cannot find a duan with id: {IdDuAn}");

            // Xóa ảnh liên quan nếu có
            if (duan.duAnImage != null && duan.duAnImage.Count > 0)
            {
                foreach (var image in duan.duAnImage)
                {
                    await _storageService.DeleteFileAsync(image.ImagePath); // Xóa ảnh khỏi lưu trữ
                }
            }

            // Xóa dự án khỏi cơ sở dữ liệu
            _context.DuAns.Remove(duan);

            // Lưu thay đổi vào cơ sở dữ liệu
            return await _context.SaveChangesAsync();
        }




        public async Task<int> Update(DuAnUpdateRequest request)
        {
            // Tìm dự án theo Id
            var duan = await _context.DuAns.FindAsync(request.IdDuAn);
            if (duan == null)
                throw new DuAnExeption($"Cannot find a duan with id :{request.IdDuAn}");

            // Cập nhật thông tin dự án
            duan.TenDuAn = request.TenDuAn;
            duan.TrangThai = request.TrangThai;
            duan.SoLuongNhanVien = request.SoLuongNhanVien;
            duan.TenCongNghe = request.TenCongNghe;
            duan.PhienBan = request.PhienBan;

            // Nếu có ảnh thumbnail mới, cập nhật ảnh
            if (request.ThumbnailImage != null)
            {
                // Xóa ảnh cũ nếu có
                if (duan.duAnImage != null && duan.duAnImage.Count > 0)
                {
                    foreach (var image in duan.duAnImage)
                    {
                        await _storageService.DeleteFileAsync(image.ImagePath); // Giả định bạn đã lưu đường dẫn ảnh
                    }
                }

                // Lưu ảnh mới
                duan.duAnImage = new List<DuAnImage>
        {
            new DuAnImage()
            {
                ImagePath = await SaveFile(request.ThumbnailImage),
            }
        };
            }

            // Lưu thay đổi vào cơ sở dữ liệu
            return await _context.SaveChangesAsync();
        }


        Task<int> IManageDuAnService.Create(DuAnCreateRequest request)
        {
            throw new NotImplementedException();
        }

        Task<int> IManageDuAnService.Delete(int IdDuAn)
        {
            throw new NotImplementedException();
        }

        Task<List<DuAnViewModel>> IManageDuAnService.GetAll()
        {
            throw new NotImplementedException();
        }

        public async Task<QLDuASolution.ViewModels.Catalog.Common.PagedResult<DuAnViewModel>> GetAllPaging(GetPublicDuAnPagingRequest request)
        {
            // 1. Select join (join thêm các bảng liên quan nếu cần thiết)
            var query = from p in _context.DuAns
                        select new {p};
                       

            // 2. Filter dữ liệu theo từ khóa nếu có
            if (!string.IsNullOrEmpty(request.Keyword))
            {
                query = query.Where(x => x.p.TenDuAn.Contains(request.Keyword));
            }

            // 3. Paging
            int totalRow = await query.CountAsync();

            var data = await query.Skip((request.PageIndex - 1) * request.PageSize)
                                  .Take(request.PageSize)
                                  .Select(x=>new DuAnViewModel()
                                  {
                                      IdDuAn=x.p.IdDuAn,
                                      TenDuAn=x.p.TenDuAn,
                                      TrangThai =   x.p.TrangThai,
                                      ThoiHan =x.p.ThoiHan,
                                      SoLuongNhanVien=x.p.SoLuongNhanVien,
                                      TenCongNghe=x.p.TenCongNghe,
                                      PhienBan=x.p.PhienBan,
                                  })
                                  .ToListAsync();

            // 4. Trả về kết quả phân trang
            var pagedResult = new QLDuASolution.ViewModels.Catalog.Common.PagedResult<DuAnViewModel>
            {
                TotalRecord = totalRow,
                Items = data
               
            };

            return pagedResult;
        }

        private async Task <string> SaveFile(IFormFile file)
        {
            var originalFileName =ContentDispositionHeaderValue.Parse(file.ContentDisposition).FileName.Trim('"');
            var fileName =$"{ Guid.NewGuid()}{Path.GetExtension(originalFileName)}";
            await  _storageService.SaveFileAsync(file.OpenReadStream(), fileName);
            return fileName;
        }
        Task<int> IManageDuAnService.Update(DuAnUpdateRequest request)
        {
            throw new NotImplementedException();
        }

        Task<System.Linq.Dynamic.Core.PagedResult<DuAnViewModel>> IManageDuAnService.GetAllPaging(GetManageDuAnPagingRequest request)
        {
            throw new NotImplementedException();
        }
        


        public Task<int> AddImages(int IduAn, List<IFormFile> files)
        {
            throw new NotImplementedException();
        }

        public Task<int> RemoveImages(int IdImage)
        {
            throw new NotImplementedException();
        }

        public Task<int> UpdateImages(int IdImage)
        {
            throw new NotImplementedException();
        }

        Task<int> IManageDuAnService.AddImages(int IduAn, List<IFormFile> files)
        {
            throw new NotImplementedException();
        }

        Task<int> IManageDuAnService.RemoveImages(int IdImage)
        {
            throw new NotImplementedException();
        }

        Task<int> IManageDuAnService.UpdateImages(int IdImage)
        {
            throw new NotImplementedException();
        }

        //Task<List<DuAnImageViewModel>> IManageDuAnService.GetListImage(int IdDuAn)
        //{
        //    throw new NotImplementedException();
        //}

        public Task<List<DuAnImageViewModel>> GetDuAnImages(int IdDuAn)
        {
            throw new NotImplementedException();
        }
    }
}
