using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Configuration.Ini;
using Microsoft.IdentityModel.Tokens;
using QLDuAnSolution.Data.EF;
using QLDuAnSolution.Data.Entities;
using QLDuAnSolution.Utilities.Exeptions;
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

        public async Task<TaiKhoan> CreateUserAsync(TaiKhoan taiKhoan)
        {
            await _context.TaiKhoans.AddAsync(taiKhoan);
            await _context.SaveChangesAsync();
            return taiKhoan;
        }

        public async Task<TaiKhoan> GetUserByIdAsync(int id)
        {
            return await _context.TaiKhoans.FindAsync(id);
        }

        public async Task<IEnumerable<TaiKhoan>> GetAllUsersAsync()
        {
            return await _context.TaiKhoans.ToListAsync();
        }

        public async Task<bool> UpdateUserAsync(TaiKhoan taiKhoan)
        {
            _context.TaiKhoans.Update(taiKhoan);
            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<bool> DeleteUserAsync(int id)
        {
            var taiKhoan = await _context.TaiKhoans.FindAsync(id);
            if (taiKhoan == null) return false;

            _context.TaiKhoans.Remove(taiKhoan);
            return await _context.SaveChangesAsync() > 0;
        }
    }
}
