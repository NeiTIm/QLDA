using Microsoft.EntityFrameworkCore;
using QLDuAnSolution.Application.Catalog.GiaiDoan;
using QLDuAnSolution.Data.EF;
using QLDuAnSolution.Data.Entities;
using QLDuAnSolution.Utilities.Exeptions;
using QLDuASolution.ViewModels.Catalog.ChiPhis;
using QLDuASolution.ViewModels.Catalog.GiaDoans;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QLDuAnSolution.Application.Catalog.ChiPhi
{
    public class ChiPhiService:IChiPhiService
    {
        private readonly QLDuAnDBContext _context;
        private readonly IChiPhiService _service;
        public ChiPhiService(QLDuAnDBContext context)
        {
            _context = context;
        }

        public async Task<int> Create(ChiPhiCreateRequest request)
        {
            var chiphi = new QLDuAnSolution.Data.Entities.ChiPhi
            {
                SoTienDuAn = request.SoTienDuAn,
                NgayGioCapNhat = request.NgayGioCapNhat,
                MaDuAn = request.MaDuAn,
               

            };

            // Add the new GiaiDoan to the context
            _context.ChiPhis.Add(chiphi);

            // Save the changes to the database and fetch the result
            var result = await _context.SaveChangesAsync();

            // Check if SaveChangesAsync was successful and return the newly generated ID
            return result > 0 ? chiphi.IdChiPhi : 0;
        }

        public async Task<int> Delete(int IdChiPhi)
        {
            var chiphi = await _context.ChiPhis
                  .Include(g => g.DuAn).
                  FirstOrDefaultAsync(d => d.IdChiPhi == IdChiPhi);
            if (chiphi == null)
                throw new DuAnExeption($"Cannot find a duan with id: {IdChiPhi}");



            _context.ChiPhis.Remove(chiphi);
            return await _context.SaveChangesAsync();
        }

        public async Task<List<ChiPhiViewModel>> GetAll()
        { 
            var chiPhis = await _context.ChiPhis
                                          .Include(d => d.DuAn)  
                                          .ToListAsync(); 

          
            var result = chiPhis.Select(g => new ChiPhiViewModel
            {
                IdChiPhi = g.IdChiPhi,
                SoTienDuAn = g.SoTienDuAn,
                NgayGioCapNhat = g.NgayGioCapNhat,
                MaDuAn = g.MaDuAn,
             
            }).ToList();

            return result;
        }

        public async Task<ChiPhiViewModel> GetById(int IdChiPhi)
        {
            var chiPhi = await _context.ChiPhis
                   .Include(g => g.DuAn)
                   .FirstOrDefaultAsync(g => g.IdChiPhi == IdChiPhi);
            if (chiPhi == null) return null;

            return new ChiPhiViewModel
            {
                IdChiPhi = chiPhi.IdChiPhi,
                SoTienDuAn = chiPhi.SoTienDuAn,
                NgayGioCapNhat = chiPhi.NgayGioCapNhat,
                MaDuAn = chiPhi.MaDuAn,
               

            };
        }

        public async Task<int> Update(ChiPhiUpdateRequest request)
        {
            // Retrieve the GiaiDoan entity based on the provided ID
            var chiphi = await _context.ChiPhis
                                          .Include(d => d.DuAn) // Including related 'CongViecs' if needed
                                          .FirstOrDefaultAsync(d => d.IdChiPhi == request.IdChiPhi);

            // If the entity is not found, throw a custom exception with the correct ID in the message
            if (chiphi == null)
                throw new DuAnExeption($"Cannot find a giai giaidoan with id: {request.IdChiPhi}");

            // Update the properties of the entity with the data from the request
            chiphi.SoTienDuAn = request.SoTienDuAn;
            chiphi.NgayGioCapNhat = request.NgayGioCapNhat;
           

            // Save changes to the database
            var result = await _context.SaveChangesAsync();

            // Return the number of affected rows. If greater than 0, return the updated ID; otherwise, return 0
            return result > 0 ? chiphi.IdChiPhi : 0;
        
    }
    }
}
