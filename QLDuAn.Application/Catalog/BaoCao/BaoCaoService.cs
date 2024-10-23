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
using Microsoft.AspNetCore.Http;
using QLDuASolution.ViewModels.Catalog.BaoCaoTienDo;


namespace QLDuAnSolution.Application.Catalog.BaoCao
{
    public class BaoCaoService : IBaoCaoService
    {
        private readonly HttpClient _apiClient;
        private readonly QLDuAnDBContext _context;
        private readonly IBaoCaoService _service;

        public BaoCaoService(QLDuAnDBContext context)
        {
            _context = context;
        }
        public async Task<int> Create(BaoCaoCreateRequest request)
        {
            var baocao = new QLDuAnSolution.Data.Entities.BaoCao
            {
                TieuDe = request.TieuDe,
                NoiDung = request.NoiDung,
                NgayGioTao = request.NgayGioTao,
                FileNameBaoCao = request.FileNameBaoCao,
                IdDuAn = request.IdDuAn,
                IdNhanVien_Leader = request.IdNhanVien_Leader
            };

            if (request.FileBaoCao != null)
            {
                using (var memoryStream = new MemoryStream())
                {
                    await request.FileBaoCao.CopyToAsync(memoryStream);
                    baocao.FileBaoCao = memoryStream.ToArray();
                }
            }

            // Thêm báo cáo mới vào context
            _context.BaoCaos.Add(baocao);

            // Lưu thay đổi vào cơ sở dữ liệu
            await _context.SaveChangesAsync();

            // Trả về ID mới được tạo
            return baocao.IdBaoCao; // Không cần kiểm tra result, ID sẽ được gán tự động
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

        public async Task<List<BaoCaoViewModel>> GetById(int IdDuAn)
        {
            // Lấy báo cáo liên quan đến DuAn (IdDuAn) từ cơ sở dữ liệu
            return await _context.BaoCaos
                                 .Where(bc => bc.IdDuAn == IdDuAn)
                                 .Select(bc => new BaoCaoViewModel
                                 {
                                     IdBaoCao = bc.IdBaoCao,
                                     TieuDe = bc.TieuDe,
                                     NoiDung = bc.NoiDung,
                                     NgayGioTao = bc.NgayGioTao,
                                     FileBaoCao = bc.FileBaoCao,

                                     FileNameBaoCao = bc.FileNameBaoCao,
                                     IdDuAn = bc.IdDuAn,
                                     IdNhanVien_Leader = bc.IdNhanVien_Leader,
                                     // Map thêm các trường cần thiết
                                 })
                                 .ToListAsync();

        }
        public async Task<BaoCaoViewModel> Get(int IdBaoCao)
        {


            var baocao = await _context.BaoCaos
                 .Include(bc => bc.DuAn)
                 .Include(bc => bc.NhanVien)
                 .FirstOrDefaultAsync(bc => bc.IdBaoCao == IdBaoCao);
            if (baocao == null) return null;

            return new BaoCaoViewModel
            {
                IdBaoCao = baocao.IdBaoCao,
                TieuDe = baocao.TieuDe,
                NoiDung = baocao.NoiDung,
                NgayGioTao = baocao.NgayGioTao,
                FileBaoCao = baocao.FileBaoCao,
                FileNameBaoCao = baocao.FileNameBaoCao,
                IdNhanVien_Leader = baocao.IdNhanVien_Leader,
                IdDuAn = baocao.IdDuAn
            };
        }



        public async Task<int> Update(BaoCaoUpdateRequest request)
        {
            var baocao = await _context.BaoCaos
                                       .Include(g => g.DuAn)
                                       .Include(g => g.NhanVien)
                                       .FirstOrDefaultAsync(d => d.IdBaoCao == request.IdBaoCao);

            if (baocao == null)
                throw new DuAnExeption($"Cannot find a giai giaidoan with id: {request.IdBaoCao}");

            baocao.TieuDe = request.TieuDe;
            baocao.NoiDung = request.NoiDung;
            baocao.NgayGioTao = request.NgayGioTao;
            //baocao.FileBaoCao = request.FileBaoCao;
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