
using Microsoft.AspNetCore.Identity.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Configuration.Ini;
using Microsoft.IdentityModel.Tokens;
using QLDuAnSolution.Data.EF;
using QLDuAnSolution.Data.Entities;
using QLDuAnSolution.Utilities.Exeptions;
using QLDuASolution.ViewModels.Catalog.Common;
using QLDuASolution.ViewModels.Catalog.DuAns;
using QLDuASolution.ViewModels.Catalog.GiaDoans;
using QLDuASolution.ViewModels.Catalog.TaiKhoan;
using QLDuASolution.ViewModels.System.User;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace QLDuAnSolution.Application.System.User
{
    public class UserService : IUserService
    {
        private readonly QLDuAnDBContext _context;

        public UserService(QLDuAnDBContext context)
        {
            _context = context;
        }

        public async Task<int> Create(TaiKhoanCreateService request)
        {
            var taiKhoan = new TaiKhoan
            {
                Email = request.Email,
                MatKhau = request.MatKhau,
                PhanQuyen = request.PhanQuyen
            };

            _context.TaiKhoans.Add(taiKhoan);
            await _context.SaveChangesAsync();

            return taiKhoan.IdTaiKhoan; 
        }

        public async Task<int> Delete(int IdTaiKhoan)
        {
            var taikhoan = await _context.TaiKhoans
                .FirstOrDefaultAsync(d => d.IdTaiKhoan == IdTaiKhoan);

           
            if (taikhoan == null)
                throw new DuAnExeption($"Cannot find a TaiKhoan with id: {IdTaiKhoan}");

            
            _context.TaiKhoans.Remove(taikhoan);

           
            return await _context.SaveChangesAsync();
        }

        public async Task<List<TaiKhoanViewModel>> GetAll()
        {
            var taiKhoans = await _context.TaiKhoans
                .Select(tk => new
                {
                    tk.IdTaiKhoan,
                    tk.Email,
                    tk.MatKhau,
                    tk.PhanQuyen,
                    HasEmployees = _context.NhanViens.Any(nv => nv.IdTaiKhoan == tk.IdTaiKhoan)
                })
                .ToListAsync();
            
            // Chuyển đổi danh sách vào TaiKhoanViewModel
            var result = taiKhoans.Select(tk => new TaiKhoanViewModel
            {
                IdTaiKhoan = tk.IdTaiKhoan,
                Email = tk.Email,
                MatKhau = tk.MatKhau,
                PhanQuyen = tk.PhanQuyen,
                HasEmployees = tk.HasEmployees
            }).ToList();

            return result;
        }


        public async Task<TaiKhoanViewModel> GetById(int IdTaiKhoan)
        {
            var taikhoan = await _context.TaiKhoans
           
            .FirstOrDefaultAsync(g => g.IdTaiKhoan == IdTaiKhoan);
            if (taikhoan == null) return null;

            return new TaiKhoanViewModel
            {
                IdTaiKhoan = taikhoan.IdTaiKhoan,
                Email = taikhoan.Email,
                MatKhau = taikhoan.MatKhau,
                PhanQuyen = taikhoan.PhanQuyen,
               

            };
        }

        
    

    public async Task<int> Update(TaiKhoanUpdateService request)
        {
            // Retrieve the GiaiDoan entity based on the provided ID
            var taikhoan = await _context.TaiKhoans
                                       
                                          .FirstOrDefaultAsync(d => d.IdTaiKhoan == request.IdTaiKhoan);

          
            if (taikhoan == null)
                throw new DuAnExeption($"Cannot find a giai taikhoan with id: {request.IdTaiKhoan}");

            // Update the properties of the entity with the data from the request
            taikhoan.Email = request.Email;
            taikhoan.MatKhau = request.MatKhau;
            taikhoan.PhanQuyen = request.PhanQuyen;

            // Save changes to the database
            var result = await _context.SaveChangesAsync();

            // Return the number of affected rows. If greater than 0, return the updated ID; otherwise, return 0
            return result > 0 ? taikhoan.IdTaiKhoan : 0;
        }

        public async Task<QLDuASolution.ViewModels.Catalog.Common.PagedResult<TaiKhoanViewModel>> GetUserPaging(TaiKhoanPagingRequest request)
        {
            var query = _context.TaiKhoans.AsQueryable();

            if (!string.IsNullOrEmpty(request.Keyword))
            {
                query = query.Where(x => x.Email.Contains(request.Keyword) || x.MatKhau.Contains(request.Keyword));
            }

            int totalRow = await query.CountAsync();
            var data = await query.Skip((request.PageIndex - 1) * request.PageSize)
                                   .Take(request.PageSize)
                                   .Select(x => new TaiKhoanViewModel
                                   {
                                       IdTaiKhoan = x.IdTaiKhoan,
                                       Email = x.Email,
                                       MatKhau = x.MatKhau,
                                       PhanQuyen = x.PhanQuyen,
                                   })
                                   .ToListAsync();

            return new PagedResult<TaiKhoanViewModel>
            {
                TotalRecord = totalRow,
                Items = data
            };
        }
        }
}
