using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.Data;
using QLDuAnSolution.Data.Entities;
using QLDuASolution.ViewModels.Catalog.GiaDoans;
using QLDuASolution.ViewModels.Catalog.TaiKhoan;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QLDuAnSolution.Application.System.User
{
    public interface IUserService
    {
        Task<int> Create(TaiKhoanCreateService request);
        Task<int> Update(TaiKhoanUpdateService request);
        Task<int> Delete(int IdTaiKhoan);
        Task<List<TaiKhoanViewModel>> GetAll();

        Task<TaiKhoanViewModel> GetById(int IdTaiKhoan);
    }
}
