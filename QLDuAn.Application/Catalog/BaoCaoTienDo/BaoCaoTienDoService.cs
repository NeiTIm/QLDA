using Microsoft.EntityFrameworkCore;
using QLDuAnSolution.Application.Catalog.BaoCao;
using QLDuAnSolution.Data.EF;
using QLDuAnSolution.Data.Entities;
using QLDuASolution.ViewModels.Catalog.BaoCao;

using QLDuASolution.ViewModels.Catalog.BaoCaoTienDo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QLDuAnSolution.Application.Catalog.BaoCaoTienDo
{
    public class BaoCaoTienDoService : IBaoCaoTienDoService
    {
        private readonly HttpClient _apiClient;
        private readonly QLDuAnDBContext _context;
        private readonly IBaoCaoTienDoService _service;

        public BaoCaoTienDoService(QLDuAnDBContext context)
        {
            _context = context;
        }

        public async Task<int> Create(BaoCaoTienDoCreateRequest request)
        {
            var baocaotiendo = new QLDuAnSolution.Data.Entities.BaoCaoTienDo
            {
                Id = request.Id,
                NgayBD = request.NgayBD,
                NgayKT = request.NgayKT,
                TrangThai = request.TrangThai,
                Note = request.Note,
                FileNameTienDo = request.FileNameTienDo,
                IdNV_ThanhVien = request.IdNV_ThanhVien,
                IdCongViec = request.IdCongViec,

            };

            if (request.FileTienDo != null)
            {
                using (var memoryStream = new MemoryStream())
                {
                    await request.FileTienDo.CopyToAsync(memoryStream);
                    baocaotiendo.FileTienDo = memoryStream.ToArray();
                }
            }

            // Add the new BaoCao to the context
            _context.BaoCaoTienDos.Add(baocaotiendo);

            // Save changes to the database
            var result = await _context.SaveChangesAsync();

            // Return the newly generated ID (if SaveChangesAsync was successful)
            //return result > 0 ? baocaotiendo : 0;
            return result > 0 ? baocaotiendo.Id : 0;
        }

        public async Task<List<BaoCaoTienDoViewModel>> GetBaoCaoTienDoByIdDuAn(int IdDuAn)
        {
            var baocaotiendos = await _context.DuAns
                .Where(da => da.IdDuAn == IdDuAn)
                .SelectMany(da => da.giaiDoans)
                .SelectMany(gd => gd.CongViecs)
                .SelectMany(cv => cv.baoCaos)
                .Select(bc => new BaoCaoTienDoViewModel
                {
                    Id = bc.Id,
                    TGNop = bc.TGNop,
                    NgayBD = bc.NgayBD,
                    NgayKT = bc.NgayKT,
                    TrangThai = bc.TrangThai,
                    Note = bc.Note,
                    FileTienDo = bc.FileTienDo,
                    FileNameTienDo = bc.FileNameTienDo,
                    IdNV_ThanhVien = bc.IdNV_ThanhVien,
                    IdCongViec = bc.IdCongViec
                }).ToListAsync();
            return baocaotiendos;
        }

        public async Task<List<BaoCaoTienDoViewModel>> GetBaoCaoTienDoByIdThanhVien(int IdThanhVien)
        {
            var baocaotiendos = await _context.NhanViens
                .Where(nv => nv.IdNhanVien == IdThanhVien)
                .SelectMany(nv => nv.baoCaosTienDo)
                .Select(bc => new BaoCaoTienDoViewModel
                {
                    Id = bc.Id,
                    TGNop = bc.TGNop,
                    NgayBD = bc.NgayBD,
                    NgayKT = bc.NgayKT,
                    TrangThai = bc.TrangThai,
                    Note = bc.Note,
                    FileTienDo = bc.FileTienDo,
                    FileNameTienDo = bc.FileNameTienDo,
                    IdNV_ThanhVien = bc.IdNV_ThanhVien,
                    IdCongViec = bc.IdCongViec
                }).ToListAsync();
            return baocaotiendos;
        }

        public async Task<List<BaoCaoTienDoViewModel>> GetAll()
        {
            var baoCaoTienDos = await _context.BaoCaoTienDos
                                         .Include(g => g.CongViec)
                                         .Include(g => g.NhanVien)
                                         .ToListAsync();

            var result = baoCaoTienDos.Select(td => new BaoCaoTienDoViewModel
            {
                Id = td.Id,
                TGNop = td.TGNop,
                NgayBD = td.NgayBD,
                NgayKT = td.NgayKT,
                TrangThai = td.TrangThai,
                Note = td.Note,
                FileNameTienDo = td.FileNameTienDo,
                IdCongViec = td.IdCongViec,
                IdNV_ThanhVien = td.IdNV_ThanhVien,
                FileTienDo = td.FileTienDo
            }).ToList();

            return result;
        }



        public async Task<BaoCaoTienDoViewModel> Get(int IdBaoCaoTienDo)
        {
            var baocaotiendo = await _context.BaoCaoTienDos
                 .Include(g => g.CongViec)
                 .Include(g => g.NhanVien)
                 .FirstOrDefaultAsync(g => g.Id == IdBaoCaoTienDo);
            if (baocaotiendo == null) return null;

            return new BaoCaoTienDoViewModel
            {
                Id = baocaotiendo.Id,
                TGNop = baocaotiendo.TGNop,
                NgayBD = baocaotiendo.NgayBD,
                NgayKT = baocaotiendo.NgayKT,
                TrangThai = baocaotiendo.TrangThai,
                Note = baocaotiendo.Note,
                FileNameTienDo = baocaotiendo.FileNameTienDo,
                IdCongViec = baocaotiendo.IdCongViec,
                IdNV_ThanhVien = baocaotiendo.IdNV_ThanhVien,
                FileTienDo = baocaotiendo.FileTienDo
            };
        }



        public Task Delete(int IdBaoCaoTienDo)
        {
            throw new NotImplementedException();
        }

        public Task<List<BaoCaoTienDoViewModel>> GetById(int IdDuAn)
        {
            throw new NotImplementedException();
        }

        public async Task<bool> Update(BaoCaoTienDoUpdateRequest request, int id)
        {
            var baoCao = await _context.BaoCaoTienDos.FindAsync(id);
            if (baoCao == null)
            {
                return false;
            }

            baoCao.NgayBD = request.NgayBD;
            baoCao.NgayKT = request.NgayKT;
            baoCao.TrangThai = request.TrangThai;
            baoCao.Note = request.Note;
            //baoCao.IdCongViec = request.IdCongViec;

            if (request.FileTienDos != null)
            {
                // Thực hiện cập nhật file nếu cần thiết
                using var memoryStream = new MemoryStream();
                await request.FileTienDos.CopyToAsync(memoryStream);
                baoCao.FileTienDo = memoryStream.ToArray();
                baoCao.FileNameTienDo = request.FileTienDos.FileName;
            }

            _context.BaoCaoTienDos.Update(baoCao);
            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<List<BaoCaoTienDoViewModel>> GetBaoCaoTienDoByIdCongViec(int IdCongViec, int idThanhVien)
        {
            var baocaotiendos = await (from bc in _context.BaoCaoTienDos
                                       join cv in _context.CongViecs on bc.IdCongViec equals cv.IdCongViec
                                       join nv in _context.NhanViens on bc.IdNV_ThanhVien equals nv.IdNhanVien
                                       where cv.IdCongViec == IdCongViec && nv.IdNhanVien == idThanhVien
                                       select new BaoCaoTienDoViewModel
                                       {
                                           Id = bc.Id,
                                           TGNop = bc.TGNop,
                                           NgayBD = bc.NgayBD,
                                           NgayKT = bc.NgayKT,
                                           TrangThai = bc.TrangThai,
                                           Note = bc.Note,
                                           FileTienDo = bc.FileTienDo,
                                           FileNameTienDo = bc.FileNameTienDo,
                                           IdNV_ThanhVien = bc.IdNV_ThanhVien,
                                           IdCongViec = bc.IdCongViec
                                       }).ToListAsync();

            return baocaotiendos;
        }

        public async Task<List<BaoCaoTienDoViewModel>> GetBaoCaoTienDo(int IdCongViec)
        {
            var baocaotiendos = await _context.CongViecs
                .Where(cv => cv.IdCongViec == IdCongViec)
                .SelectMany(cv => cv.baoCaos)
                .Select(bc => new BaoCaoTienDoViewModel
                {
                    Id = bc.Id,
                    TGNop = bc.TGNop,
                    NgayBD = bc.NgayBD,
                    NgayKT = bc.NgayKT,
                    TrangThai = bc.TrangThai,
                    Note = bc.Note,
                    FileTienDo = bc.FileTienDo,
                    FileNameTienDo = bc.FileNameTienDo,
                    IdNV_ThanhVien = bc.IdNV_ThanhVien,
                    IdCongViec = bc.IdCongViec
                }).ToListAsync();
            return baocaotiendos;
        }
    }
}