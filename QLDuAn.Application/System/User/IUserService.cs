using Microsoft.AspNetCore.Identity.Data;
using QLDuAnSolution.Data.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QLDuAnSolution.Application.System.User
{
    public interface IUserService
    {
        Task<TaiKhoan> CreateUserAsync(TaiKhoan taiKhoan);
        Task<TaiKhoan> GetUserByIdAsync(int id);
        Task<IEnumerable<TaiKhoan>> GetAllUsersAsync();
        Task<bool> UpdateUserAsync(TaiKhoan taiKhoan);
        Task<bool> DeleteUserAsync(int id);
    }
}
