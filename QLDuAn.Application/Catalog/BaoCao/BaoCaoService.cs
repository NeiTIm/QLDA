using Azure.Core;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using QLDuAnSolution.Application.Catalog.GiaiDoan;
using QLDuAnSolution.Data.EF;
using QLDuAnSolution.Data.Entities;
using QLDuAnSolution.Utilities.Exeptions;
using QLDuASolution.ViewModels.Catalog.BaoCao;
using QLDuASolution.ViewModels.Catalog.GiaDoans;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QLDuAnSolution.Application.Catalog.BaoCao
{
    public class BaoCaoService:IBaoCaoService
    {
        private readonly HttpClient _apiClient;
        private readonly QLDuAnDBContext _context;
        private readonly IBaoCaoService _service;
        public BaoCaoService(QLDuAnDBContext context)
        {
            _context = context;
        }
        //public async Task<int> CreateBaoCaoAsync(string filePath, BaoCaoCreateRequest request)
        //{
        //    // Convert the file to a byte array
        //    byte[] fileBytes = await File.ReadAllBytesAsync(filePath);

        //    // Add the file content to the request object
        //    request.FileBaoCao = fileBytes;
        //    request.FileNameBaoCao = Path.GetFileName(filePath);  // Set the file name

        //    // Send the request to the server
        //    // Assuming you have a method to send this request
        //    var response = await _apiClient.PostAsync("/api/baocao", request);

        //    // Handle the response and return the result
        //    return response.IsSuccessStatusCode ? 1 : 0;
        //}

        public async Task<int> Create(BaoCaoCreateRequest request)
        {
            // Assuming `request.FileBaoCao` already contains the file as byte[]
            var baocao = new QLDuAnSolution.Data.Entities.BaoCao
            {
                TieuDe = request.TieuDe,
                NoiDung = request.NoiDung,
                NgayGioTao = request.NgayGioTao,
                FileBaoCao = request.FileBaoCao,  // No need to read the file again
                FileNameBaoCao = request.FileNameBaoCao,
                IdDuAn = request.IdDuAn,
                IdNhanVien_Leader = request.IdNhanVien_Leader
            };

            // Add the new BaoCao to the context
            _context.BaoCaos.Add(baocao);

            // Save changes to the database
            var result = await _context.SaveChangesAsync();

            // Return the newly generated ID (if SaveChangesAsync was successful)
            return result > 0 ? baocao.IdBaoCao : 0;
        }


        public async Task<int> Delete(int IdBaoCao, int IdDuAn)
        {
            var baoCao = await _context.BaoCaos
                .Include(g => g.DuAn)
                 .Include(g => g.NhanVien).
                FirstOrDefaultAsync(d => d.IdBaoCao == IdBaoCao);
            if (baoCao == null)
                throw new DuAnExeption($"Cannot find a duan with id: {IdBaoCao}");



            _context.BaoCaos.Remove(baoCao);
            return await _context.SaveChangesAsync();
        }

        public async Task<List<BaoCaoViewModel>> GetAll()
        {
            var baoCaos = await _context.BaoCaos
                                         .Include(g => g.DuAn)
                                         .Include(g => g.NhanVien)
                                         .ToListAsync();

            var result = baoCaos.Select(b => new BaoCaoViewModel
            {
                IdBaoCao = b.IdBaoCao,
                TieuDe = b.TieuDe,
                NoiDung = b.NoiDung,
                NgayGioTao = b.NgayGioTao,

                FileBaoCao = b.FileBaoCao,

                FileNameBaoCao = b.FileNameBaoCao,
                IdDuAn = b.IdDuAn,
                IdNhanVien_Leader = b.IdNhanVien_Leader
            }).ToList();

            return result;
        }




        public async Task<BaoCaoViewModel> GetById(int IdBaoCao, int IdDuAn)
        {
            var baocao = await _context.BaoCaos
     
                                          .Include(g => g.DuAn)
                 .Include(g => g.NhanVien)
                 .FirstOrDefaultAsync(g => g.IdBaoCao == IdBaoCao);
            if (baocao == null) return null;

            return new BaoCaoViewModel
            {
                IdBaoCao = baocao.IdBaoCao,
                TieuDe = baocao.TieuDe,
                NoiDung = baocao.NoiDung,
                NgayGioTao = baocao.NgayGioTao,
                FileBaoCao = baocao.FileBaoCao,

                FileNameBaoCao = baocao.FileNameBaoCao,
                IdDuAn = baocao.IdDuAn,
                IdNhanVien_Leader = baocao.IdNhanVien_Leader,

            };
        }

        public async Task<int> Update(BaoCaoUpdateRequest request)
        {
            var baocao = await _context.BaoCaos
                                       .Include(g => g.DuAn)
                                       .Include(g => g.NhanVien)
                                       .FirstOrDefaultAsync(d => d.IdBaoCao == request.MaBaoCao);

            if (baocao == null)
                throw new DuAnExeption($"Cannot find a giai giaidoan with id: {request.MaBaoCao}");

            baocao.TieuDe = request.TieuDe;
            baocao.NoiDung = request.NoiDung;
            baocao.NgayGioTao = request.NgayGioTao;
            // No need for Convert.ToBase64String if FileBaoCao is byte[]
            baocao.FileBaoCao = request.FileBaoCao;
            baocao.FileNameBaoCao = request.FileNameBaoCao;

            var result = await _context.SaveChangesAsync();
            return result > 0 ? baocao.IdBaoCao : 0;
        }

        public Task<int> Update(GiaiDoanUpdateRequest request)
        {
            throw new NotImplementedException();
        }
    }
}
